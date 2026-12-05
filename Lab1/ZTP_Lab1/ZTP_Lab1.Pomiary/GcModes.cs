using System.Diagnostics;
using System.Runtime;
using System.Text.Json;
using ZTP_Lab1.Diagnostics;
using ZTP_Lab1.Imaging;

namespace ZTP_Lab1.Pomiary
{
    /// <summary>
    /// Wpływ konfiguracji GC. Tryb GC ustala środowisko uruchomieniowe przy starcie procesu, więc każda konfiguracja to osobny
    /// proces potomny tego samego programu z innymi zmiennymi środowiskowymi (odpowiedniki ustawień z .csproj):
    /// - Workstation – domyślny GC aplikacji desktopowych,
    /// - Server – DOTNET_gcServer=1 (= ServerGarbageCollection w ZTP_Lab1.csproj),
    /// - Server + LOHThreshold 1,2 GB – dodatkowo DOTNET_GCLOHThreshold (= System.GC.LOHThreshold w ZTP_Lab1.csproj):
    ///   tablice mniejsze niż 1,2 GB trafiają do zwykłej sterty (gen0) zamiast na Large Object Heap.
    /// </summary>
    public static class GcModes
    {
        private const string ResultPrefix = "RESULT:";
        private const int Width = 1280;
        private const int Height = 720;

        private static readonly (string Mode, Dictionary<string, string> Variables)[] Modes =
        [
            ("Workstation", []),
            ("Server", new() { ["DOTNET_gcServer"] = "1" }),
            ("Server + LOHThreshold 1,2 GB", new() { ["DOTNET_gcServer"] = "1", ["DOTNET_GCLOHThreshold"] = "0x47868C00" }),
        ];

        public static List<GcModeResult> Run()
        {
            var results = new List<GcModeResult>();
            foreach (var (mode, variables) in Modes)
            {
                foreach (string implementation in new[] { "optimized", "naive" })
                {
                    var result = RunChild(mode, variables, implementation);
                    results.Add(result);
                    Console.WriteLine($"  {mode,-30} {result.Implementation,-16} IsServerGC={result.IsServerGc,-5} {result.ElapsedMs,9:0} ms  " +
                                      $"alokacje {Measure.ToMb(result.AllocatedBytes),8:0} MB  GC {result.Gen0}/{result.Gen1}/{result.Gen2}  " +
                                      $"pauzy {result.GcPauseMs,7:0.0} ms  szczyt WS {Measure.ToMb(result.PeakWorkingSetBytes),7:0} MB");
                }
            }

            return results;
        }

        private static GcModeResult RunChild(string mode, Dictionary<string, string> variables, string implementation)
        {
            var startInfo = new ProcessStartInfo(Environment.ProcessPath!)
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
            };
            startInfo.ArgumentList.Add("--gc-child");
            startInfo.ArgumentList.Add(mode);
            startInfo.ArgumentList.Add(implementation);
            startInfo.Environment.Remove("DOTNET_gcServer");
            startInfo.Environment.Remove("DOTNET_GCLOHThreshold");
            foreach (var (name, value) in variables)
                startInfo.Environment[name] = value;

            using var process = Process.Start(startInfo) ?? throw new InvalidOperationException("Nie udało się uruchomić procesu potomnego.");
            string output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();
            string? line = output.Split('\n').Select(l => l.Trim()).LastOrDefault(l => l.StartsWith(ResultPrefix, StringComparison.Ordinal));
            if (process.ExitCode != 0 || line is null)
                throw new InvalidOperationException($"Proces potomny ({mode}, {implementation}) zakończył się błędem:\n{output}");

            return JsonSerializer.Deserialize<GcModeResult>(line[ResultPrefix.Length..])!;
        }

        /// <summary>Kod procesu potomnego: pipeline w jednej implementacji, wynik jako jedna linia JSON na stdout.</summary>
        public static int RunInChild(string mode, string implementation)
        {
            IImageProcessor processor = implementation == "naive" ? new NaiveImageProcessor() : new OptimizedImageProcessor();
            int iterations = implementation == "naive" ? 1 : 10;
            var source = TestImageGenerator.CreateMandelbrot(Width, Height);
            Operations.Pipeline(processor, TestImageGenerator.CreateMandelbrot(320, 180), keep: null);
            MemoryStats.ForceFullCollection();

            TimeSpan pauseBefore = GC.GetTotalPauseDuration();
            var (_, sample) = Measure.Run(() =>
            {
                PixelBuffer result = source;
                for (int i = 0; i < iterations; i++)
                    result = Operations.Pipeline(processor, source, keep: null);
                return result;
            });
            double pauseMs = (GC.GetTotalPauseDuration() - pauseBefore).TotalMilliseconds;

            using var self = Process.GetCurrentProcess();
            self.Refresh();
            string lohThreshold = AppContext.GetData("GCLOHThreshold")?.ToString()
                ?? Environment.GetEnvironmentVariable("DOTNET_GCLOHThreshold")
                ?? "domyślny (85 000 B)";
            var result = new GcModeResult(mode, processor.Name, GCSettings.IsServerGC, lohThreshold, iterations,
                sample.ElapsedMs, sample.AllocatedBytes, sample.Gen0, sample.Gen1, sample.Gen2, pauseMs, self.PeakWorkingSet64);
            Console.WriteLine(ResultPrefix + JsonSerializer.Serialize(result));
            return 0;
        }
    }
}
