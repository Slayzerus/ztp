namespace ZTP_Lab2.Data
{
    public enum DataOrder
    {
        Random,
        Sorted,
    }

    /// <summary>
    /// Deterministyczne dane testowe (stałe ziarno) – każde uruchomienie benchmarku i weryfikacji widzi te same liczby,
    /// więc wyniki da się porównywać między przebiegami. Odpowiednik TestImageGenerator z Lab1.
    /// </summary>
    public static class TestData
    {
        public const int DefaultSeed = 2026;

        /// <summary>
        /// Zakres dla sumy: symetryczny [-1000, 1000], więc suma losowych wartości zostaje daleko od int.MaxValue
        /// (ważne dla LINQ – Enumerable.Sum sprawdza przepełnienie i rzuciłby OverflowException).
        /// </summary>
        public const int SmallMin = -1000;

        public const int SmallMaxExclusive = 1001;

        /// <summary>
        /// Wartości 0–255 i próg 128 w scenariuszu przewidywania skoków – jak w słynnym pytaniu ze StackOverflow
        /// „Why is processing a sorted array faster than processing an unsorted array?”.
        /// </summary>
        public const int ByteRangeMaxExclusive = 256;

        public const int BranchThreshold = 128;

        public static int[] RandomInts(int length, int minInclusive, int maxExclusive, int seed = DefaultSeed)
        {
            var random = new Random(seed);
            var data = new int[length];
            for (int i = 0; i < data.Length; i++)
                data[i] = random.Next(minInclusive, maxExclusive);
            return data;
        }

        /// <summary>Liczby z przedziału [-1, 1).</summary>
        public static float[] RandomFloats(int length, int seed = DefaultSeed)
        {
            var random = new Random(seed);
            var data = new float[length];
            for (int i = 0; i < data.Length; i++)
                data[i] = (float)(random.NextDouble() * 2 - 1);
            return data;
        }

        public static byte[] RandomBytes(int length, int seed = DefaultSeed)
        {
            var data = new byte[length];
            new Random(seed).NextBytes(data);
            return data;
        }

        /// <summary>Zwraca dane w żądanej kolejności (dla <see cref="DataOrder.Sorted"/> – posortowaną kopię).</summary>
        public static int[] InOrder(int[] data, DataOrder order)
        {
            if (order == DataOrder.Random)
                return data;

            var sorted = (int[])data.Clone();
            Array.Sort(sorted);
            return sorted;
        }
    }
}
