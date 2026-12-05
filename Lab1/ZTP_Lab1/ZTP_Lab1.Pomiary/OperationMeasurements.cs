using System.Diagnostics;
using System.Runtime;
using ZTP_Lab1.Diagnostics;
using ZTP_Lab1.Imaging;

namespace ZTP_Lab1.Pomiary
{
    /// <summary>
    /// Każda operacja w obu implementacjach na dwóch rozmiarach obrazu. Przed każdym powtórzeniem pełne GC,
    /// żeby liczniki odśmiecań dotyczyły tylko mierzonej operacji. Wcześniej rozgrzewka: na małym obrazie (kompilacja JIT)
    /// i na docelowym rozmiarze (JIT warstwowy – patrz komentarz w Run).
    /// </summary>
    public static class OperationMeasurements
    {
        private static readonly (int Width, int Height)[] Sizes = [(1280, 720), (1920, 1080)];

        /// <summary>Czeka, aż licznik skompilowanych metod przestanie rosnąć przez 0,5 s (JIT skończył kompilację w tle).</summary>
        private static void WaitForBackgroundJit()
        {
            long last = JitInfo.GetCompiledMethodCount();
            var stopwatch = Stopwatch.StartNew();
            int stableChecks = 0;
            while (stableChecks < 5 && stopwatch.ElapsedMilliseconds < 15_000)
            {
                Thread.Sleep(100);
                long now = JitInfo.GetCompiledMethodCount();
                stableChecks = now == last ? stableChecks + 1 : 0;
                last = now;
            }
        }

        public static List<OperationResult> Run()
        {
            IImageProcessor[] processors = [new OptimizedImageProcessor(), new NaiveImageProcessor()];
            var warmupImage = TestImageGenerator.CreateMandelbrot(320, 180);
            foreach (var processor in processors)
            {
                foreach (string operation in Operations.Names)
                    Operations.Execute(processor, warmupImage, operation);
            }

            var results = new List<OperationResult>();
            foreach (var (width, height) in Sizes)
            {
                var image = TestImageGenerator.CreateMandelbrot(width, height);
                foreach (var processor in processors)
                {
                    int repetitions = processor is NaiveImageProcessor ? 3 : 10;

                    // Rozgrzewka na docelowym rozmiarze. JIT warstwowy (tiered compilation) najpierw wykonuje kod
                    // nieoptymalizowany (tier 0), a wersję zoptymalizowaną (tier 1) kompiluje w tle, w kolejce – po rozgrzewce
                    // implementacji naiwnej czekają w niej setki metod LINQ. Bez czekania na koniec tej kompilacji pierwsze
                    // mierzone operacje równoległe (lambdy Parallel.For) wykonywały się kodem tier 0, ok. 10× wolniej
                    // (rozmycie 1280×720: 29 ms zamiast 3 ms; sprawdzone z DOTNET_TieredCompilation=0).
                    // Druga runda uruchamia promocję metod, które w pierwszej nie zdążyły zebrać licznika wywołań.
                    int warmupRuns = processor is NaiveImageProcessor ? 1 : 5;
                    for (int round = 0; round < 2; round++)
                    {
                        foreach (string operation in Operations.Names)
                        {
                            for (int i = 0; i < warmupRuns; i++)
                                Operations.Execute(processor, image, operation);
                        }

                        WaitForBackgroundJit();
                    }

                    foreach (string operation in Operations.Names)
                    {
                        var samples = new List<Sample>();
                        for (int i = 0; i < repetitions; i++)
                        {
                            MemoryStats.ForceFullCollection();
                            samples.Add(Measure.Run(() => Operations.Execute(processor, image, operation)).Sample);
                        }

                        var result = new OperationResult(
                            processor.Name,
                            operation,
                            width,
                            height,
                            repetitions,
                            Measure.Median(samples.Select(s => s.ElapsedMs)),
                            samples.Min(s => s.ElapsedMs),
                            (long)Measure.Median(samples.Select(s => (double)s.AllocatedBytes)),
                            samples.Average(s => s.Gen0),
                            samples.Average(s => s.Gen1),
                            samples.Average(s => s.Gen2));
                        results.Add(result);
                        Console.WriteLine($"  {width}×{height}  {processor.Name,-16} {operation,-13} {result.MedianMs,10:0.0} ms  " +
                                          $"{Measure.ToMb(result.AllocatedBytes),10:0.0} MB  GC {result.Gen0PerRun:0.#}/{result.Gen1PerRun:0.#}/{result.Gen2PerRun:0.#}");
                    }
                }
            }

            return results;
        }
    }
}
