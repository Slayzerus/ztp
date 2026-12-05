using System.Numerics;
using System.Runtime.Intrinsics;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Reports;
using BenchmarkDotNet.Running;
using ZTP_Lab2.Data;
using ZTP_Lab2.Operations;

namespace ZTP_Lab2.Benchmarks
{
    /// <summary>
    /// SCENARIUSZ #2 – ten sam kod Vector&lt;T&gt; przy różnych wartościach Vector&lt;int&gt;.Count.
    ///
    /// Szerokość Vector&lt;T&gt; JIT ustala raz, przy starcie procesu, więc każda szerokość to osobny job BenchmarkDotNet
    /// (osobny proces) z inną zmienną środowiskową – patrz <see cref="VectorWidthConfig"/>:
    /// - BezSIMD – DOTNET_EnableHWIntrinsic=0: brak instrukcji SIMD, Vector&lt;T&gt; jest emulowany programowo,
    /// - SIMD128 – DOTNET_MaxVectorTBitWidth=128: SSE, Vector&lt;int&gt;.Count = 4,
    /// - SIMD256 – DOTNET_MaxVectorTBitWidth=256: AVX2, Vector&lt;int&gt;.Count = 8 (domyślnie na x64),
    /// - SIMD512 – DOTNET_MaxVectorTBitWidth=512: AVX-512, Vector&lt;int&gt;.Count = 16 (tylko na procesorach z AVX-512).
    /// Kolumna „Vector‹int›.Count” pokazuje szerokość wynikającą z ustawień joba, a [GlobalSetup] wypisuje do logu
    /// wartość faktycznie widzianą w procesie benchmarku – można sprawdzić, że zmienne zadziałały.
    ///
    /// N = 100 000 (dane w L2), żeby mierzyć obliczenia, a nie czekanie na RAM.
    ///
    /// Uwaga: opcja <c>--job</c> z linii poleceń (np. <c>--job short</c>) nie zastępuje tych czterech jobów, tylko dokłada
    /// piąty (bez zmiennych, czyli domyślne 256 bit). Ta klasa zawsze mierzy z domyślną dokładnością – trwa kilka minut.
    ///
    /// Czego szukać w wynikach BenchmarkDotNet:
    /// - Ratio VectorT względem pętli skalarnej rośnie razem z Vector&lt;int&gt;.Count (4 → 8 → 16), choć zwykle wolniej niż liniowo;
    /// - w jobie BezSIMD Vector&lt;T&gt; jest WOLNIEJSZY od zwykłej pętli – emulacja kosztuje więcej, niż daje
    ///   (dlatego w kodzie produkcyjnym sprawdza się Vector.IsHardwareAccelerated);
    /// - pętla skalarna ma podobny czas we wszystkich jobach – zmienne dotyczą SIMD, nie zwykłego kodu.
    /// </summary>
    [Config(typeof(VectorWidthConfig))]
    public class VectorWidthBenchmarks
    {
        private int[] _ints = [];
        private int[] _bytesAsInts = [];
        private byte[] _source = [];
        private byte[] _destination = [];

        [Params(100_000)]
        public int N { get; set; }

        [GlobalSetup]
        public void Setup()
        {
            _ints = TestData.RandomInts(N, TestData.SmallMin, TestData.SmallMaxExclusive);
            _bytesAsInts = TestData.RandomInts(N, 0, TestData.ByteRangeMaxExclusive);
            _source = TestData.RandomBytes(N);
            _destination = new byte[N];

            // Trafia do logu BenchmarkDotNet – potwierdzenie, jaką szerokość widzi proces z danym jobem.
            Console.WriteLine($"// [VectorWidth] Vector<int>.Count = {Vector<int>.Count}, Vector.IsHardwareAccelerated = {Vector.IsHardwareAccelerated}");
        }

        [Benchmark(Baseline = true), BenchmarkCategory("Sum")]
        public int ScalarSum() => Implementations.Scalar.Sum(_ints);

        [Benchmark, BenchmarkCategory("Sum")]
        public int VectorTSum() => Implementations.VectorT.Sum(_ints);

        /// <summary>Punkt odniesienia bez skoków, żeby porównanie nie zależało od przewidywania skoków (scenariusz #1).</summary>
        [Benchmark(Baseline = true), BenchmarkCategory("SumGreaterThan")]
        public int ScalarSumGreaterThan() => Implementations.Scalar.SumGreaterThanBranchless(_bytesAsInts, TestData.BranchThreshold);

