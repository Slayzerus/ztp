using System.Text;
using BenchmarkDotNet.Running;
using ZTP_Lab2.Benchmarks;
using ZTP_Lab2.Diagnostics;

namespace ZTP_Lab2
{
    /// <summary>
    /// ZTP Lab2 – wydajność operacji na tablicach i SIMD, mierzona biblioteką BenchmarkDotNet.
    ///
    /// Uruchamianie (zawsze w Release):
    ///   dotnet run -c Release                          – informacje o SIMD, weryfikacja, menu wyboru benchmarków
    ///   dotnet run -c Release -- info                  – tylko informacje o SIMD i weryfikacja
    ///   dotnet run -c Release -- --filter *Sum*        – wybrane benchmarki (filtr po nazwie)
    ///   dotnet run -c Release -- --filter * --job short – wszystko, krótszy (mniej dokładny) pomiar
    /// </summary>
    public static class Program
    {
        public static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("ZTP Lab2 – wydajność operacji na tablicach i SIMD (BenchmarkDotNet)");

            HardwareInfo.Print();

            if (!Verification.Run())
                return 1;

            if (!HardwareInfo.IsOptimizedBuild)
            {
                Console.WriteLine();
                Console.WriteLine("UWAGA: to jest kompilacja Debug. BenchmarkDotNet odrzuci niezoptymalizowany kod –");
                Console.WriteLine("uruchom program poleceniem: dotnet run -c Release");
            }

            if (args is ["info"])
                return 0;

            Console.WriteLine();
            Console.WriteLine("Wyniki (Markdown, HTML, CSV) trafią do katalogu BenchmarkDotNet.Artifacts/results.");
            Console.WriteLine();

            var summaries = BenchmarkSwitcher
                .FromAssembly(typeof(Program).Assembly)
                .Run(args, BenchmarkConfig.Create())
                .ToList();

            bool failed = summaries.Any(s => s.HasCriticalValidationErrors || s.Reports.Any(r => !r.Success));
            return failed ? 1 : 0;
        }
    }
}
