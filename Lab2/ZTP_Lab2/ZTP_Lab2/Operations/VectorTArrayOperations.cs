using System.Numerics;
using System.Runtime.InteropServices;

namespace ZTP_Lab2.Operations
{
    /// <summary>
    /// SIMD przenośne: <see cref="Vector{T}"/> z System.Numerics. Szerokość wektora wybiera JIT przy starcie procesu
    /// na podstawie procesora (i zmiennych DOTNET_MaxVectorTBitWidth / DOTNET_EnableHWIntrinsic):
    /// SSE → 128 bit (Vector&lt;int&gt;.Count = 4), AVX2 → 256 bit (8), AVX-512 po włączeniu → 512 bit (16).
    /// Ten sam kod działa też na ARM (NEON). Kod nie zakłada konkretnej szerokości – zawsze idzie krokiem Vector&lt;T&gt;.Count.
    ///
    /// Schemat każdej metody:
    /// 1. pętla główna – Vector&lt;T&gt;.Count elementów na iterację,
    /// 2. redukcja pozioma – połączenie linii wektora w jeden wynik (Vector.Sum, min/max po liniach),
    /// 3. ogon skalarny – ostatnie elementy, które nie wypełniły całego wektora (dlatego weryfikacja testuje długości 7, 9, 17...).
    ///
    /// Odczyt przez Vector.LoadUnsafe(ref ..., offset) pomija kontrolę zakresów; bezpieczna, wolniejsza alternatywa to
    /// <c>new Vector&lt;int&gt;(data, i)</c>. Granice pętli gwarantują, że nie wychodzimy poza tablicę.
    ///
    /// Czego szukać w wynikach BenchmarkDotNet: przyspieszenie względem pętli skalarnej rzędu liczby linii, gdy dane mieszczą się
    /// w cache (N = 1 000 i 100 000), i dużo mniejsze dla 10 mln elementów (ograniczeniem jest przepustowość RAM).
    /// Przy tej samej szerokości (256 bit) wyniki praktycznie równe intrinsics AVX2 – JIT generuje te same instrukcje.
    /// </summary>
    public sealed class VectorTArrayOperations : IArrayOperations
    {
        public string Name => $"SIMD Vector<T> ({Vector<int>.Count} × int)";

        /// <summary>Vector&lt;T&gt; działa zawsze – bez wsparcia sprzętowego operacje są emulowane (poprawnie, ale bardzo wolno).</summary>
        public bool IsSupported => true;

        public int Sum(int[] data)
        {
            ref int start = ref MemoryMarshal.GetArrayDataReference(data);
            int length = data.Length, i = 0;

            var accumulator = Vector<int>.Zero;
            for (; i <= length - Vector<int>.Count; i += Vector<int>.Count)
                accumulator += Vector.LoadUnsafe(ref start, (nuint)i);

            int sum = Vector.Sum(accumulator);
            for (; i < length; i++)
                sum += data[i];
            return sum;
        }

        /// <summary>
        /// Jak <see cref="Sum"/>, ale z 4 niezależnymi akumulatorami. Przy jednym akumulatorze każde dodawanie czeka na wynik
        /// poprzedniego (łańcuch zależności); przy czterech procesor wykonuje kilka dodawań w tym samym cyklu.
        /// </summary>
        public int SumUnrolled(int[] data)
        {
            ref int start = ref MemoryMarshal.GetArrayDataReference(data);
            int length = data.Length, i = 0, step = Vector<int>.Count;

            Vector<int> acc0 = Vector<int>.Zero, acc1 = Vector<int>.Zero, acc2 = Vector<int>.Zero, acc3 = Vector<int>.Zero;
            for (; i <= length - 4 * step; i += 4 * step)
            {
                acc0 += Vector.LoadUnsafe(ref start, (nuint)i);
                acc1 += Vector.LoadUnsafe(ref start, (nuint)(i + step));
                acc2 += Vector.LoadUnsafe(ref start, (nuint)(i + 2 * step));
                acc3 += Vector.LoadUnsafe(ref start, (nuint)(i + 3 * step));
            }

            for (; i <= length - step; i += step)
                acc0 += Vector.LoadUnsafe(ref start, (nuint)i);

            int sum = Vector.Sum((acc0 + acc1) + (acc2 + acc3));
            for (; i < length; i++)
                sum += data[i];
            return sum;
        }

        public (int Min, int Max) MinMax(int[] data)
        {
            ArrayGuard.NotEmpty(data);
            ref int start = ref MemoryMarshal.GetArrayDataReference(data);
            int length = data.Length, i;
            int min, max;

            if (length >= Vector<int>.Count)
            {
                var minimum = Vector.LoadUnsafe(ref start);
                var maximum = minimum;
                for (i = Vector<int>.Count; i <= length - Vector<int>.Count; i += Vector<int>.Count)
                {
                    var values = Vector.LoadUnsafe(ref start, (nuint)i);
                    minimum = Vector.Min(minimum, values);
                    maximum = Vector.Max(maximum, values);
                }

                // Redukcja pozioma: Vector<T> nie ma gotowego minimum po liniach, więc przechodzimy po Vector<int>.Count elementach.
                min = minimum[0];
                max = maximum[0];
                for (int lane = 1; lane < Vector<int>.Count; lane++)
                {
                    min = Math.Min(min, minimum[lane]);
                    max = Math.Max(max, maximum[lane]);
                }
            }
            else
            {
                min = max = data[0];
                i = 1;
            }

            for (; i < length; i++)
            {
                min = Math.Min(min, data[i]);
                max = Math.Max(max, data[i]);
            }

            return (min, max);
        }

