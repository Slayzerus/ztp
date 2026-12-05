using BenchmarkDotNet.Attributes;
using ZTP_Lab2.Data;
using ZTP_Lab2.Operations;

namespace ZTP_Lab2.Benchmarks
{
    /// <summary>
    /// Dodawanie z nasyceniem na bajtach: dst[i] = min(src[i] + 100, 255) – np. rozjaśnianie obrazu z Lab1.
    /// Na bajtach wektor mieści 4× więcej elementów niż na intach: Vector&lt;byte&gt;.Count = 32 przy AVX2, 64 przy AVX-512.
    ///
    /// Czego szukać w wynikach BenchmarkDotNet:
    /// - największe przyspieszenia SIMD w całym projekcie, często ponad 100×, czyli więcej niż 32 elementy na instrukcję.
    ///   Powód: w pętli skalarnej Math.Min kompiluje się do skoku warunkowego (cmp ecx,255 / jle), a dla losowych bajtów
    ///   i value = 100 warunek jest spełniony w ok. 39% przypadków – procesor często źle przewiduje skok (jak w scenariuszu #1).
    ///   SIMD liczy bez skoków, więc zyskuje podwójnie: szerokość wektora + brak błędnych przewidywań;
    /// - LINQ alokuje całą tablicę wynikową (kolumna Allocated ≈ N bajtów) – to samo zjawisko co w trybie naiwnym w Lab1;
    /// - VectorT (Vector.AddSaturate z .NET 10) ≈ Avx2 – ta sama instrukcja vpaddusb;
    ///   VectorTMinAdd (ręczna technika sprzed .NET 10: Min + Add) potrzebuje dwóch instrukcji – zobacz, ile to kosztuje.
    /// </summary>
    public class AddSaturateBenchmarks
    {
        private const byte Value = 100;

        private byte[] _source = [];
        private byte[] _destination = [];

        [Params(1_000, 100_000, 10_000_000)]
        public int N { get; set; }

        [GlobalSetup]
        public void Setup()
        {
            _source = TestData.RandomBytes(N);
            _destination = new byte[N];
        }

        [Benchmark]
        public void Linq() => Implementations.Linq.AddSaturate(_source, Value, _destination);

        [Benchmark(Baseline = true)]
        public void Scalar() => Implementations.Scalar.AddSaturate(_source, Value, _destination);

        [Benchmark]
        public void VectorT() => Implementations.VectorT.AddSaturate(_source, Value, _destination);

        [Benchmark]
        public void VectorTMinAdd() => Implementations.VectorT.AddSaturateMinAdd(_source, Value, _destination);

        [Benchmark]
        public void Avx2() => Implementations.Avx2.AddSaturate(_source, Value, _destination);

        [Benchmark]
        public void Avx512() => Implementations.Avx512.AddSaturate(_source, Value, _destination);
    }
}
