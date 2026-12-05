namespace ZTP_Lab2.Operations
{
    /// <summary>
    /// Implementacja skalarna: zwykła pętla <c>for</c>, jeden element na iterację. To punkt odniesienia (Baseline)
    /// we wszystkich benchmarkach i wzorzec poprawności dla pozostałych wersji.
    ///
    /// RyuJIT nie wektoryzuje pętli automatycznie (w przeciwieństwie do kompilatorów C/C++ z -O3), więc ten kod
    /// naprawdę przetwarza jeden element na raz. Wzorzec <c>for (i = 0; i &lt; data.Length; i++)</c> pozwala za to
    /// JIT-owi usunąć sprawdzanie zakresu tablicy.
    /// </summary>
    public sealed class ScalarArrayOperations : IArrayOperations
    {
        public string Name => "skalarna (pętla for)";

        public bool IsSupported => true;

        public int Sum(int[] data)
        {
            int sum = 0;
            for (int i = 0; i < data.Length; i++)
                sum += data[i];
            return sum;
        }

        public (int Min, int Max) MinMax(int[] data)
        {
            ArrayGuard.NotEmpty(data);
            int min = data[0], max = data[0];
            for (int i = 1; i < data.Length; i++)
            {
                int value = data[i];
                if (value < min)
                    min = value;
                if (value > max)
                    max = value;
            }

            return (min, max);
        }

        public float DotProduct(float[] a, float[] b)
        {
            ArrayGuard.SameLength(a, b);
            float sum = 0;
            for (int i = 0; i < a.Length; i++)
                sum += a[i] * b[i];
            return sum;
        }

        /// <summary>
        /// Wersja ze skokiem warunkowym. Dla danych losowych procesor myli się przy przewidywaniu skoku w ok. 50% przypadków
        /// (każda pomyłka to kilkanaście straconych cykli), dla posortowanych – prawie nigdy.
        /// </summary>
        public int SumGreaterThan(int[] data, int threshold)
        {
            int sum = 0;
            for (int i = 0; i < data.Length; i++)
            {
                int value = data[i];
                if (value > threshold)
                    sum += value;
            }

            return sum;
        }

        /// <summary>
        /// Ta sama suma bez skoku: maska = same jedynki (-1), gdy value &gt; threshold, w przeciwnym razie 0.
        /// Różnicę liczymy na long, żeby nie przepełniła się dla skrajnych wartości int.
        /// Czas nie zależy od danych – tak samo jak w wersjach SIMD, które też liczą maskami.
        /// </summary>
        public int SumGreaterThanBranchless(int[] data, int threshold)
        {
            int sum = 0;
            for (int i = 0; i < data.Length; i++)
            {
                int value = data[i];
                int mask = (int)(((long)threshold - value) >> 63);
                sum += value & mask;
            }

            return sum;
        }

        /// <summary>
        /// Math.Min w pętli JIT kompiluje do porównania i skoku warunkowego (nie do cmov), więc dla losowych danych
        /// ta wersja również cierpi na błędne przewidywanie skoków – widać to w AddSaturateBenchmarks.
        /// </summary>
        public void AddSaturate(byte[] source, byte value, byte[] destination)
        {
            ArrayGuard.DestinationFits(source, destination);
            for (int i = 0; i < source.Length; i++)
                destination[i] = (byte)Math.Min(source[i] + value, byte.MaxValue);
        }
    }
}
