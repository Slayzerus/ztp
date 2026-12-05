namespace ZTP_Lab1.Imaging
{
    /// <summary>Statystyki liczone bezpośrednio z histogramu (256 kubełków) – bez przechodzenia po pikselach.</summary>
    public static class HistogramMath
    {
        public static long Total(ReadOnlySpan<int> histogram)
        {
            long total = 0;
            foreach (int count in histogram)
                total += count;
            return total;
        }

        public static double Mean(ReadOnlySpan<int> histogram)
        {
            long total = 0, sum = 0;
            for (int v = 0; v < histogram.Length; v++)
            {
                total += histogram[v];
                sum += (long)v * histogram[v];
            }

            return total == 0 ? 0 : (double)sum / total;
        }

        public static double StandardDeviation(ReadOnlySpan<int> histogram, double mean)
        {
            long total = Total(histogram);
            if (total == 0)
                return 0;

            double sum = 0;
            for (int v = 0; v < histogram.Length; v++)
                sum += histogram[v] * (v - mean) * (v - mean);

            return Math.Sqrt(sum / total);
        }

        /// <summary>Wartość, która znalazłaby się pod indeksem n/2 po posortowaniu wszystkich pikseli.</summary>
        public static int Median(ReadOnlySpan<int> histogram)
        {
            long target = Total(histogram) / 2;
            long cumulative = 0;
            for (int v = 0; v < histogram.Length; v++)
            {
                cumulative += histogram[v];
                if (cumulative > target)
                    return v;
            }

            return histogram.Length - 1;
        }

        public static int Min(ReadOnlySpan<int> histogram)
        {
            for (int v = 0; v < histogram.Length; v++)
            {
                if (histogram[v] > 0)
                    return v;
            }

            return 0;
        }

        public static int Max(ReadOnlySpan<int> histogram)
        {
            for (int v = histogram.Length - 1; v >= 0; v--)
            {
                if (histogram[v] > 0)
                    return v;
            }

            return 0;
        }

        /// <summary>Entropia Shannona w bitach (0 = obraz jednolity, 8 = wszystkie poziomy równie częste).</summary>
        public static double Entropy(ReadOnlySpan<int> histogram)
        {
            long total = Total(histogram);
            double entropy = 0;
            foreach (int count in histogram)
            {
                if (count == 0)
                    continue;
                double p = count / (double)total;
                entropy -= p * Math.Log2(p);
            }

            return entropy;
        }

        /// <summary>Próg Otsu – maksymalizuje wariancję międzyklasową (tło / obiekt).</summary>
        public static int OtsuThreshold(ReadOnlySpan<int> histogram)
        {
            long total = 0, sumAll = 0;
            for (int v = 0; v < histogram.Length; v++)
            {
                total += histogram[v];
                sumAll += (long)v * histogram[v];
            }

            long wB = 0, sumB = 0;
            double best = -1;
            int threshold = 0;
            for (int t = 0; t < histogram.Length; t++)
            {
                wB += histogram[t];
                sumB += (long)t * histogram[t];
                long wF = total - wB;
                if (wB == 0 || wF == 0)
                    continue;

                double mB = (double)sumB / wB;
                double mF = (double)(sumAll - sumB) / wF;
                double between = (double)wB * wF * (mB - mF) * (mB - mF);
                if (between > best)
                {
                    best = between;
                    threshold = t;
                }
            }

            return threshold;
        }
    }
}
