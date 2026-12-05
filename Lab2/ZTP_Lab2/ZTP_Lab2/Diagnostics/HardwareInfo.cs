using System.Diagnostics;
using System.Numerics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.X86;
using Microsoft.Win32;

namespace ZTP_Lab2.Diagnostics
{
    /// <summary>
    /// Informacje o środowisku i możliwościach SIMD – odpowiednik panelu „Pamięć procesu” z Lab1.
    /// Wartości dotyczą bieżącego procesu: zmienne DOTNET_MaxVectorTBitWidth / DOTNET_EnableHWIntrinsic ustawione
    /// przed startem zmieniają Vector&lt;int&gt;.Count (tak działają joby w VectorWidthBenchmarks).
    /// </summary>
    public static class HardwareInfo
    {
        private const int NameWidth = 36;

        /// <summary>Czy zestaw został skompilowany z optymalizacjami (Release). Pomiary w Debug nie mają sensu.</summary>
        public static bool IsOptimizedBuild
        {
            get
            {
                var debuggable = typeof(HardwareInfo).Assembly.GetCustomAttribute<DebuggableAttribute>();
                return debuggable is null || !debuggable.IsJITOptimizerDisabled;
            }
        }

        public static void Print()
        {
            Section("Środowisko");
            Row(".NET", RuntimeInformation.FrameworkDescription);
            Row("System", $"{RuntimeInformation.OSDescription} ({RuntimeInformation.OSArchitecture})");
            Row("Procesor", ProcessorName());
            Row("Wątki sprzętowe", Environment.ProcessorCount);
            Row("Kompilacja", IsOptimizedBuild ? "Release (JIT optymalizuje kod)" : "Debug (JIT NIE optymalizuje – pomiary bez sensu)");
            Row("Debugger podłączony", YesNo(Debugger.IsAttached));

            Section("SIMD przenośne: System.Numerics.Vector<T>");
            Row("Vector.IsHardwareAccelerated", YesNo(Vector.IsHardwareAccelerated));
            Row("Rozmiar Vector<T>", $"{Vector<byte>.Count * 8} bit");
            Row("Vector<byte>.Count", Vector<byte>.Count);
            Row("Vector<int>.Count", $"{Vector<int>.Count}   ← tyle intów przetwarza jedna instrukcja Vector<T>");
            Row("Vector<float>.Count", Vector<float>.Count);
            Row("Vector<long>.Count", Vector<long>.Count);

            Section("SIMD o stałej szerokości: System.Runtime.Intrinsics");
            Row("Vector128.IsHardwareAccelerated", YesNo(Vector128.IsHardwareAccelerated));
            Row("Vector256.IsHardwareAccelerated", YesNo(Vector256.IsHardwareAccelerated));
            Row("Vector512.IsHardwareAccelerated", YesNo(Vector512.IsHardwareAccelerated));
            Row("x86: SSE2 / SSE4.1", $"{YesNo(Sse2.IsSupported)} / {YesNo(Sse41.IsSupported)}");
            Row("x86: AVX / AVX2 / FMA", $"{YesNo(Avx.IsSupported)} / {YesNo(Avx2.IsSupported)} / {YesNo(Fma.IsSupported)}");
            Row("x86: AVX-512 F / BW", $"{YesNo(Avx512F.IsSupported)} / {YesNo(Avx512BW.IsSupported)}");
            Row("ARM: AdvSimd (NEON)", YesNo(AdvSimd.IsSupported));

            Section("Zmienne środowiskowe DOTNET_*");
            var variables = Environment.GetEnvironmentVariables().Keys
                .OfType<string>()
                .Where(key => key.StartsWith("DOTNET_", StringComparison.OrdinalIgnoreCase))
                .Order(StringComparer.OrdinalIgnoreCase)
                .ToList();
            if (variables.Count == 0)
                Row("(brak)", "domyślne ustawienia JIT");
            foreach (string name in variables)
                Row(name, Environment.GetEnvironmentVariable(name));
        }

        public static string YesNo(bool value) => value ? "tak" : "nie";

        private static string ProcessorName()
        {
            if (OperatingSystem.IsWindows())
            {
                using var key = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\CentralProcessor\0");
                if (key?.GetValue("ProcessorNameString") is string name)
                    return name.Trim();
            }

            return RuntimeInformation.ProcessArchitecture.ToString();
        }

        private static void Section(string title)
        {
            Console.WriteLine();
            Console.WriteLine($"=== {title} ===");
        }

        private static void Row(string name, object? value) => Console.WriteLine($"  {name.PadRight(NameWidth)} {value}");
    }
}
