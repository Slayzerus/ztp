using System.Diagnostics;
using ZTP_Lab1.Imaging;

namespace ZTP_Lab1.Services
{
    public enum ImageOperation
    {
        Grayscale,
        Invert,
        GaussianBlur,
        DetectEdges,
        Threshold,
    }

    /// <summary>Czas i alokacje jednego etapu (alokacje = przyrost GC.GetTotalAllocatedBytes ze wszystkich wątków).</summary>
    public readonly record struct Measurement(TimeSpan Elapsed, long AllocatedBytes);

    public sealed record OperationReport(string Title, string Implementation, Measurement Processing, Measurement Analysis);

    /// <summary>
    /// Stan aplikacji: oryginał, bieżący obraz, jego statystyki i podgląd PNG.
    /// Zarejestrowany w DI jako singleton – żyje tak długo jak aplikacja, jak typowy serwis.
    /// </summary>
    public sealed class ImageWorkspace
    {
        public const int PreviewMaxSize = 1600;

        private static readonly ImageOperation[] PipelineOperations =
        [
            ImageOperation.Grayscale,
            ImageOperation.GaussianBlur,
            ImageOperation.DetectEdges,
            ImageOperation.Threshold,
        ];

        private readonly IImageProcessor _optimized = new OptimizedImageProcessor();
        private readonly IImageProcessor _naive = new NaiveImageProcessor();
        private readonly List<string> _steps = [];

        /// <summary>
        /// Zgłaszane po każdej zmianie bieżącego obrazu. Subskrybent, który się nie odepnie, jest trzymany
        /// przez ten singleton do końca działania aplikacji (scenariusz wycieku #2 – patrz DetailsPage).
        /// </summary>
        public event EventHandler? ImageChanged;

        public PixelBuffer? Original { get; private set; }

        public PixelBuffer? Current { get; private set; }

        public ImageStatistics? Statistics { get; private set; }

        public byte[]? PreviewPng { get; private set; }

        public string SourceName { get; private set; } = "";

        public IReadOnlyList<string> Steps => _steps;

        public bool UseNaiveImplementation { get; set; }

        /// <summary>Scenariusz wycieku #1: każdy wynik trafia do statycznej <see cref="ProcessingHistory"/>.</summary>
        public bool KeepHistory { get; set; }

        /// <summary>Scenariusz wycieku #2: DetailsPage nie odpina się od <see cref="ImageChanged"/>.</summary>
        public bool SimulateEventLeak { get; set; }

        public IImageProcessor Processor => UseNaiveImplementation ? _naive : _optimized;

        public int ImageChangedSubscriberCount => ImageChanged?.GetInvocationList().Length ?? 0;

        public async Task<OperationReport> LoadAsync(Stream stream, string name)
        {
            var (image, decoding) = await Task.Run(() => Measure(() => ImageCodec.Decode(stream)));
            return await SetOriginalAsync(image, name, "Wczytanie pliku", decoding);
        }

        public async Task<OperationReport> GenerateTestImageAsync(int width, int height)
        {
            var (image, generation) = await Task.Run(() => Measure(() => TestImageGenerator.CreateMandelbrot(width, height)));
            return await SetOriginalAsync(image, "Fraktal Mandelbrota (obraz testowy)", "Generowanie obrazu", generation);
        }

        public async Task<OperationReport> ApplyAsync(ImageOperation operation, int blurRadius)
        {
            var source = RequireCurrent();
            var processor = Processor;
            string title = Describe(operation, blurRadius);
            var (image, processing) = await Task.Run(() => Measure(() => Execute(processor, source, operation, blurRadius)));
            _steps.Add(title);
            return await CommitAsync(image, title, processing, processor);
        }

