using System.Numerics;
using ZTP_Lab2.Data;
using ZTP_Lab2.Operations;

namespace ZTP_Lab2.Diagnostics
{
    /// <summary>
    /// Sprawdza, czy każda implementacja liczy to samo co pętla skalarna – zanim cokolwiek zmierzymy.
    /// Szybki, ale błędny kod nie jest optymalizacją (Lab1: „wyniki identyczne jak w wersji zoptymalizowanej”).
    ///
    /// Największe ryzyko w SIMD to ogon: elementy, które nie wypełniły całego wektora. Dlatego testujemy długości
    /// wokół wielokrotności 4, 8, 16 i 32 (szerokości wektorów int i byte), a w AddSaturate sprawdzamy dodatkowo,
    /// czy nic nie zostało zapisane za końcem danych.
    /// </summary>
    public static class Verification
    {
        private static readonly int[] Lengths = [0, 1, 3, 7, 8, 9, 15, 16, 17, 31, 33, 63, 65, 1000, 1023, 4099, 100_003];
        private static readonly int[] Thresholds = [TestData.BranchThreshold, -1, 255];
        private static readonly byte[] SaturateValues = [0, 1, 100, 255];
        private static readonly string[] Operations = ["Sum", "MinMax", "DotProduct", "SumGreaterThan", "AddSaturate"];

        private const int NameWidth = 44;
        private const int CellWidth = 16;
        private const int GuardBytes = 7;
        private const byte Sentinel = 0xAA;

        /// <returns><c>true</c>, gdy wszystkie sprawdzone implementacje dały poprawne wyniki.</returns>
        public static bool Run()
        {
            Console.WriteLine();
            Console.WriteLine("=== Weryfikacja poprawności: każda implementacja vs pętla skalarna ===");
            Console.WriteLine($"  Długości tablic: {string.Join(", ", Lengths)}");
            Console.WriteLine($"  (także niepodzielne przez Vector<int>.Count = {Vector<int>.Count} i Vector<byte>.Count = {Vector<byte>.Count} – sprawdzamy ogon skalarny)");
            Console.WriteLine();

            var vectorT = Implementations.VectorT;
            var scalar = Implementations.Scalar;
            List<Target> targets =
            [
                .. Implementations.All.Where(o => !ReferenceEquals(o, scalar)).Select(Target.From),
                new("  + Vector<T> Sum, 4 akumulatory", true, Sum: vectorT.SumUnrolled),
                new("  + Vector<T> AddSaturate przez Min+Add", true, AddSaturate: vectorT.AddSaturateMinAdd),
                new("  + skalarna SumGreaterThan bez skoków", true, SumGreaterThan: scalar.SumGreaterThanBranchless),
            ];

            Console.WriteLine("  " + "Implementacja".PadRight(NameWidth) + string.Concat(Operations.Select(o => o.PadRight(CellWidth))));
            var failures = new List<string>();
            foreach (var target in targets)
            {
                string[] cells =
                [
                    Cell(target, "Sum", target.Sum, () => CheckSum(target.Sum!), failures),
                    Cell(target, "MinMax", target.MinMax, () => CheckMinMax(target.MinMax!), failures),
                    Cell(target, "DotProduct", target.DotProduct, () => CheckDotProduct(target.DotProduct!), failures),
                    Cell(target, "SumGreaterThan", target.SumGreaterThan, () => CheckSumGreaterThan(target.SumGreaterThan!), failures),
                    Cell(target, "AddSaturate", target.AddSaturate, () => CheckAddSaturate(target.AddSaturate!), failures),
                ];
                Console.WriteLine("  " + target.Name.PadRight(NameWidth) + string.Concat(cells.Select(c => c.PadRight(CellWidth))));
            }

            Console.WriteLine();
            if (failures.Count == 0)
            {
                Console.WriteLine("  Wszystkie sprawdzone implementacje zwracają poprawne wyniki.");
                return true;
            }

            Console.WriteLine("  BŁĘDY – benchmarki nie zostaną uruchomione:");
            foreach (string failure in failures)
                Console.WriteLine($"    {failure}");
            return false;
        }

        private static string Cell(Target target, string operation, Delegate? method, Func<string?> check, List<string> failures)
        {
            if (method is null)
                return "–";
            if (!target.IsSupported)
                return "pominięto";

            string? error;
            try
            {
                error = check();
            }
            catch (Exception ex)
            {
                error = $"{ex.GetType().Name}: {ex.Message}";
            }

            if (error is null)
                return "OK";

            failures.Add($"{target.Name.Trim()} / {operation}: {error}");
            return "BŁĄD";
        }

