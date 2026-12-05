using System.Buffers;

namespace ZTP_Lab1.Imaging
{
    /// <summary>
    /// Implementacja "zoptymalizowana": pracuje bezpośrednio na tablicy bajtów, bufory pomocnicze wypożycza
    /// z <see cref="ArrayPool{T}"/>, a ciężkie filtry liczy równolegle. Jedyna duża alokacja na operację
    /// to tablica wynikowa (nowy obraz).
    ///
    /// Czego szukać w dotMemory: kilka dużych byte[] na LOH, praktycznie brak drobnych obiektów.
    /// Wypożyczony z puli bufor żyje dalej w ArrayPool (TlsOverPerCoreLockedStacksArrayPool) – to zamierzone,
    /// nie wyciek: przy kolejnej operacji zostanie użyty ponownie.
    /// </summary>
    public sealed class OptimizedImageProcessor : IImageProcessor
    {
        public string Name => "zoptymalizowana";

        public PixelBuffer Grayscale(PixelBuffer source)
        {
            var result = new PixelBuffer(source.Width, source.Height);
            ReadOnlySpan<byte> src = source.Data;
            Span<byte> dst = result.Data;
            for (int i = 0; i < src.Length; i += 4)
            {
                byte l = (byte)PixelMath.Luminance(src[i], src[i + 1], src[i + 2]);
                dst[i] = l;
                dst[i + 1] = l;
                dst[i + 2] = l;
                dst[i + 3] = src[i + 3];
            }

            return result;
        }

        public PixelBuffer Invert(PixelBuffer source)
        {
            var result = new PixelBuffer(source.Width, source.Height);
            ReadOnlySpan<byte> src = source.Data;
            Span<byte> dst = result.Data;
            for (int i = 0; i < src.Length; i += 4)
            {
                dst[i] = (byte)(255 - src[i]);
                dst[i + 1] = (byte)(255 - src[i + 1]);
                dst[i + 2] = (byte)(255 - src[i + 2]);
                dst[i + 3] = src[i + 3];
            }

            return result;
        }

        /// <summary>
        /// Rozmycie separowalne: najpierw poziomo do bufora pośredniego, potem pionowo do wyniku.
        /// Koszt O(r) na piksel zamiast O(r²).
        /// </summary>
        public PixelBuffer GaussianBlur(PixelBuffer source, int radius)
        {
            int w = source.Width, h = source.Height, stride = source.Stride;
            float[] kernel = Array.ConvertAll(PixelMath.GaussianKernel(radius), v => (float)v);
            byte[] src = source.Data;
            var result = new PixelBuffer(w, h);
            byte[] dst = result.Data;

            // Bufor pośredni z puli: kolejne wywołania dostają tę samą tablicę zamiast alokować nową na LOH.
            byte[] temp = ArrayPool<byte>.Shared.Rent(src.Length);
            try
            {
                Parallel.For(0, h, y =>
                {
                    int row = y * stride;
                    for (int x = 0; x < w; x++)
                    {
                        float r = 0, g = 0, b = 0, a = 0;
                        for (int k = -radius; k <= radius; k++)
                        {
                            int i = row + Math.Clamp(x + k, 0, w - 1) * 4;
                            float weight = kernel[k + radius];
                            r += src[i] * weight;
                            g += src[i + 1] * weight;
                            b += src[i + 2] * weight;
                            a += src[i + 3] * weight;
                        }

                        int o = row + x * 4;
                        temp[o] = PixelMath.ToByte(r);
                        temp[o + 1] = PixelMath.ToByte(g);
                        temp[o + 2] = PixelMath.ToByte(b);
                        temp[o + 3] = PixelMath.ToByte(a);
                    }
                });

                Parallel.For(0, h, y =>
                {
                    for (int x = 0; x < w; x++)
                    {
                        float r = 0, g = 0, b = 0, a = 0;
                        for (int k = -radius; k <= radius; k++)
                        {
                            int i = Math.Clamp(y + k, 0, h - 1) * stride + x * 4;
                            float weight = kernel[k + radius];
                            r += temp[i] * weight;
                            g += temp[i + 1] * weight;
                            b += temp[i + 2] * weight;
                            a += temp[i + 3] * weight;
                        }

                        int o = y * stride + x * 4;
                        dst[o] = PixelMath.ToByte(r);
                        dst[o + 1] = PixelMath.ToByte(g);
                        dst[o + 2] = PixelMath.ToByte(b);
                        dst[o + 3] = PixelMath.ToByte(a);
                    }
                });
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(temp);
            }

            return result;
        }

