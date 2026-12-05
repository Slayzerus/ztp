using System.Runtime;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace ZTP_Lab1.Pomiary
{
    /// <summary>
    /// Program pomiarowy do sprawozdania z Lab1 – mierzy to samo, co aplikacja MAUI pokazuje w panelu „Pamięć procesu”,
    /// ale powtarzalnie i z zapisem wyników do JSON (tabele i wykresy w sprawozdaniu).
    ///
    /// Uruchamianie: dotnet run -c Release -- [ścieżka wyniku .json]
    /// </summary>
    public static class Program
    {
        public static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            if (args is ["--gc-child", var mode, var implementation])
                return GcModes.RunInChild(mode, implementation);

            string output = args.Length > 0 ? args[0] : Path.Combine(AppContext.BaseDirectory, "lab1-pomiary.json");
            Console.WriteLine("ZTP Lab1 – program pomiarowy (pamięć i czas: implementacja naiwna vs zoptymalizowana)");
            Console.WriteLine($"  {RuntimeInformation.FrameworkDescription}, GC: {(GCSettings.IsServerGC ? "Server" : "Workstation")}, " +
                              $"wątki: {Environment.ProcessorCount}");

            Console.WriteLine();
            Console.WriteLine("[1/5] Operacje na obrazie (mediana z powtórzeń, przed każdym pełne GC)");
            var operations = OperationMeasurements.Run();

            Console.WriteLine();
            Console.WriteLine("[2/5] Oś czasu pamięci podczas testu obciążeniowego");
            var timelines = MemoryTimeline.Run();

            Console.WriteLine();
            Console.WriteLine("[3/5] Wyciek #1 – statyczna historia wyników");
            var historyLeak = LeakScenarios.RunHistoryLeak();

            Console.WriteLine();
            Console.WriteLine("[4/5] Wyciek #2 – nieodpięte zdarzenie (model bez UI)");
            var eventLeak = LeakScenarios.RunEventLeak();

            Console.WriteLine();
            Console.WriteLine("[5/5] Konfiguracje GC (procesy potomne)");
            var gcModes = GcModes.Run();

            var environment = new EnvironmentInfo(
                RuntimeInformation.FrameworkDescription,
                RuntimeInformation.OSDescription,
                Environment.ProcessorCount,
                GC.GetGCMemoryInfo().TotalAvailableMemoryBytes,
                GCSettings.IsServerGC,
                DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            var results = new Lab1Results(environment, operations, timelines, historyLeak, eventLeak, gcModes);

            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(output))!);
            var options = new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
            File.WriteAllText(output, JsonSerializer.Serialize(results, options));
            Console.WriteLine();
            Console.WriteLine($"Zapisano wyniki: {Path.GetFullPath(output)}");
            return 0;
        }
    }
}
