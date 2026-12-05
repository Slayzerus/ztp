using System.Runtime.CompilerServices;
using ZTP_Lab1.Diagnostics;
using ZTP_Lab1.Imaging;
using ZTP_Lab1.Services;

namespace ZTP_Lab1.Pomiary
{
    /// <summary>Oba scenariusze wycieków z aplikacji Lab1, mierzone pamięcią po pełnym GC (to, co przeżyło, jest naprawdę osiągalne).</summary>
    public static class LeakScenarios
    {
        private const int HistoryIterations = 8;
        private const int PageOpenings = 5;

        /// <summary>
        /// Wyciek #1: ta sama logika co ImageWorkspace.RunPipelineAsync z włączonym „Wyciekiem #1” – każdy obraz pośredni
        /// i wynik trafia do statycznej ProcessingHistory. Bez historii obrazy stają się śmieciami zaraz po użyciu.
        /// </summary>
        public static List<LeakSeries> RunHistoryLeak()
        {
            var processor = new OptimizedImageProcessor();
            var source = TestImageGenerator.CreateMandelbrot(1920, 1080);
            var results = new List<LeakSeries>();
            foreach (bool keepHistory in new[] { false, true })
            {
                ProcessingHistory.Clear();
                MemoryStats.ForceFullCollection();
                double baseline = Measure.ToMb(GC.GetTotalMemory(forceFullCollection: true));
                var memory = new double[HistoryIterations];
                var entries = new int[HistoryIterations];
                for (int i = 0; i < HistoryIterations; i++)
                {
                    Action<string, PixelBuffer>? keep = keepHistory
                        ? (title, image) => ProcessingHistory.Add(new HistoryEntry(DateTime.Now, title, processor.Name, image, null))
                        : null;
                    Operations.Pipeline(processor, source, keep);
                    MemoryStats.ForceFullCollection();
                    memory[i] = Measure.ToMb(GC.GetTotalMemory(forceFullCollection: true));
                    entries[i] = ProcessingHistory.Count;
                }

                ProcessingHistory.Clear();
                MemoryStats.ForceFullCollection();
                double afterClear = Measure.ToMb(GC.GetTotalMemory(forceFullCollection: true));
                string name = keepHistory ? "Historia włączona (wyciek #1)" : "Historia wyłączona";
                Console.WriteLine($"  {name,-32} start {baseline,7:0.0} MB → po {HistoryIterations} iteracjach {memory[^1],7:0.0} MB " +
                                  $"({entries[^1]} wpisów) → po wyczyszczeniu {afterClear,7:0.0} MB");
                results.Add(new LeakSeries(name, keepHistory, baseline, memory, entries, afterClear));
            }

            return results;
        }

        /// <summary>
        /// Wyciek #2 – model bez UI: <see cref="WorkspaceModel"/> gra rolę singletonu ImageWorkspace ze zdarzeniem ImageChanged,
        /// <see cref="DetailsPageModel"/> – rolę DetailsPage (subskrybuje zdarzenie i trzyma własne bufory: miniaturę i 3 kanały).
        /// Bez odpięcia przy zamknięciu delegat zdarzenia trzyma „stronę” przy życiu razem z buforami.
        /// </summary>
        public static List<EventLeakSeries> RunEventLeak()
        {
            var results = new List<EventLeakSeries>();
            foreach (bool leak in new[] { false, true })
            {
                DetailsPageModel.ResetCounters();
                var workspace = new WorkspaceModel();
                MemoryStats.ForceFullCollection();
                double baseline = Measure.ToMb(GC.GetTotalMemory(forceFullCollection: true));
                var alive = new int[PageOpenings];
                var subscribers = new int[PageOpenings];
                var memory = new double[PageOpenings];
                for (int i = 0; i < PageOpenings; i++)
                {
                    OpenAndCloseDetails(workspace, leak);
                    MemoryStats.ForceFullCollection();
                    alive[i] = DetailsPageModel.AliveInstanceCount;
                    subscribers[i] = workspace.SubscriberCount;
                    memory[i] = Measure.ToMb(GC.GetTotalMemory(forceFullCollection: true));
                }

                // Zmiana obrazu po zamknięciu wszystkich stron: wyciekłe strony nadal reagują i przeliczają bufory, choć nikt ich nie widzi.
                int refreshesBefore = DetailsPageModel.RefreshCount;
                workspace.RaiseImageChanged();
                int refreshes = DetailsPageModel.RefreshCount - refreshesBefore;

                string name = leak ? "Bez odpinania (wyciek #2)" : "Z odpinaniem w OnDisappearing";
                Console.WriteLine($"  {name,-32} żywe strony: {string.Join(", ", alive)}; subskrybenci: {subscribers[^1]}; " +
                                  $"pamięć {baseline:0.0} → {memory[^1]:0.0} MB (strona trzyma {Measure.ToMb(DetailsPageModel.HeldBytesPerPage):0.0} MB); " +
                                  $"odświeżeń po zmianie obrazu: {refreshes}");
                results.Add(new EventLeakSeries(name, leak, baseline, alive, subscribers, memory, refreshes));
                GC.KeepAlive(workspace);
            }

            return results;
        }

