using System.Diagnostics;
using ZTP_Lab1.Imaging;

namespace ZTP_Lab1.Pomiary
{
    /// <summary>Pojedynczy pomiar: czas, bajty zaalokowane przez wszystkie wątki i liczba odśmiecań w każdej generacji.</summary>
    public readonly record struct Sample(double ElapsedMs, long AllocatedBytes, int Gen0, int Gen1, int Gen2);

    public static class Measure
    {
        /// <summary>Ten sam sposób pomiaru co ImageWorkspace.Measure w aplikacji Lab1 (+ liczniki GC).</summary>
        public static (T Result, Sample Sample) Run<T>(Func<T> action)
        {
            int gen0 = GC.CollectionCount(0), gen1 = GC.CollectionCount(1), gen2 = GC.CollectionCount(2);
            long allocatedBefore = GC.GetTotalAllocatedBytes(precise: true);
            var stopwatch = Stopwatch.StartNew();
            T result = action();
            stopwatch.Stop();
            long allocated = GC.GetTotalAllocatedBytes(precise: true) - allocatedBefore;
            return (result, new Sample(
                stopwatch.Elapsed.TotalMilliseconds,
                allocated,
                GC.CollectionCount(0) - gen0,
                GC.CollectionCount(1) - gen1,
                GC.CollectionCount(2) - gen2));
        }

        public static double ToMb(long bytes) => bytes / (1024.0 * 1024.0);

        public static double Median(IEnumerable<double> values)
        {
            var sorted = values.Order().ToArray();
            int middle = sorted.Length / 2;
            return sorted.Length % 2 == 1 ? sorted[middle] : (sorted[middle - 1] + sorted[middle]) / 2;
        }
    }

    /// <summary>Operacje z aplikacji Lab1 – w tej samej kolejności i z tym samym pipeline'em co ImageWorkspace.</summary>
    public static class Operations
    {
        public const int BlurRadius = 2;

        public static readonly string[] Names = ["Grayscale", "Invert", "GaussianBlur", "DetectEdges", "Threshold", "Analyze", "Pipeline"];

        public static object Execute(IImageProcessor processor, PixelBuffer source, string operation) => operation switch
        {
            "Grayscale" => processor.Grayscale(source),
            "Invert" => processor.Invert(source),
            "GaussianBlur" => processor.GaussianBlur(source, BlurRadius),
            "DetectEdges" => processor.DetectEdges(source),
            "Threshold" => processor.Threshold(source),
            "Analyze" => processor.Analyze(source),
            "Pipeline" => Pipeline(processor, source, keep: null),
            _ => throw new ArgumentOutOfRangeException(nameof(operation)),
        };

        /// <summary>Skala szarości → rozmycie Gaussa → krawędzie (Sobel) → binaryzacja Otsu (jak „Pełny pipeline” w aplikacji).</summary>
        public static PixelBuffer Pipeline(IImageProcessor processor, PixelBuffer source, Action<string, PixelBuffer>? keep)
        {
            var image = processor.Grayscale(source);
            keep?.Invoke("Skala szarości", image);
            image = processor.GaussianBlur(image, BlurRadius);
            keep?.Invoke($"Rozmycie Gaussa (r={BlurRadius})", image);
            image = processor.DetectEdges(image);
            keep?.Invoke("Krawędzie (Sobel)", image);
            image = processor.Threshold(image);
            keep?.Invoke("Binaryzacja (Otsu)", image);
            return image;
        }
    }
}