        public PixelBuffer DetectEdges(PixelBuffer source)
        {
            int w = source.Width, h = source.Height;
            byte[] src = source.Data;
            var result = new PixelBuffer(w, h);
            byte[] dst = result.Data;

            byte[] lum = ArrayPool<byte>.Shared.Rent(source.PixelCount);
            try
            {
                FillLuminance(src, lum);
                Parallel.For(0, h, y =>
                {
                    int up = Math.Max(y - 1, 0) * w, mid = y * w, down = Math.Min(y + 1, h - 1) * w;
                    for (int x = 0; x < w; x++)
                    {
                        int l = Math.Max(x - 1, 0), r = Math.Min(x + 1, w - 1);
                        int gx = lum[up + r] + 2 * lum[mid + r] + lum[down + r] - lum[up + l] - 2 * lum[mid + l] - lum[down + l];
                        int gy = lum[down + l] + 2 * lum[down + x] + lum[down + r] - lum[up + l] - 2 * lum[up + x] - lum[up + r];
                        byte magnitude = PixelMath.SobelMagnitude(gx, gy);

                        int o = (mid + x) * 4;
                        dst[o] = magnitude;
                        dst[o + 1] = magnitude;
                        dst[o + 2] = magnitude;
                        dst[o + 3] = src[o + 3];
                    }
                });
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(lum);
            }

            return result;
        }

        public PixelBuffer Threshold(PixelBuffer source)
        {
            Span<int> histogram = stackalloc int[256];
            ReadOnlySpan<byte> src = source.Data;
            for (int i = 0; i < src.Length; i += 4)
                histogram[PixelMath.Luminance(src[i], src[i + 1], src[i + 2])]++;

            int threshold = HistogramMath.OtsuThreshold(histogram);

            var result = new PixelBuffer(source.Width, source.Height);
            Span<byte> dst = result.Data;
            for (int i = 0; i < src.Length; i += 4)
            {
                byte value = PixelMath.Luminance(src[i], src[i + 1], src[i + 2]) > threshold ? (byte)255 : (byte)0;
                dst[i] = value;
                dst[i + 1] = value;
                dst[i + 2] = value;
                dst[i + 3] = src[i + 3];
            }

            return result;
        }

        public ImageStatistics Analyze(PixelBuffer source)
        {
            var luminanceHistogram = new int[256];
            var redHistogram = new int[256];
            var greenHistogram = new int[256];
            var blueHistogram = new int[256];
            double sharpness;

            byte[] lum = ArrayPool<byte>.Shared.Rent(source.PixelCount);
            try
            {
                ReadOnlySpan<byte> src = source.Data;
                for (int i = 0, p = 0; i < src.Length; i += 4, p++)
                {
                    byte r = src[i], g = src[i + 1], b = src[i + 2];
                    int l = PixelMath.Luminance(r, g, b);
                    lum[p] = (byte)l;
                    luminanceHistogram[l]++;
                    redHistogram[r]++;
                    greenHistogram[g]++;
                    blueHistogram[b]++;
                }

                sharpness = LaplacianVariance(lum, source.Width, source.Height);
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(lum);
            }

            double mean = HistogramMath.Mean(luminanceHistogram);
            return new ImageStatistics
            {
                Width = source.Width,
                Height = source.Height,
                LuminanceHistogram = luminanceHistogram,
                RedHistogram = redHistogram,
                GreenHistogram = greenHistogram,
                BlueHistogram = blueHistogram,
                MeanLuminance = mean,
                StdDevLuminance = HistogramMath.StandardDeviation(luminanceHistogram, mean),
                MedianLuminance = HistogramMath.Median(luminanceHistogram),
                MinLuminance = HistogramMath.Min(luminanceHistogram),
                MaxLuminance = HistogramMath.Max(luminanceHistogram),
                MeanRed = HistogramMath.Mean(redHistogram),
                MeanGreen = HistogramMath.Mean(greenHistogram),
                MeanBlue = HistogramMath.Mean(blueHistogram),
                Entropy = HistogramMath.Entropy(luminanceHistogram),
                OtsuThreshold = HistogramMath.OtsuThreshold(luminanceHistogram),
                Sharpness = sharpness,
                DominantColors = FindDominantColors(source),
            };
        }

        private static void FillLuminance(ReadOnlySpan<byte> rgba, Span<byte> luminance)
        {
            for (int i = 0, p = 0; i < rgba.Length; i += 4, p++)
                luminance[p] = (byte)PixelMath.Luminance(rgba[i], rgba[i + 1], rgba[i + 2]);
        }