        /// <summary>
        /// Szarość → rozmycie → krawędzie → Otsu, powtórzone <paramref name="iterations"/> razy na bieżącym obrazie.
        /// Bez historii obrazy pośrednie od razu stają się śmieciami (na osi czasu dotMemory widać "piłę").
        /// </summary>
        public async Task<OperationReport> RunPipelineAsync(int blurRadius, int iterations = 1)
        {
            var source = RequireCurrent();
            var processor = Processor;
            bool keepHistory = KeepHistory;
            var (result, processing) = await Task.Run(() => Measure(() =>
            {
                var intermediates = new List<(string Title, PixelBuffer Image)>();
                var image = source;
                for (int i = 0; i < iterations; i++)
                {
                    image = source;
                    foreach (var operation in PipelineOperations)
                    {
                        image = Execute(processor, image, operation, blurRadius);
                        if (keepHistory)
                            intermediates.Add(($"{Describe(operation, blurRadius)} (pipeline {i + 1}/{iterations})", image));
                    }
                }

                return (Final: image, Intermediates: intermediates);
            }));

            // Ostatni obraz trafi do historii w CommitAsync, tu dokładamy tylko pośrednie.
            foreach (var (stepTitle, image) in result.Intermediates.SkipLast(1))
                ProcessingHistory.Add(new HistoryEntry(DateTime.Now, stepTitle, processor.Name, image, null));

            string title;
            if (iterations == 1)
            {
                title = "Pełny pipeline";
                _steps.AddRange(PipelineOperations.Select(op => Describe(op, blurRadius)));
            }
            else
            {
                title = $"Test obciążeniowy: pipeline ×{iterations}";
                _steps.Add($"pipeline ×{iterations}");
            }

            return await CommitAsync(result.Final, title, processing, processor);
        }

        public Task<OperationReport> ResetAsync()
        {
            var original = Original ?? throw new InvalidOperationException("Najpierw wczytaj zdjęcie lub wygeneruj obraz testowy.");
            _steps.Clear();
            return CommitAsync(original, "Przywrócenie oryginału", default, Processor);
        }

        public static string Describe(ImageOperation operation, int blurRadius) => operation switch
        {
            ImageOperation.Grayscale => "Skala szarości",
            ImageOperation.Invert => "Negatyw",
            ImageOperation.GaussianBlur => $"Rozmycie Gaussa (r={blurRadius})",
            ImageOperation.DetectEdges => "Krawędzie (Sobel)",
            ImageOperation.Threshold => "Binaryzacja (Otsu)",
            _ => throw new ArgumentOutOfRangeException(nameof(operation)),
        };

        private static PixelBuffer Execute(IImageProcessor processor, PixelBuffer source, ImageOperation operation, int blurRadius) => operation switch
        {
            ImageOperation.Grayscale => processor.Grayscale(source),
            ImageOperation.Invert => processor.Invert(source),
            ImageOperation.GaussianBlur => processor.GaussianBlur(source, blurRadius),
            ImageOperation.DetectEdges => processor.DetectEdges(source),
            ImageOperation.Threshold => processor.Threshold(source),
            _ => throw new ArgumentOutOfRangeException(nameof(operation)),
        };

        private static (T Result, Measurement Measurement) Measure<T>(Func<T> action)
        {
            long allocatedBefore = GC.GetTotalAllocatedBytes(precise: true);
            var stopwatch = Stopwatch.StartNew();
            T result = action();
            stopwatch.Stop();
            return (result, new Measurement(stopwatch.Elapsed, GC.GetTotalAllocatedBytes(precise: true) - allocatedBefore));
        }

        private PixelBuffer RequireCurrent() =>
            Current ?? throw new InvalidOperationException("Najpierw wczytaj zdjęcie lub wygeneruj obraz testowy.");

        private Task<OperationReport> SetOriginalAsync(PixelBuffer image, string sourceName, string title, Measurement measurement)
        {
            Original = image;
            SourceName = sourceName;
            _steps.Clear();
            return CommitAsync(image, title, measurement, Processor);
        }

        private async Task<OperationReport> CommitAsync(PixelBuffer image, string title, Measurement processing, IImageProcessor processor)
        {
            var (statistics, analysis) = await Task.Run(() => Measure(() => processor.Analyze(image)));
            byte[] preview = await Task.Run(() => ImageCodec.EncodePng(ImageTransforms.Downscale(image, PreviewMaxSize)));

            Current = image;
            Statistics = statistics;
            PreviewPng = preview;
            if (KeepHistory)
                ProcessingHistory.Add(new HistoryEntry(DateTime.Now, title, processor.Name, image, statistics));

            ImageChanged?.Invoke(this, EventArgs.Empty);
            return new OperationReport(title, processor.Name, processing, analysis);
        }
    }
}