        private static string? CheckSum(Func<int[], int> sum)
        {
            foreach (int n in Lengths)
            {
                int[] data = TestData.RandomInts(n, TestData.SmallMin, TestData.SmallMaxExclusive, seed: n);
                int expected = Implementations.Scalar.Sum(data), actual = sum(data);
                if (actual != expected)
                    return $"n = {n}: oczekiwano {expected}, otrzymano {actual}";
            }

            return null;
        }

        private static string? CheckMinMax(Func<int[], (int Min, int Max)> minMax)
        {
            foreach (int n in Lengths.Where(n => n > 0))
            {
                int[] data = TestData.RandomInts(n, int.MinValue, int.MaxValue, seed: n);
                var expected = Implementations.Scalar.MinMax(data);
                var actual = minMax(data);
                if (actual != expected)
                    return $"n = {n}: oczekiwano {expected}, otrzymano {actual}";
            }

            return null;
        }

        /// <summary>
        /// Dodawanie float nie jest łączne: (a + b) + c ≠ a + (b + c) na ostatnich bitach. Wersje SIMD sumują w innej kolejności
        /// (kilka sum częściowych naraz), więc porównujemy z dokładnym wynikiem w double z tolerancją względną do Σ|aᵢ·bᵢ|.
        /// </summary>
        private static string? CheckDotProduct(Func<float[], float[], float> dotProduct)
        {
            foreach (int n in Lengths)
            {
                float[] a = TestData.RandomFloats(n, seed: n), b = TestData.RandomFloats(n, seed: n + 1);
                double exact = 0, magnitude = 0;
                for (int i = 0; i < n; i++)
                {
                    double product = (double)a[i] * b[i];
                    exact += product;
                    magnitude += Math.Abs(product);
                }

                double tolerance = 1e-5 * magnitude + 1e-6;
                float actual = dotProduct(a, b);
                if (Math.Abs(actual - exact) > tolerance)
                    return $"n = {n}: dokładnie {exact:R}, otrzymano {actual:R} (tolerancja {tolerance:G3})";
            }

            return null;
        }

        private static string? CheckSumGreaterThan(Func<int[], int, int> sumGreaterThan)
        {
            foreach (int n in Lengths)
            {
                int[] data = TestData.RandomInts(n, 0, TestData.ByteRangeMaxExclusive, seed: n);
                foreach (int threshold in Thresholds)
                {
                    int expected = Implementations.Scalar.SumGreaterThan(data, threshold), actual = sumGreaterThan(data, threshold);
                    if (actual != expected)
                        return $"n = {n}, próg {threshold}: oczekiwano {expected}, otrzymano {actual}";
                }
            }

            return null;
        }

        private static string? CheckAddSaturate(Action<byte[], byte, byte[]> addSaturate)
        {
            foreach (int n in Lengths)
            {
                byte[] source = TestData.RandomBytes(n, seed: n);
                foreach (byte value in SaturateValues)
                {
                    // Tablice docelowe są dłuższe o kilka bajtów-strażników: jeśli implementacja zapisze coś za końcem danych, wykryjemy to.
                    byte[] expected = new byte[n + GuardBytes], actual = new byte[n + GuardBytes];
                    Array.Fill(expected, Sentinel);
                    Array.Fill(actual, Sentinel);

                    Implementations.Scalar.AddSaturate(source, value, expected);
                    addSaturate(source, value, actual);

                    int mismatch = expected.AsSpan().CommonPrefixLength(actual);
                    if (mismatch < expected.Length)
                    {
                        string where = mismatch >= n ? "zapis za końcem danych" : $"indeks {mismatch}";
                        return $"n = {n}, value = {value}: {where} – oczekiwano {expected[mismatch]}, otrzymano {actual[mismatch]}";
                    }
                }
            }

            return null;
        }

        private sealed record Target(
            string Name,
            bool IsSupported,
            Func<int[], int>? Sum = null,
            Func<int[], (int Min, int Max)>? MinMax = null,
            Func<float[], float[], float>? DotProduct = null,
            Func<int[], int, int>? SumGreaterThan = null,
            Action<byte[], byte, byte[]>? AddSaturate = null)
        {
            public static Target From(IArrayOperations operations) => new(
                operations.Name,
                operations.IsSupported,
                operations.Sum,
                operations.MinMax,
                operations.DotProduct,
                operations.SumGreaterThan,
                operations.AddSaturate);
        }
    }
}