        /// <summary>
        /// Vector.FusedMultiplyAdd (.NET 9+) liczy a·b + acc jedną instrukcją z jednym zaokrągleniem (FMA).
        /// Sumujemy w innej kolejności niż pętla skalarna (Vector&lt;float&gt;.Count sum częściowych), a dodawanie float
        /// nie jest łączne – wynik może różnić się na ostatnich bitach. Dlatego weryfikacja porównuje go z tolerancją.
        /// </summary>
        public float DotProduct(float[] a, float[] b)
        {
            ArrayGuard.SameLength(a, b);
            ref float startA = ref MemoryMarshal.GetArrayDataReference(a);
            ref float startB = ref MemoryMarshal.GetArrayDataReference(b);
            int length = a.Length, i = 0;

            var accumulator = Vector<float>.Zero;
            for (; i <= length - Vector<float>.Count; i += Vector<float>.Count)
                accumulator = Vector.FusedMultiplyAdd(Vector.LoadUnsafe(ref startA, (nuint)i), Vector.LoadUnsafe(ref startB, (nuint)i), accumulator);

            float sum = Vector.Sum(accumulator);
            for (; i < length; i++)
                sum += a[i] * b[i];
            return sum;
        }

        /// <summary>
        /// Zamiast skoku – maska. Vector.GreaterThan zwraca w każdej linii -1 (same jedynki), gdy warunek jest spełniony, albo 0.
        /// <c>values &amp; mask</c> zostawia więc tylko elementy większe od progu, a pozostałe zeruje.
        /// </summary>
        public int SumGreaterThan(int[] data, int threshold)
        {
            ref int start = ref MemoryMarshal.GetArrayDataReference(data);
            int length = data.Length, i = 0;

            var thresholds = new Vector<int>(threshold);
            var accumulator = Vector<int>.Zero;
            for (; i <= length - Vector<int>.Count; i += Vector<int>.Count)
            {
                var values = Vector.LoadUnsafe(ref start, (nuint)i);
                accumulator += values & Vector.GreaterThan(values, thresholds);
            }

            int sum = Vector.Sum(accumulator);
            for (; i < length; i++)
            {
                if (data[i] > threshold)
                    sum += data[i];
            }

            return sum;
        }

        /// <summary>
        /// Vector.AddSaturate (nowość w .NET 10) – JIT zamienia je na sprzętowe dodawanie z nasyceniem (vpaddusb),
        /// czyli tę samą instrukcję, której jawnie używa wersja AVX2. Krok: Vector&lt;byte&gt;.Count = 32 bajty przy AVX2.
        /// </summary>
        public void AddSaturate(byte[] source, byte value, byte[] destination)
        {
            ArrayGuard.DestinationFits(source, destination);
            ref byte src = ref MemoryMarshal.GetArrayDataReference(source);
            ref byte dst = ref MemoryMarshal.GetArrayDataReference(destination);
            int length = source.Length, i = 0;

            var addend = new Vector<byte>(value);
            for (; i <= length - Vector<byte>.Count; i += Vector<byte>.Count)
                Vector.AddSaturate(Vector.LoadUnsafe(ref src, (nuint)i), addend).StoreUnsafe(ref dst, (nuint)i);

            for (; i < length; i++)
                destination[i] = (byte)Math.Min(source[i] + value, byte.MaxValue);
        }

        /// <summary>
        /// Ręczna technika sprzed .NET 10 (gdy Vector&lt;T&gt; nie miał dodawania z nasyceniem): najpierw przycinamy wartości
        /// do 255 - value, potem dodajemy – suma nie może już przekroczyć 255. Dwie instrukcje (vpminub + vpaddb) zamiast jednej.
        /// </summary>
        public void AddSaturateMinAdd(byte[] source, byte value, byte[] destination)
        {
            ArrayGuard.DestinationFits(source, destination);
            ref byte src = ref MemoryMarshal.GetArrayDataReference(source);
            ref byte dst = ref MemoryMarshal.GetArrayDataReference(destination);
            int length = source.Length, i = 0;

            var addend = new Vector<byte>(value);
            var limit = new Vector<byte>((byte)(byte.MaxValue - value));
            for (; i <= length - Vector<byte>.Count; i += Vector<byte>.Count)
                (Vector.Min(Vector.LoadUnsafe(ref src, (nuint)i), limit) + addend).StoreUnsafe(ref dst, (nuint)i);

            for (; i < length; i++)
                destination[i] = (byte)Math.Min(source[i] + value, byte.MaxValue);
        }
    }
}