        [Benchmark, BenchmarkCategory("SumGreaterThan")]
        public int VectorTSumGreaterThan() => Implementations.VectorT.SumGreaterThan(_bytesAsInts, TestData.BranchThreshold);

        [Benchmark(Baseline = true), BenchmarkCategory("AddSaturate")]
        public void ScalarAddSaturate() => Implementations.Scalar.AddSaturate(_source, 100, _destination);

        [Benchmark, BenchmarkCategory("AddSaturate")]
        public void VectorTAddSaturate() => Implementations.VectorT.AddSaturate(_source, 100, _destination);
    }

    /// <summary>Cztery joby różniące się tylko zmiennymi środowiskowymi JIT; Ratio liczone osobno w każdej kategorii i jobie.</summary>
    public sealed class VectorWidthConfig : ManualConfig
    {
        public const string EnableHWIntrinsic = "DOTNET_EnableHWIntrinsic";
        public const string MaxVectorTBitWidth = "DOTNET_MaxVectorTBitWidth";

        public VectorWidthConfig()
        {
            AddJob(Job.Default.WithEnvironmentVariable(EnableHWIntrinsic, "0").WithId("BezSIMD"));
            AddJob(Job.Default.WithEnvironmentVariable(MaxVectorTBitWidth, "128").WithId("SIMD128"));
            AddJob(Job.Default.WithEnvironmentVariable(MaxVectorTBitWidth, "256").WithId("SIMD256"));
            AddJob(Job.Default.WithEnvironmentVariable(MaxVectorTBitWidth, "512").WithId("SIMD512"));

            AddColumn(CategoriesColumn.Default, new VectorIntCountColumn());
            AddLogicalGroupRules(BenchmarkLogicalGroupRule.ByCategory);
        }
    }

    /// <summary>Własna kolumna tabeli wyników: ile intów mieści Vector&lt;T&gt; w danym jobie.</summary>
    public sealed class VectorIntCountColumn : IColumn
    {
        public string Id => nameof(VectorIntCountColumn);

        /// <summary>
        /// Znaki ‹ › zamiast &lt; &gt;: eksport HTML i Markdown nie escapuje nagłówków, więc „&lt;int&gt;” przeglądarka
        /// potraktowałaby jak znacznik HTML i nagłówek wyświetliłby się jako „Vector.Count”.
        /// </summary>
        public string ColumnName => "Vector‹int›.Count";

        public bool AlwaysShow => true;

        public ColumnCategory Category => ColumnCategory.Job;

        public int PriorityInCategory => 0;

        public bool IsNumeric => false;

        public UnitType UnitType => UnitType.Dimensionless;

        public string Legend => "Liczba intów w Vector‹T› wynikająca ze zmiennych środowiskowych joba (faktyczną wartość wypisuje [GlobalSetup] do logu)";

        /// <summary>Maksymalna szerokość wektora, którą ten procesor przyspiesza sprzętowo.</summary>
        private static int HardwareMaxBits =>
            Vector512.IsHardwareAccelerated ? 512 : Vector256.IsHardwareAccelerated ? 256 : 128;

        public string GetValue(Summary summary, BenchmarkCase benchmarkCase) => Describe(benchmarkCase.Job);

        public string GetValue(Summary summary, BenchmarkCase benchmarkCase, SummaryStyle style) => GetValue(summary, benchmarkCase);

        public bool IsAvailable(Summary summary) => true;

        public bool IsDefault(Summary summary, BenchmarkCase benchmarkCase) => false;

        public override string ToString() => ColumnName;

        private static string Describe(Job job)
        {
            var variables = job.Environment.EnvironmentVariables ?? [];
            string? Get(string key) => variables.FirstOrDefault(v => v.Key == key)?.Value;

            if (Get(VectorWidthConfig.EnableHWIntrinsic) == "0")
                return "4 (emulacja)";

            // Vector<T> ma co najmniej 128 bitów i nie przekroczy tego, co procesor obsługuje sprzętowo.
            if (int.TryParse(Get(VectorWidthConfig.MaxVectorTBitWidth), out int bits))
                return (Math.Clamp(bits, 128, HardwareMaxBits) / 32).ToString();

            return Vector<int>.Count.ToString();
        }
    }
}
