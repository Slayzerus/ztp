using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Reports;

namespace ZTP_Lab2.Benchmarks
{
    /// <summary>
    /// Wspólna konfiguracja BenchmarkDotNet dla wszystkich klas.
    /// DefaultConfig już zawiera eksport wyników do Markdown (GitHub), HTML i CSV – pliki trafiają do
    /// BenchmarkDotNet.Artifacts/results w katalogu, z którego uruchomiono program.
    /// </summary>
    public static class BenchmarkConfig
    {
        public static IConfig Create() =>
            DefaultConfig.Instance
                // Kolumny Gen0 / Allocated – nawiązanie do Lab1: SIMD nie alokuje nic, LINQ z lambdą już tak.
                .AddDiagnoser(MemoryDiagnoser.Default)
                // Kolumna Ratio jako „3.20x faster” / „1.50x slower” względem metody oznaczonej Baseline = true.
                .WithSummaryStyle(SummaryStyle.Default.WithRatioStyle(RatioStyle.Trend));
    }
}
