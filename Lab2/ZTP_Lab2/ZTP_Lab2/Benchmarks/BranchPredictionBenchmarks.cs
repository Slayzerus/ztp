using BenchmarkDotNet.Attributes;
using ZTP_Lab2.Data;
using ZTP_Lab2.Operations;

namespace ZTP_Lab2.Benchmarks
{
    /// <summary>
    /// SCENARIUSZ #1 – przewidywanie skoków (odpowiednik scenariuszy wycieków z Lab1).
    ///
    /// Suma elementów &gt; 128 z tablicy wartości 0–255: te same dane raz w losowej kolejności, raz posortowane.
    /// Procesor zgaduje wynik każdego <c>if</c> z wyprzedzeniem. Dla posortowanych danych warunek jest najpierw zawsze fałszywy,
    /// potem zawsze prawdziwy – zgaduje prawie bezbłędnie. Dla losowych myli się w ok. połowie przypadków, a każda pomyłka
    /// to opróżnienie potoku i kilkanaście straconych cykli.
    ///
    /// Czego szukać w wynikach BenchmarkDotNet:
    /// - ScalarIf: Random wielokrotnie wolniejsze niż Sorted – ten sam kod i te same liczby, inna kolejność;
    /// - ScalarBranchless, VectorT, Avx2: czas niezależny od kolejności – liczą maskami (Vector.GreaterThan, vpcmpgtd),
    ///   więc nie ma czego przewidywać. SIMD z natury jest bezskokowy;
    /// - Ratio dla Sorted i Random liczone osobno – porównaj też czasy bezwzględne między wierszami.
    /// </summary>
    public class BranchPredictionBenchmarks
    {
        private int[] _data = [];

        [Params(DataOrder.Random, DataOrder.Sorted)]
        public DataOrder Order { get; set; }

        [Params(1_000_000)]
        public int N { get; set; }

        [GlobalSetup]
        public void Setup() =>
            _data = TestData.InOrder(TestData.RandomInts(N, 0, TestData.ByteRangeMaxExclusive), Order);

        [Benchmark]
        public int Linq() => Implementations.Linq.SumGreaterThan(_data, TestData.BranchThreshold);

        [Benchmark(Baseline = true)]
        public int ScalarIf() => Implementations.Scalar.SumGreaterThan(_data, TestData.BranchThreshold);

        [Benchmark]
        public int ScalarBranchless() => Implementations.Scalar.SumGreaterThanBranchless(_data, TestData.BranchThreshold);

        [Benchmark]
        public int VectorT() => Implementations.VectorT.SumGreaterThan(_data, TestData.BranchThreshold);

        [Benchmark]
        public int Avx2() => Implementations.Avx2.SumGreaterThan(_data, TestData.BranchThreshold);
    }
}
