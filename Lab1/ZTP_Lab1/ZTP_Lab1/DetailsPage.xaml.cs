using System.Diagnostics;
using ZTP_Lab1.Diagnostics;
using ZTP_Lab1.Imaging;
using ZTP_Lab1.Services;

namespace ZTP_Lab1
{
    /// <summary>
    /// SCENARIUSZ WYCIEKU #2 – zapomniane odpięcie od zdarzenia długo żyjącego obiektu.
    ///
    /// Strona subskrybuje <see cref="ImageWorkspace.ImageChanged"/>. ImageWorkspace jest singletonem, więc jego
    /// delegat zdarzenia trzyma referencję do strony. Jeśli strona nie odepnie się przy zamknięciu, to po
    /// nawigacji wstecz nadal żyje – razem z miniaturą i obrazami kanałów – i dalej przelicza je przy każdej
    /// zmianie obrazu, choć nikt jej nie widzi.
    /// W dotMemory: liczba obiektów DetailsPage rośnie z każdym otwarciem; ścieżka do korzenia prowadzi przez
    /// EventHandler → ImageWorkspace.
    /// </summary>
    public partial class DetailsPage : ContentPage
    {
        private const int ChannelPreviewMaxSize = 1024;

        // Słabe referencje nie trzymają stron przy życiu – pozwalają tylko policzyć, ile ich jeszcze żyje.
        private static readonly List<WeakReference<DetailsPage>> s_instances = [];
        private static int s_createdCount;

        private readonly ImageWorkspace _workspace;
        private readonly int _instanceNumber;
        private bool _subscribed;
        private bool _visible;
        private int _refreshCount;

        // Dane trzymane przez stronę – jeśli strona wycieka, wyciekają razem z nią.
        private PixelBuffer? _thumbnail;
        private PixelBuffer[] _channels = [];
        private byte[][] _channelPngs = [];

        public DetailsPage(ImageWorkspace workspace)
        {
            InitializeComponent();
            _workspace = workspace;
            _instanceNumber = ++s_createdCount;
            s_instances.Add(new WeakReference<DetailsPage>(this));
            InstanceLabel.Text = $"Kanały RGB – instancja #{_instanceNumber}";
        }

        public static int AliveInstanceCount
        {
            get
            {
                s_instances.RemoveAll(reference => !reference.TryGetTarget(out _));
                return s_instances.Count;
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            _visible = true;
            if (!_subscribed)
            {
                _workspace.ImageChanged += OnImageChanged;
                _subscribed = true;
            }

            LeakInfoLabel.Text = _workspace.SimulateEventLeak
                ? "Symulacja wycieku WŁĄCZONA: po zamknięciu ta strona NIE odepnie się od ImageWorkspace.ImageChanged, " +
                  "więc zostanie w pamięci razem ze swoimi buforami i dalej będzie przeliczać kanały przy każdej zmianie obrazu."
                : "Po zamknięciu strona odepnie się od ImageWorkspace.ImageChanged i będzie mogła zostać zebrana przez GC.";

            _ = RefreshAsync();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            _visible = false;

            // Poprawnie: odpinamy się od publishera, który żyje dłużej niż my.
            // Przy włączonej symulacji ten krok jest pomijany – to właśnie jest wyciek.
            if (_subscribed && !_workspace.SimulateEventLeak)
            {
                _workspace.ImageChanged -= OnImageChanged;
                _subscribed = false;
            }
        }

        private async void OnCloseClicked(object? sender, EventArgs e) => await Navigation.PopAsync();

        private void OnImageChanged(object? sender, EventArgs e)
        {
            Debug.WriteLine($"[DetailsPage #{_instanceNumber}] ImageChanged – przeliczam kanały (strona widoczna: {_visible})");
            _ = RefreshAsync();
        }

        private async Task RefreshAsync()
        {
            var source = _workspace.Current;
            var statistics = _workspace.Statistics;
            if (source is null || statistics is null)
                return;

            var (thumbnail, channels, pngs) = await Task.Run(() =>
            {
                var small = ImageTransforms.Downscale(source, ChannelPreviewMaxSize);
                PixelBuffer[] split = [ImageTransforms.ExtractChannel(small, 0), ImageTransforms.ExtractChannel(small, 1), ImageTransforms.ExtractChannel(small, 2)];
                return (small, split, split.Select(ImageCodec.EncodePng).ToArray());
            });

            _thumbnail = thumbnail;
            _channels = channels;
            _channelPngs = pngs;
            _refreshCount++;

            RedChannelImage.Source = ImageSource.FromStream(() => new MemoryStream(pngs[0]));
            GreenChannelImage.Source = ImageSource.FromStream(() => new MemoryStream(pngs[1]));
            BlueChannelImage.Source = ImageSource.FromStream(() => new MemoryStream(pngs[2]));
            RedStatsLabel.Text = DescribeChannel(statistics.RedHistogram);
            GreenStatsLabel.Text = DescribeChannel(statistics.GreenHistogram);
            BlueStatsLabel.Text = DescribeChannel(statistics.BlueHistogram);

            long heldBytes = channels.Sum(c => c.SizeInBytes) + pngs.Sum(p => (long)p.Length)
                + (ReferenceEquals(thumbnail, source) ? 0 : thumbnail.SizeInBytes);
            BuffersLabel.Text = $"Ta instancja trzyma {MemoryStats.FormatBytes(heldBytes)} własnych buforów " +
                                $"(miniatura {thumbnail.Width}×{thumbnail.Height}, 3 obrazy kanałów, 3 PNG). Odświeżeń: {_refreshCount}.";

            UpdateHistory();
        }

        private void UpdateHistory()
        {
            var entries = ProcessingHistory.Entries;
            HistorySummaryLabel.Text = entries.Count == 0
                ? "Historia jest pusta – włącz „Wyciek #1” na stronie głównej, aby każdy wynik był w niej zapamiętywany."
                : $"{entries.Count} obrazów, razem {MemoryStats.FormatBytes(ProcessingHistory.TotalBytes)} – żaden nie zostanie zwolniony, dopóki lista ich trzyma.";

            HistoryList.Children.Clear();
            foreach (var entry in entries.TakeLast(15).Reverse())
            {
                HistoryList.Children.Add(new Label
                {
                    FontSize = 12,
                    Text = $"{entry.Timestamp:HH:mm:ss}  ·  {entry.Operation}  ·  {entry.Implementation}  ·  " +
                           $"{entry.Image.Width}×{entry.Image.Height}  ·  {MemoryStats.FormatBytes(entry.Image.SizeInBytes)}",
                });
            }
        }

        private static string DescribeChannel(int[] histogram)
        {
            double mean = HistogramMath.Mean(histogram);
            return $"średnia {mean:0.0} · σ {HistogramMath.StandardDeviation(histogram, mean):0.0} · " +
                   $"mediana {HistogramMath.Median(histogram)} · entropia {HistogramMath.Entropy(histogram):0.00} bit";
        }
    }
}