        /// <summary>Osobna metoda bez inliningu – zmienna lokalna ze stroną na pewno nie przedłuża jej życia.</summary>
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void OpenAndCloseDetails(WorkspaceModel workspace, bool leak)
        {
            var page = new DetailsPageModel(workspace, leak);
            page.Appear();
            page.Disappear();
        }

        private sealed class WorkspaceModel
        {
            public event EventHandler? ImageChanged;

            public int SubscriberCount => ImageChanged?.GetInvocationList().Length ?? 0;

            public void RaiseImageChanged() => ImageChanged?.Invoke(this, EventArgs.Empty);
        }

        private sealed class DetailsPageModel
        {
            // Jak w DetailsPage: miniatura do 1024 px i trzy obrazy kanałów RGB (4 bajty na piksel).
            private const int ThumbnailWidth = 1024;
            private const int ThumbnailHeight = 576;
            private const int BufferCount = 4;

            private static readonly List<WeakReference<DetailsPageModel>> s_instances = [];

            private readonly WorkspaceModel _workspace;
            private readonly bool _simulateLeak;
            private byte[][] _buffers = [];
            private bool _subscribed;

            public DetailsPageModel(WorkspaceModel workspace, bool simulateLeak)
            {
                _workspace = workspace;
                _simulateLeak = simulateLeak;
                s_instances.Add(new WeakReference<DetailsPageModel>(this));
            }

            public static int RefreshCount { get; private set; }

            /// <summary>Ile bajtów buforów trzyma jedna strona (≈ 9 MB) – tyle wycieka z każdą niezwolnioną instancją.</summary>
            public static long HeldBytesPerPage { get; private set; }

            public static int AliveInstanceCount
            {
                get
                {
                    s_instances.RemoveAll(reference => !reference.TryGetTarget(out _));
                    return s_instances.Count;
                }
            }

            public static void ResetCounters()
            {
                s_instances.Clear();
                RefreshCount = 0;
            }

            public void Appear()
            {
                if (!_subscribed)
                {
                    _workspace.ImageChanged += OnImageChanged;
                    _subscribed = true;
                }

                Refresh();
            }

            /// <summary>Poprawnie: odpięcie od wydawcy, który żyje dłużej. Przy symulacji wycieku ten krok jest pomijany.</summary>
            public void Disappear()
            {
                if (_subscribed && !_simulateLeak)
                {
                    _workspace.ImageChanged -= OnImageChanged;
                    _subscribed = false;
                }
            }

            private void OnImageChanged(object? sender, EventArgs e) => Refresh();

            private void Refresh()
            {
                var buffers = new byte[BufferCount][];
                for (int i = 0; i < BufferCount; i++)
                {
                    buffers[i] = new byte[ThumbnailWidth * ThumbnailHeight * PixelBuffer.BytesPerPixel];
                    Array.Fill(buffers[i], (byte)i);
                }

                _buffers = buffers;
                HeldBytesPerPage = _buffers.Sum(b => (long)b.Length);
                RefreshCount++;
            }
        }
    }
}
