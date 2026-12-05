using BenchmarkDotNet.Attributes;
using ZTP_Lab2.Data;
using ZTP_Lab2.Operations;

namespace ZTP_Lab2.Benchmarks
{
    /// <summary>
    /// Iloczyn skalarny float[] · float[] – typowa operacja w grafice, ML i przetwarzaniu sygnałów.
    /// Wersje SIMD używają FMA (a·b + c jedną instrukcją).
    ///
    /// Czego szukać w wynikach BenchmarkDotNet:
    /// - LINQ (Zip + Sum) jest bardzo wolny: delegat na każdy element, krotki, enumeratory i alokacje (kolumna Allocated);
    /// - SIMD czyta dwie tablice naraz, więc przy 10 mln elementów (2 × 40 MB) ograniczenie przepustowością RAM widać jeszcze
    ///   wyraźniej niż w sumie;
    /// - wyniki SIMD różnią się od skalarnych na ostatnich bitach (inna kolejność dodawania float) – to normalne, nie błąd.
    /// </summary>
    public class DotProductBenchmarks
    {
        private float[] _a = [];
        private float[] _b = [];

        [Params(1_000, 100_000, 10_000_000)]
        public int N { get; set; }

        [GlobalSetup]
        public void Setup()
        {
            _a = TestData.RandomFloats(N, seed: TestData.DefaultSeed);
            _b = TestData.RandomFloats(N, seed: TestData.DefaultSeed + 1);
        }

        [Benchmark]
        public float Linq() => Implementations.Linq.DotProduct(_a, _b);

        [Benchmark(Baseline = true)]
        public float Scalar() => Implementations.Scalar.DotProduct(_a, _b);

        [Benchmark]
        public float VectorT() => Implementations.VectorT.DotProduct(_a, _b);

        [Benchmark]
        public float Avx2() => Implementations.Avx2.DotProduct(_a, _b);

        [Benchmark]
        public float Avx512() => Implementations.Avx512.DotProduct(_a, _b);
    }
}
