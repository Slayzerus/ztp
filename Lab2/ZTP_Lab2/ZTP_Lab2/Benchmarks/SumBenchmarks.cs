using BenchmarkDotNet.Attributes;
using ZTP_Lab2.Data;
using ZTP_Lab2.Operations;

namespace ZTP_Lab2.Benchmarks
{
    /// <summary>
    /// Suma int[] – najprostsza redukcja. Wersje SIMD dodają Vector&lt;int&gt;.Count elementów jedną instrukcją.
    ///
    /// Rozmiary danych dobrane do pamięci podręcznej: N = 1 000 → 4 KB (L1), 100 000 → 400 KB (L2), 10 000 000 → 40 MB (RAM).
    ///
    /// Czego szukać w wynikach BenchmarkDotNet:
    /// - dla danych w cache Vector&lt;T&gt; jest kilka razy szybszy od pętli (8 intów na instrukcję przy AVX2), AVX-512 jeszcze
    ///   szybszy (16 intów), a 4 akumulatory pomagają dodatkowo, bo jedna suma tworzy łańcuch zależności;
    /// - dla 10 mln elementów przewaga topnieje – procesor czeka na pamięć, a nie na obliczenia;
    /// - LINQ: Enumerable.Sum dla int[] jest w .NET 8+ wewnętrznie zwektoryzowany, więc wypada dużo lepiej, niż można by sądzić;
    /// - raport disassemblera (plik *-asm.md w results): w VectorT i Avx2 instrukcja vpaddd na rejestrach ymm, w Avx512 – zmm,
    ///   w pętli skalarnej – zwykłe add na rejestrach ogólnego przeznaczenia.
    /// </summary>
    [DisassemblyDiagnoser(maxDepth: 2)]
    public class SumBenchmarks
    {
        private int[] _data = [];

        [Params(1_000, 100_000, 10_000_000)]
        public int N { get; set; }

        [GlobalSetup]
        public void Setup() => _data = TestData.RandomInts(N, TestData.SmallMin, TestData.SmallMaxExclusive);

        [Benchmark]
        public int Linq() => Implementations.Linq.Sum(_data);

        [Benchmark(Baseline = true)]
        public int Scalar() => Implementations.Scalar.Sum(_data);

        [Benchmark]
        public int VectorT() => Implementations.VectorT.Sum(_data);

        [Benchmark]
        public int VectorTUnrolled() => Implementations.VectorT.SumUnrolled(_data);

        [Benchmark]
        public int Avx2() => Implementations.Avx2.Sum(_data);

        [Benchmark]
        public int Avx512() => Implementations.Avx512.Sum(_data);
    }
}
