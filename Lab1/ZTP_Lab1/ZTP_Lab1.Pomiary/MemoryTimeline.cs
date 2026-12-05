using System.Diagnostics;
using ZTP_Lab1.Diagnostics;
using ZTP_Lab1.Imaging;

namespace ZTP_Lab1.Pomiary
{
    /// <summary>
    /// Oś czasu pamięci: osobny wątek co kilka milisekund odczytuje rozmiar sterty zarządzanej (GC.GetTotalMemory bez wymuszania GC),
    /// a w tym czasie wątek główny wykonuje test obciążeniowy – pipeline powtórzony N razy, jak przycisk „Test obciążeniowy” w aplikacji.
    /// Widać „piłę”: pamięć rośnie z każdym nowym obrazem i spada po odśmiecaniu.
    /// </summary>
    public static class MemoryTimeline
    {
        private const int IntervalMs = 5;

        public static List<TimelineSeries> Run()
        {
            return
            [
                Record(new OptimizedImageProcessor(), 1920, 1080, iterations: 10),
                Record(new NaiveImageProcessor(), 1280, 720, iterations: 2),
            ];
        }

        private static TimelineSeries Record(IImageProcessor processor, int width, int height, int iterations)
        {
            var source = TestImageGenerator.CreateMandelbrot(width, height);
            Operations.Pipeline(processor, TestImageGenerator.CreateMandelbrot(320, 180), keep: null);
            MemoryStats.ForceFullCollection();

            var times = new List<double>();
            var managed = new List<double>();
            var stopwatch = Stopwatch.StartNew();
            using var cancellation = new CancellationTokenSource();
            var sampler = new Thread(() =>
            {
                while (!cancellation.IsCancellationRequested)
                {
                    times.Add(stopwatch.Elapsed.TotalMilliseconds);
                    managed.Add(Measure.ToMb(GC.GetTotalMemory(forceFullCollection: false)));
                    Thread.Sleep(IntervalMs);
                }
            })
            { IsBackground = true, Priority = ThreadPriority.AboveNormal };

            sampler.Start();
            Thread.Sleep(50);
            var (_, sample) = Measure.Run(() =>
            {
                PixelBuffer result = source;
                for (int i = 0; i < iterations; i++)
                    result = Operations.Pipeline(processor, source, keep: null);
                return result;
            });
            Thread.Sleep(50);
            cancellation.Cancel();
            sampler.Join();

            string description = $"pipeline ×{iterations}, {width}×{height}";
            Console.WriteLine($"  {processor.Name,-16} {description,-28} {sample.ElapsedMs,10:0} ms  {times.Count} próbek  " +
                              $"alokacje {Measure.ToMb(sample.AllocatedBytes):0} MB  GC {sample.Gen0}/{sample.Gen1}/{sample.Gen2}");
            return new TimelineSeries(processor.Name, description, sample.ElapsedMs, sample.AllocatedBytes,
                sample.Gen0, sample.Gen1, sample.Gen2, [.. times], [.. managed]);
        }
    }
}
