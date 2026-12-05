namespace ZTP_Lab1.Imaging
{
    /// <summary>
    /// Celowo KLASA (typ referencyjny), a nie struktura: każdy piksel to osobny obiekt na stercie
    /// (nagłówek obiektu 16 B + pola, łącznie 24 B na 4 bajty danych).
    /// Obraz 1920×1080 to ~2 mln obiektów Pixel – w dotMemory od razu widać je w widoku typów.
    /// </summary>
    public sealed class Pixel
    {
        public Pixel(byte r, byte g, byte b, byte a)
        {
            R = r;
            G = g;
            B = b;
            A = a;
        }

        public byte R { get; }

        public byte G { get; }

        public byte B { get; }

        public byte A { get; }

        public int Luminance => PixelMath.Luminance(R, G, B);
    }

    /// <summary>
    /// Implementacja "naiwna": te same algorytmy i te same wyniki co <see cref="OptimizedImageProcessor"/>,
    /// ale napisane tak, jak często pisze się kod "na szybko":
    /// obiekt na każdy piksel, listy bez zadanej pojemności, LINQ w gorących pętlach,
    /// alokacje wewnątrz pętli po pikselach, sortowanie milionów elementów tylko po to, by znaleźć medianę.
    ///
    /// Czego szukać w dotMemory: miliony obiektów <see cref="Pixel"/>, List&lt;Pixel&gt;, int[,], Grouping,
    /// ogromny ruch alokacji (Allocations), dużo odśmiecań gen0/gen1 i kolejne kopie tablic na LOH,
    /// gdy listy się powiększają.
    /// </summary>
    public sealed class NaiveImageProcessor : IImageProcessor
    {
        public string Name => "naiwna";

        public PixelBuffer Grayscale(PixelBuffer source)
        {
            var pixels = ToPixels(source);
            var result = pixels
                .Select(p =>
                {
                    var l = (byte)p.Luminance;
                    return new Pixel(l, l, l, p.A);
                })
                .ToList();
            return FromPixels(result, source.Width, source.Height);
        }

        public PixelBuffer Invert(PixelBuffer source)
        {
            var pixels = ToPixels(source);
            var result = pixels
                .Select(p => new Pixel((byte)(255 - p.R), (byte)(255 - p.G), (byte)(255 - p.B), p.A))
                .ToList();
            return FromPixels(result, source.Width, source.Height);
        }

        /// <summary>Pełne jądro 2D – dla każdego piksela budujemy listę sąsiadów i sumujemy ją LINQ-iem.</summary>
        public PixelBuffer GaussianBlur(PixelBuffer source, int radius)
        {
            int w = source.Width, h = source.Height;
            var pixels = ToPixels(source);
            double[] kernel = PixelMath.GaussianKernel(radius);
            var result = new List<Pixel>();

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    var neighbourhood = new List<(Pixel Pixel, double Weight)>();
                    for (int dy = -radius; dy <= radius; dy++)
                    {
                        for (int dx = -radius; dx <= radius; dx++)
                        {
                            int sx = Math.Clamp(x + dx, 0, w - 1);
                            int sy = Math.Clamp(y + dy, 0, h - 1);
                            neighbourhood.Add((pixels[sy * w + sx], kernel[dy + radius] * kernel[dx + radius]));
                        }
                    }

                    result.Add(new Pixel(
                        PixelMath.ToByte(neighbourhood.Sum(n => n.Pixel.R * n.Weight)),
                        PixelMath.ToByte(neighbourhood.Sum(n => n.Pixel.G * n.Weight)),
                        PixelMath.ToByte(neighbourhood.Sum(n => n.Pixel.B * n.Weight)),
                        PixelMath.ToByte(neighbourhood.Sum(n => n.Pixel.A * n.Weight))));
                }
            }

            return FromPixels(result, w, h);
        }

        public PixelBuffer DetectEdges(PixelBuffer source)
        {
            int w = source.Width, h = source.Height;
            var pixels = ToPixels(source);
            int[][] lum = ToLuminanceMatrix(pixels, w, h);
            var result = new List<Pixel>();

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    var window = new int[3, 3];
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        for (int dx = -1; dx <= 1; dx++)
                            window[dy + 1, dx + 1] = lum[Math.Clamp(y + dy, 0, h - 1)][Math.Clamp(x + dx, 0, w - 1)];
                    }

                    int gx = window[0, 2] + 2 * window[1, 2] + window[2, 2] - window[0, 0] - 2 * window[1, 0] - window[2, 0];
                    int gy = window[2, 0] + 2 * window[2, 1] + window[2, 2] - window[0, 0] - 2 * window[0, 1] - window[0, 2];
                    byte magnitude = PixelMath.SobelMagnitude(gx, gy);
                    result.Add(new Pixel(magnitude, magnitude, magnitude, pixels[y * w + x].A));
                }
            }

            return FromPixels(result, w, h);
        }

        public PixelBuffer Threshold(PixelBuffer source)
        {
            var pixels = ToPixels(source);
            int threshold = OtsuThreshold(BuildHistogram(pixels.Select(p => p.Luminance)));
            var result = pixels
                .Select(p =>
                {
                    var value = p.Luminance > threshold ? (byte)255 : (byte)0;
                    return new Pixel(value, value, value, p.A);
                })
                .ToList();
            return FromPixels(result, source.Width, source.Height);
        }

        public ImageStatistics Analyze(PixelBuffer source)
        {
            var pixels = ToPixels(source);
            var luminances = pixels.Select(p => p.Luminance).ToList();
            int[] luminanceHistogram = BuildHistogram(luminances);
            long total = luminances.Count;

            double mean = luminances.Average();
            double stdDev = Math.Sqrt(luminances.Average(l => (l - mean) * (l - mean)));

            // Pełne sortowanie milionów wartości tylko po to, żeby wziąć element środkowy.
            int median = luminances.OrderBy(l => l).ToList()[luminances.Count / 2];

            double entropy = -luminanceHistogram
                .Where(count => count > 0)
                .Select(count => count / (double)total)
                .Sum(p => p * Math.Log2(p));

            return new ImageStatistics
            {
                Width = source.Width,
                Height = source.Height,
                LuminanceHistogram = luminanceHistogram,
                RedHistogram = BuildHistogram(pixels.Select(p => (int)p.R)),
                GreenHistogram = BuildHistogram(pixels.Select(p => (int)p.G)),
                BlueHistogram = BuildHistogram(pixels.Select(p => (int)p.B)),
                MeanLuminance = mean,
                StdDevLuminance = stdDev,
                MedianLuminance = median,
                MinLuminance = luminances.Min(),
                MaxLuminance = luminances.Max(),
                MeanRed = pixels.Average(p => p.R),
                MeanGreen = pixels.Average(p => p.G),
                MeanBlue = pixels.Average(p => p.B),
                Entropy = entropy,
                OtsuThreshold = OtsuThreshold(luminanceHistogram),
                Sharpness = LaplacianVariance(pixels, source.Width, source.Height),
                DominantColors = FindDominantColors(pixels),
            };
        }

        private static List<Pixel> ToPixels(PixelBuffer source)
        {
            // Bez podanej pojemności: lista wielokrotnie się powiększa i kopiuje coraz większe tablice.
            var pixels = new List<Pixel>();
            byte[] data = source.Data;
            for (int i = 0; i < data.Length; i += 4)
                pixels.Add(new Pixel(data[i], data[i + 1], data[i + 2], data[i + 3]));
            return pixels;
        }

        private static PixelBuffer FromPixels(List<Pixel> pixels, int width, int height)
        {
            // Osobna 4-elementowa tablica dla każdego piksela, potem sklejenie wszystkiego w jedną.
            byte[] data = pixels.SelectMany(p => new[] { p.R, p.G, p.B, p.A }).ToArray();
            return new PixelBuffer(width, height, data);
        }

        private static int[][] ToLuminanceMatrix(List<Pixel> pixels, int width, int height) =>
            Enumerable.Range(0, height)
                .Select(y => pixels.GetRange(y * width, width).Select(p => p.Luminance).ToArray())
                .ToArray();

        private static int[] BuildHistogram(IEnumerable<int> values)
        {
            var counts = values.GroupBy(v => v).ToDictionary(g => g.Key, g => g.Count());
            return Enumerable.Range(0, 256).Select(v => counts.TryGetValue(v, out int c) ? c : 0).ToArray();
        }

        private static int OtsuThreshold(int[] histogram)
        {
            long total = histogram.Sum(c => (long)c);
            long sumAll = histogram.Select((c, v) => (long)c * v).Sum();

            var candidates = Enumerable.Range(0, 256)
                .Select(t =>
                {
                    long wB = histogram.Take(t + 1).Sum(c => (long)c);
                    long sumB = histogram.Take(t + 1).Select((c, v) => (long)c * v).Sum();
                    long wF = total - wB;
                    if (wB == 0 || wF == 0)
                        return (Threshold: t, Variance: -1.0);

                    double mB = (double)sumB / wB;
                    double mF = (double)(sumAll - sumB) / wF;
                    return (Threshold: t, Variance: (double)wB * wF * (mB - mF) * (mB - mF));
                })
                .ToList();

            var best = candidates.OrderByDescending(c => c.Variance).First();
            return best.Variance < 0 ? 0 : best.Threshold;
        }

        private static double LaplacianVariance(List<Pixel> pixels, int width, int height)
        {
            int[][] lum = ToLuminanceMatrix(pixels, width, height);
            var values = new List<double>();
            for (int y = 1; y < height - 1; y++)
            {
                for (int x = 1; x < width - 1; x++)
                    values.Add(4 * lum[y][x] - lum[y][x - 1] - lum[y][x + 1] - lum[y - 1][x] - lum[y + 1][x]);
            }

            if (values.Count == 0)
                return 0;

            double mean = values.Average();
            return values.Average(v => (v - mean) * (v - mean));
        }

        private static IReadOnlyList<DominantColor> FindDominantColors(List<Pixel> pixels)
        {
            int step = ColorClustering.SampleStep(pixels.Count);
            var samples = pixels.Where((p, i) => i % step == 0).ToList();

            var centers = new List<(double R, double G, double B)>
            {
                (samples.Average(p => p.R), samples.Average(p => p.G), samples.Average(p => p.B)),
            };
            while (centers.Count < ColorClustering.ClusterCount)
            {
                var farthest = samples.OrderByDescending(p => centers.Min(c => Distance(p, c))).First();
                centers.Add((farthest.R, farthest.G, farthest.B));
            }

            var clusters = new List<IGrouping<int, Pixel>>();
            for (int iteration = 0; iteration < ColorClustering.Iterations; iteration++)
            {
                clusters = samples.GroupBy(p => NearestCenter(p, centers)).ToList();
                foreach (var cluster in clusters)
                    centers[cluster.Key] = (cluster.Average(p => p.R), cluster.Average(p => p.G), cluster.Average(p => p.B));
            }

            return clusters
                .OrderByDescending(c => c.Count())
                .ThenBy(c => c.Key)
                .Select(c => new DominantColor(
                    new RgbColor(PixelMath.ToByte(centers[c.Key].R), PixelMath.ToByte(centers[c.Key].G), PixelMath.ToByte(centers[c.Key].B)),
                    c.Count() / (double)samples.Count))
                .ToList();
        }

        private static int NearestCenter(Pixel p, List<(double R, double G, double B)> centers) =>
            centers
                .Select((c, index) => (Index: index, Distance: Distance(p, c)))
                .OrderBy(x => x.Distance)
                .First()
                .Index;

        private static double Distance(Pixel p, (double R, double G, double B) c) =>
            (p.R - c.R) * (p.R - c.R) + (p.G - c.G) * (p.G - c.G) + (p.B - c.B) * (p.B - c.B);
    }
}
