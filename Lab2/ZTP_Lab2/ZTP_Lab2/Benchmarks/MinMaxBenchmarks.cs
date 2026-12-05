using BenchmarkDotNet.Attributes;
using ZTP_Lab2.Data;
using ZTP_Lab2.Operations;

namespace ZTP_Lab2.Benchmarks
{
    /// <summary>
    /// Minimum i maksimum naraz – dwie redukcje w jednym przejściu (Vector.Min/Max, vpminsd/vpmaxsd).
    /// Dane z pełnego zakresu int.
    ///
    /// Czego szukać w wynikach BenchmarkDotNet:
    /// - LINQ robi dwa osobne przejścia (Min() i Max()), ale każde jest wewnętrznie zwektoryzowane – porównaj z pętlą skalarną;
    /// - pętla skalarna ma dwa skoki warunkowe na element, ale dobrze przewidywalne (minimum zmienia się rzadko);
    /// - AVX2/AVX-512 robią redukcję poziomą tasowaniem linii, Vector&lt;T&gt; – pętlą po liniach; przy dużym N to bez znaczenia,
    ///   bo redukcja wykonuje się raz.
    /// </summary>
    public class MinMaxBenchmarks
    {
        private int[] _data = [];

        [Params(1_000, 100_000, 10_000_000)]
        public int N { get; set; }

        [GlobalSetup]
        public void Setup() => _data = TestData.RandomInts(N, int.MinValue, int.MaxValue);

        [Benchmark]
        public (int Min, int Max) Linq() => Implementations.Linq.MinMax(_data);

        [Benchmark(Baseline = true)]
        public (int Min, int Max) Scalar() => Implementations.Scalar.MinMax(_data);

        [Benchmark]
        public (int Min, int Max) VectorT() => Implementations.VectorT.MinMax(_data);

        [Benchmark]
        public (int Min, int Max) Avx2() => Implementations.Avx2.MinMax(_data);

        [Benchmark]
        public (int Min, int Max) Avx512() => Implementations.Avx512.MinMax(_data);
    }
}