        private static double LaplacianVariance(byte[] lum, int w, int h)
        {
            if (w < 3 || h < 3)
                return 0;

            long sum = 0, sumOfSquares = 0;
            for (int y = 1; y < h - 1; y++)
            {
                for (int x = 1, i = y * w + 1; x < w - 1; x++, i++)
                {
                    int v = 4 * lum[i] - lum[i - 1] - lum[i + 1] - lum[i - w] - lum[i + w];
                    sum += v;
                    sumOfSquares += (long)v * v;
                }
            }

            long n = (long)(w - 2) * (h - 2);
            double mean = (double)sum / n;
            return (double)sumOfSquares / n - mean * mean;
        }

        /// <summary>k-means na próbce pikseli; inicjalizacja deterministyczna (średnia + najdalsze punkty).</summary>
        private static IReadOnlyList<DominantColor> FindDominantColors(PixelBuffer source)
        {
            const int k = ColorClustering.ClusterCount;
            int step = ColorClustering.SampleStep(source.PixelCount);
            int n = (source.PixelCount + step - 1) / step;

            var samples = new int[n * 3];
            ReadOnlySpan<byte> src = source.Data;
            for (int s = 0; s < n; s++)
            {
                int i = s * step * 4;
                samples[s * 3] = src[i];
                samples[s * 3 + 1] = src[i + 1];
                samples[s * 3 + 2] = src[i + 2];
            }

            var centers = new double[k * 3];
            long sumR = 0, sumG = 0, sumB = 0;
            for (int s = 0; s < n; s++)
            {
                sumR += samples[s * 3];
                sumG += samples[s * 3 + 1];
                sumB += samples[s * 3 + 2];
            }

            centers[0] = (double)sumR / n;
            centers[1] = (double)sumG / n;
            centers[2] = (double)sumB / n;

            for (int c = 1; c < k; c++)
            {
                double best = -1;
                int bestSample = 0;
                for (int s = 0; s < n; s++)
                {
                    double nearest = double.MaxValue;
                    for (int j = 0; j < c; j++)
                        nearest = Math.Min(nearest, Distance(samples, s, centers, j));

                    if (nearest > best)
                    {
                        best = nearest;
                        bestSample = s;
                    }
                }

                centers[c * 3] = samples[bestSample * 3];
                centers[c * 3 + 1] = samples[bestSample * 3 + 1];
                centers[c * 3 + 2] = samples[bestSample * 3 + 2];
            }

            var counts = new int[k];
            var sums = new long[k * 3];
            for (int iteration = 0; iteration < ColorClustering.Iterations; iteration++)
            {
                Array.Clear(counts);
                Array.Clear(sums);
                for (int s = 0; s < n; s++)
                {
                    int nearest = 0;
                    double nearestDistance = Distance(samples, s, centers, 0);
                    for (int j = 1; j < k; j++)
                    {
                        double d = Distance(samples, s, centers, j);
                        if (d < nearestDistance)
                        {
                            nearestDistance = d;
                            nearest = j;
                        }
                    }

                    counts[nearest]++;
                    sums[nearest * 3] += samples[s * 3];
                    sums[nearest * 3 + 1] += samples[s * 3 + 1];
                    sums[nearest * 3 + 2] += samples[s * 3 + 2];
                }

                for (int j = 0; j < k; j++)
                {
                    if (counts[j] == 0)
                        continue;
                    centers[j * 3] = (double)sums[j * 3] / counts[j];
                    centers[j * 3 + 1] = (double)sums[j * 3 + 1] / counts[j];
                    centers[j * 3 + 2] = (double)sums[j * 3 + 2] / counts[j];
                }
            }

            return Enumerable.Range(0, k)
                .Where(j => counts[j] > 0)
                .OrderByDescending(j => counts[j])
                .Select(j => new DominantColor(
                    new RgbColor(PixelMath.ToByte(centers[j * 3]), PixelMath.ToByte(centers[j * 3 + 1]), PixelMath.ToByte(centers[j * 3 + 2])),
                    counts[j] / (double)n))
                .ToList();
        }

        private static double Distance(int[] samples, int s, double[] centers, int c)
        {
            double dr = samples[s * 3] - centers[c * 3];
            double dg = samples[s * 3 + 1] - centers[c * 3 + 1];
            double db = samples[s * 3 + 2] - centers[c * 3 + 2];
            return dr * dr + dg * dg + db * db;
        }
    }
}
