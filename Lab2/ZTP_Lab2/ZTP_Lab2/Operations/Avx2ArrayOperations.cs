using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

namespace ZTP_Lab2.Operations
{
    /// <summary>
    /// Intrinsics AVX2: jawne instrukcje procesora x86 z System.Runtime.Intrinsics.X86 na wektorach 256-bitowych
    /// (Vector256&lt;int&gt;.Count = 8 – szerokość stała, niezależna od ustawień JIT dla Vector&lt;T&gt;).
    /// Każde wywołanie Avx2.X / Fma.X to jedna konkretna instrukcja (vpaddd, vpminsd, vpcmpgtd, vfmadd231ps, vpaddusb...).
    ///
    /// Kod działa tylko na x86/x64 z AVX2 i FMA – na innym procesorze rzuca <see cref="PlatformNotSupportedException"/>
    /// (BenchmarkDotNet pokaże wtedy NA zamiast po cichu zmierzyć coś innego). <c>Avx2.IsSupported</c> to dla JIT stała,
    /// więc sprawdzenie na początku metody nic nie kosztuje.
    ///
    /// Czego szukać w wynikach BenchmarkDotNet: czasy bardzo bliskie Vector&lt;T&gt; (przy domyślnych 256 bitach JIT generuje
    /// to samo). Intrinsics dają kontrolę – np. nad redukcją poziomą (<see cref="HorizontalReduce"/>) – kosztem przenośności.
    /// </summary>
    public sealed class Avx2ArrayOperations : IArrayOperations
    {
        public string Name => "intrinsics AVX2 (256 bit, 8 × int)";

        public bool IsSupported => Avx2.IsSupported && Fma.IsSupported;

        public int Sum(int[] data)
        {
            EnsureSupported();
            ref int start = ref MemoryMarshal.GetArrayDataReference(data);
            int length = data.Length, i = 0;

            var accumulator = Vector256<int>.Zero;
            for (; i <= length - Vector256<int>.Count; i += Vector256<int>.Count)
                accumulator = Avx2.Add(accumulator, Vector256.LoadUnsafe(ref start, (nuint)i));

            int sum = Vector256.Sum(accumulator);
            for (; i < length; i++)
                sum += data[i];
            return sum;
        }

        public (int Min, int Max) MinMax(int[] data)
        {
            EnsureSupported();
            ArrayGuard.NotEmpty(data);
            ref int start = ref MemoryMarshal.GetArrayDataReference(data);
            int length = data.Length, i;
            int min, max;

            if (length >= Vector256<int>.Count)
            {
                var minimum = Vector256.LoadUnsafe(ref start);
                var maximum = minimum;
                for (i = Vector256<int>.Count; i <= length - Vector256<int>.Count; i += Vector256<int>.Count)
                {
                    var values = Vector256.LoadUnsafe(ref start, (nuint)i);
                    minimum = Avx2.Min(minimum, values);
                    maximum = Avx2.Max(maximum, values);
                }

                min = HorizontalReduce.Min(minimum);
                max = HorizontalReduce.Max(maximum);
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

        /// <summary>Fma.MultiplyAdd = vfmadd: a·b + acc w jednej instrukcji, z jednym zaokrągleniem.</summary>
        public float DotProduct(float[] a, float[] b)
        {
            EnsureSupported();
            ArrayGuard.SameLength(a, b);
            ref float startA = ref MemoryMarshal.GetArrayDataReference(a);
            ref float startB = ref MemoryMarshal.GetArrayDataReference(b);
            int length = a.Length, i = 0;

            var accumulator = Vector256<float>.Zero;
            for (; i <= length - Vector256<float>.Count; i += Vector256<float>.Count)
                accumulator = Fma.MultiplyAdd(Vector256.LoadUnsafe(ref startA, (nuint)i), Vector256.LoadUnsafe(ref startB, (nuint)i), accumulator);

            float sum = Vector256.Sum(accumulator);
            for (; i < length; i++)
                sum += a[i] * b[i];
            return sum;
        }

        /// <summary>Avx2.CompareGreaterThan = vpcmpgtd: maska -1/0 w każdej linii, potem AND i dodawanie – bez skoków.</summary>
        public int SumGreaterThan(int[] data, int threshold)
        {
            EnsureSupported();
            ref int start = ref MemoryMarshal.GetArrayDataReference(data);
            int length = data.Length, i = 0;

            var thresholds = Vector256.Create(threshold);
            var accumulator = Vector256<int>.Zero;
            for (; i <= length - Vector256<int>.Count; i += Vector256<int>.Count)
            {
                var values = Vector256.LoadUnsafe(ref start, (nuint)i);
                var mask = Avx2.CompareGreaterThan(values, thresholds);
                accumulator = Avx2.Add(accumulator, Avx2.And(values, mask));
            }

            int sum = Vector256.Sum(accumulator);
            for (; i < length; i++)
            {
                if (data[i] > threshold)
                    sum += data[i];
            }

            return sum;
        }

        /// <summary>Avx2.AddSaturate = vpaddusb: sprzętowe dodawanie z nasyceniem 32 bajtów naraz.</summary>
        public void AddSaturate(byte[] source, byte value, byte[] destination)
        {
            EnsureSupported();
            ArrayGuard.DestinationFits(source, destination);
            ref byte src = ref MemoryMarshal.GetArrayDataReference(source);
            ref byte dst = ref MemoryMarshal.GetArrayDataReference(destination);
            int length = source.Length, i = 0;

            var addend = Vector256.Create(value);
            for (; i <= length - Vector256<byte>.Count; i += Vector256<byte>.Count)
                Avx2.AddSaturate(Vector256.LoadUnsafe(ref src, (nuint)i), addend).StoreUnsafe(ref dst, (nuint)i);

            for (; i < length; i++)
                destination[i] = (byte)Math.Min(source[i] + value, byte.MaxValue);
        }

        private void EnsureSupported()
        {
            if (!IsSupported)
                throw new PlatformNotSupportedException("Ten procesor nie obsługuje AVX2 i FMA – implementacja AVX2 nie może działać.");
        }
    }

    /// <summary>
    /// Redukcja pozioma min/max przez tasowanie linii (pshufd) – klasyczna technika z intrinsics:
    /// 8 linii → 4 (połówki 128-bitowe) → 2 (zamiana połówek 64-bitowych) → 1 (zamiana sąsiednich elementów).
    /// Trzy kroki zamiast przechodzenia po 8 elementach jak w wersji Vector&lt;T&gt;.
    /// </summary>
    internal static class HorizontalReduce
    {
        private const byte SwapHalves = 0b_01_00_11_10;
        private const byte SwapNeighbours = 0b_10_11_00_01;

        public static int Min(Vector256<int> vector)
        {
            Vector128<int> m = Sse41.Min(vector.GetLower(), vector.GetUpper());
            m = Sse41.Min(m, Sse2.Shuffle(m, SwapHalves));
            m = Sse41.Min(m, Sse2.Shuffle(m, SwapNeighbours));
            return m.ToScalar();
        }

        public static int Max(Vector256<int> vector)
        {
            Vector128<int> m = Sse41.Max(vector.GetLower(), vector.GetUpper());
            m = Sse41.Max(m, Sse2.Shuffle(m, SwapHalves));
            m = Sse41.Max(m, Sse2.Shuffle(m, SwapNeighbours));
            return m.ToScalar();
        }

        public static int Min(Vector512<int> vector) => Min(Avx2.Min(vector.GetLower(), vector.GetUpper()));

        public static int Max(Vector512<int> vector) => Max(Avx2.Max(vector.GetLower(), vector.GetUpper()));
    }
}
