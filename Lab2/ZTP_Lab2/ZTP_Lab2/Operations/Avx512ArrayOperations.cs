using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.X86;

namespace ZTP_Lab2.Operations
{
    /// <summary>
    /// Intrinsics AVX-512 (Avx512F + Avx512BW) na wektorach 512-bitowych: Vector512&lt;int&gt;.Count = 16,
    /// Vector512&lt;byte&gt;.Count = 64 – dwa razy więcej niż AVX2 i cztery razy więcej niż SSE w jednej instrukcji.
    /// Ta sama struktura co <see cref="Avx2ArrayOperations"/>, inna szerokość (rejestry zmm zamiast ymm).
    ///
    /// AVX-512 mają m.in. procesory Intel Ice Lake / Tiger Lake / Xeon i AMD Zen 4+; na pozostałych implementacja rzuca
    /// <see cref="PlatformNotSupportedException"/>.
    ///
    /// Czego szukać w wynikach BenchmarkDotNet: przewaga nad AVX2 największa przy danych w L1/L2; przy danych w RAM
    /// szerszy wektor niewiele daje, bo procesor i tak czeka na pamięć.
    /// </summary>
    public sealed class Avx512ArrayOperations : IArrayOperations
    {
        public string Name => "intrinsics AVX-512 (512 bit, 16 × int)";

        public bool IsSupported => Avx512F.IsSupported && Avx512BW.IsSupported;

        public int Sum(int[] data)
        {
            EnsureSupported();
            ref int start = ref MemoryMarshal.GetArrayDataReference(data);
            int length = data.Length, i = 0;

            var accumulator = Vector512<int>.Zero;
            for (; i <= length - Vector512<int>.Count; i += Vector512<int>.Count)
                accumulator = Avx512F.Add(accumulator, Vector512.LoadUnsafe(ref start, (nuint)i));

            int sum = Vector512.Sum(accumulator);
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

            if (length >= Vector512<int>.Count)
            {
                var minimum = Vector512.LoadUnsafe(ref start);
                var maximum = minimum;
                for (i = Vector512<int>.Count; i <= length - Vector512<int>.Count; i += Vector512<int>.Count)
                {
                    var values = Vector512.LoadUnsafe(ref start, (nuint)i);
                    minimum = Avx512F.Min(minimum, values);
                    maximum = Avx512F.Max(maximum, values);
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

        public float DotProduct(float[] a, float[] b)
        {
            EnsureSupported();
            ArrayGuard.SameLength(a, b);
            ref float startA = ref MemoryMarshal.GetArrayDataReference(a);
            ref float startB = ref MemoryMarshal.GetArrayDataReference(b);
            int length = a.Length, i = 0;

            var accumulator = Vector512<float>.Zero;
            for (; i <= length - Vector512<float>.Count; i += Vector512<float>.Count)
                accumulator = Avx512F.FusedMultiplyAdd(Vector512.LoadUnsafe(ref startA, (nuint)i), Vector512.LoadUnsafe(ref startB, (nuint)i), accumulator);

            float sum = Vector512.Sum(accumulator);
            for (; i < length; i++)
                sum += a[i] * b[i];
            return sum;
        }

        public int SumGreaterThan(int[] data, int threshold)
        {
            EnsureSupported();
            ref int start = ref MemoryMarshal.GetArrayDataReference(data);
            int length = data.Length, i = 0;

            var thresholds = Vector512.Create(threshold);
            var accumulator = Vector512<int>.Zero;
            for (; i <= length - Vector512<int>.Count; i += Vector512<int>.Count)
            {
                var values = Vector512.LoadUnsafe(ref start, (nuint)i);
                var mask = Avx512F.CompareGreaterThan(values, thresholds);
                accumulator = Avx512F.Add(accumulator, Avx512F.And(values, mask));
            }

            int sum = Vector512.Sum(accumulator);
            for (; i < length; i++)
            {
                if (data[i] > threshold)
                    sum += data[i];
            }

            return sum;
        }

        /// <summary>Avx512BW.AddSaturate = vpaddusb na rejestrze zmm: 64 bajty w jednej instrukcji.</summary>
        public void AddSaturate(byte[] source, byte value, byte[] destination)
        {
            EnsureSupported();
            ArrayGuard.DestinationFits(source, destination);
            ref byte src = ref MemoryMarshal.GetArrayDataReference(source);
            ref byte dst = ref MemoryMarshal.GetArrayDataReference(destination);
            int length = source.Length, i = 0;

            var addend = Vector512.Create(value);
            for (; i <= length - Vector512<byte>.Count; i += Vector512<byte>.Count)
                Avx512BW.AddSaturate(Vector512.LoadUnsafe(ref src, (nuint)i), addend).StoreUnsafe(ref dst, (nuint)i);

            for (; i < length; i++)
                destination[i] = (byte)Math.Min(source[i] + value, byte.MaxValue);
        }

        private void EnsureSupported()
        {
            if (!IsSupported)
                throw new PlatformNotSupportedException("Ten procesor nie obsługuje AVX-512 (F + BW) – implementacja AVX-512 nie może działać.");
        }
    }
}
