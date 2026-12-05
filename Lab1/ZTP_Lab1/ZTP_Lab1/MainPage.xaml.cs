using ZTP_Lab1.Diagnostics;
using ZTP_Lab1.Imaging;
using ZTP_Lab1.Services;
using ZTP_Lab1.Views;

namespace ZTP_Lab1
{
    public partial class MainPage : ContentPage
    {
        private static readonly (int Width, int Height)[] TestImageSizes = [(1280, 720), (1920, 1080), (4000, 3000), (8000, 6000)];

        /// <summary>Powyżej tej liczby pikseli tryb naiwny pyta o potwierdzenie (miliony obiektów, długi czas).</summary>
        private const int NaiveWarningPixelCount = 5_000_000;

        private readonly ImageWorkspace _workspace;
        private readonly HistogramDrawable _histogram = new();
        private readonly IDispatcherTimer _memoryTimer;
        private readonly View[] _busyDisabledControls;
        private int _snapshotCounter;
        private string _lastOperation = "start aplikacji";

        public MainPage(ImageWorkspace workspace)
        {
            InitializeComponent();
            _workspace = workspace;

            HistogramView.Drawable = _histogram;
            TestImageSizePicker.ItemsSource = TestImageSizes
                .Select(s => $"{s.Width} × {s.Height} ({MemoryStats.FormatBytes((long)s.Width * s.Height * PixelBuffer.BytesPerPixel)})")
                .ToList();
            TestImageSizePicker.SelectedIndex = 1;

            _busyDisabledControls =
            [
                LoadFileButton, GenerateButton, NaiveSwitch, GrayscaleButton, InvertButton, BlurButton, EdgesButton,
                ThresholdButton, ResetButton, PipelineButton, StressTestButton, OpenDetailsButton,
            ];

            _memoryTimer = Dispatcher.CreateTimer();
            _memoryTimer.Interval = TimeSpan.FromSeconds(1);
            _memoryTimer.Tick += (_, _) => UpdateMemoryPanel();

            UpdateImplementationHint();
            UpdateImageView(null);
            UpdateMemoryPanel();
        }

        private int BlurRadius => (int)Math.Round(BlurRadiusSlider.Value);

        protected override void OnAppearing()
        {
            base.OnAppearing();
            UpdateMemoryPanel();
            _memoryTimer.Start();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            _memoryTimer.Stop();
        }

        private async void OnLoadFileClicked(object? sender, EventArgs e)
        {
            var file = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Wybierz zdjęcie",
                FileTypes = FilePickerFileType.Images,
            });
            if (file is null)
                return;

            await RunAsync(async () =>
            {
                await using var stream = await file.OpenReadAsync();
                return await _workspace.LoadAsync(stream, file.FileName);
            });
        }

        private async void OnGenerateClicked(object? sender, EventArgs e)
        {
            var (width, height) = TestImageSizes[Math.Max(TestImageSizePicker.SelectedIndex, 0)];
            await RunAsync(() => _workspace.GenerateTestImageAsync(width, height));
        }

        private async void OnGrayscaleClicked(object? sender, EventArgs e) => await ApplyAsync(ImageOperation.Grayscale);

        private async void OnInvertClicked(object? sender, EventArgs e) => await ApplyAsync(ImageOperation.Invert);

        private async void OnBlurClicked(object? sender, EventArgs e) => await ApplyAsync(ImageOperation.GaussianBlur);

        private async void OnEdgesClicked(object? sender, EventArgs e) => await ApplyAsync(ImageOperation.DetectEdges);

        private async void OnThresholdClicked(object? sender, EventArgs e) => await ApplyAsync(ImageOperation.Threshold);

        private async void OnResetClicked(object? sender, EventArgs e)
        {
            if (await EnsureImageAsync())
                await RunAsync(_workspace.ResetAsync);
        }

        private async void OnPipelineClicked(object? sender, EventArgs e)
        {
            if (await EnsureImageAsync() && await ConfirmNaiveAsync())
                await RunAsync(() => _workspace.RunPipelineAsync(BlurRadius));
        }

        private async void OnStressTestClicked(object? sender, EventArgs e)
        {
            int iterations = (int)StressIterationsStepper.Value;
            if (await EnsureImageAsync() && await ConfirmNaiveAsync())
                await RunAsync(() => _workspace.RunPipelineAsync(BlurRadius, iterations));
        }

        private void OnBlurRadiusChanged(object? sender, ValueChangedEventArgs e) =>
            BlurRadiusLabel.Text = BlurRadius.ToString();

        private void OnStressIterationsChanged(object? sender, ValueChangedEventArgs e) =>
            StressIterationsLabel.Text = ((int)e.NewValue).ToString();

        private void OnNaiveToggled(object? sender, ToggledEventArgs e)
        {
            _workspace.UseNaiveImplementation = e.Value;
            UpdateImplementationHint();
        }

        private void OnKeepHistoryToggled(object? sender, ToggledEventArgs e) => _workspace.KeepHistory = e.Value;

        private void OnEventLeakToggled(object? sender, ToggledEventArgs e) => _workspace.SimulateEventLeak = e.Value;

        private void OnClearHistoryClicked(object? sender, EventArgs e)
        {
            // Po wyczyszczeniu obrazy są już nieosiągalne, ale pamięć wróci dopiero po GC (LOH zbiera dopiero gen2).
            ProcessingHistory.Clear();
            UpdateMemoryPanel();
        }

        private async void OnOpenDetailsClicked(object? sender, EventArgs e)
        {
            if (await EnsureImageAsync())
                await Navigation.PushAsync(new DetailsPage(_workspace));
        }

        private void OnForceGcClicked(object? sender, EventArgs e)
        {
            MemoryStats.ForceFullCollection();
            UpdateMemoryPanel();
        }

        private async void OnSnapshotClicked(object? sender, EventArgs e)
        {
            if (!DotMemory.IsAttached)
            {
                await DisplayAlertAsync("dotMemory",
                    "Aplikacja nie działa pod kontrolą dotMemory. Uruchom ją z dotMemory (Run → Standalone application → ZTP_Lab1.exe), " +
                    "wtedy ten przycisk zapisze nazwany snapshot w bieżącej sesji.", "OK");
                return;
            }

            string name = $"#{++_snapshotCounter} po: {_lastOperation}";
            DotMemory.TakeSnapshot(name);
            DotMemoryStatusLabel.Text = $"Zapisano snapshot „{name}”.";
        }

        private async Task ApplyAsync(ImageOperation operation)
        {
            if (await EnsureImageAsync() && await ConfirmNaiveAsync())
                await RunAsync(() => _workspace.ApplyAsync(operation, BlurRadius));
        }

        private async Task RunAsync(Func<Task<OperationReport>> action)
        {
            SetBusy(true);
            try
            {
                var report = await action();
                _lastOperation = report.Title;
                UpdateImageView(report);
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Błąd", ex.Message, "OK");
            }
            finally
            {
                SetBusy(false);
                UpdateMemoryPanel();
            }
        }

        private async Task<bool> EnsureImageAsync()
        {
            if (_workspace.Current is not null)
                return true;

            await DisplayAlertAsync("Brak obrazu", "Najpierw wczytaj zdjęcie z dysku albo wygeneruj obraz testowy.", "OK");
            return false;
        }

        private async Task<bool> ConfirmNaiveAsync()
        {
            var current = _workspace.Current;
            if (!_workspace.UseNaiveImplementation || current is null || current.PixelCount <= NaiveWarningPixelCount)
                return true;

            return await DisplayAlertAsync("Tryb naiwny",
                $"Obraz ma {current.PixelCount / 1_000_000.0:0.#} mln pikseli. W trybie naiwnym każdy piksel to osobny obiekt, " +
                "więc operacja może trwać kilkadziesiąt sekund i zająć kilka GB pamięci. Kontynuować?",
                "Kontynuuj", "Anuluj");
        }

        private void SetBusy(bool busy)
        {
            BusyIndicator.IsVisible = busy;
            BusyIndicator.IsRunning = busy;
            foreach (var control in _busyDisabledControls)
                control.IsEnabled = !busy;
        }

        private void UpdateImplementationHint()
        {
            ImplementationHint.Text = _workspace.UseNaiveImplementation
                ? "Naiwna: List<Pixel> z milionami obiektów, LINQ i alokacje w pętlach po pikselach, rozmycie pełnym jądrem 2D. " +
                  "Wyniki identyczne jak w wersji zoptymalizowanej – różni się tylko zużycie pamięci i czas."
                : "Zoptymalizowana: Span<byte> na jednej tablicy, bufory pomocnicze z ArrayPool, Parallel.For. " +
                  "Na operację przypada praktycznie jedna duża alokacja – obraz wynikowy.";
        }

        private void UpdateImageView(OperationReport? report)
        {
            var current = _workspace.Current;
            var preview = _workspace.PreviewPng;

            PreviewImage.Source = preview is null ? null : ImageSource.FromStream(() => new MemoryStream(preview));
            PlaceholderLabel.IsVisible = preview is null;
            ImageTitleLabel.Text = current is null
                ? "Brak obrazu"
                : $"{_workspace.SourceName} · {current.Width} × {current.Height} px · bufor {MemoryStats.FormatBytes(current.SizeInBytes)}";
            StepsLabel.Text = current is null ? "" : string.Join(" → ", _workspace.Steps.Prepend("Oryginał"));

            if (report is not null)
            {
                ReportLabel.Text =
                    $"{report.Title} [{report.Implementation}]: {FormatDuration(report.Processing.Elapsed)}, " +
                    $"zaalokowano {MemoryStats.FormatBytes(report.Processing.AllocatedBytes)}   ·   " +
                    $"analiza: {FormatDuration(report.Analysis.Elapsed)}, {MemoryStats.FormatBytes(report.Analysis.AllocatedBytes)}";
            }

            var statistics = _workspace.Statistics;
            _histogram.Statistics = statistics;
            HistogramView.Invalidate();
            UpdateStatistics(statistics);
        }

        private void UpdateStatistics(ImageStatistics? s)
        {
            MeanLabel.Text = s is null ? "–" : $"{s.MeanLuminance:0.00}";
            StdDevLabel.Text = s is null ? "–" : $"{s.StdDevLuminance:0.00}";
            MedianLabel.Text = s is null ? "–" : $"{s.MedianLuminance}";
            MinMaxLabel.Text = s is null ? "–" : $"{s.MinLuminance} / {s.MaxLuminance}";
            EntropyLabel.Text = s is null ? "–" : $"{s.Entropy:0.000} bit";
            OtsuLabel.Text = s is null ? "–" : $"{s.OtsuThreshold}";
            SharpnessLabel.Text = s is null ? "–" : $"{s.Sharpness:0.0}";
            MeanRgbLabel.Text = s is null ? "–" : $"{s.MeanRed:0.0} / {s.MeanGreen:0.0} / {s.MeanBlue:0.0}";

            DominantColorsLayout.Children.Clear();
            if (s is null)
                return;

            foreach (var dominant in s.DominantColors)
            {
                DominantColorsLayout.Children.Add(new HorizontalStackLayout
                {
                    Spacing = 6,
                    Children =
                    {
                        new Border
                        {
                            BackgroundColor = Color.FromRgb(dominant.Color.R, dominant.Color.G, dominant.Color.B),
                            Stroke = Colors.Gray,
                            StrokeThickness = 1,
                            StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 4 },
                            WidthRequest = 22,
                            HeightRequest = 22,
                            VerticalOptions = LayoutOptions.Center,
                        },
                        new Label
                        {
                            Text = $"{dominant.Color.ToHex()} {dominant.Share:P0}",
                            FontSize = 12,
                            VerticalOptions = LayoutOptions.Center,
                        },
                    },
                });
            }
        }

        private void UpdateMemoryPanel()
        {
            var memory = MemoryStats.Capture();
            ManagedHeapLabel.Text = MemoryStats.FormatBytes(memory.ManagedHeapBytes);
            LohLabel.Text = MemoryStats.FormatBytes(memory.LargeObjectHeapBytes);
            WorkingSetLabel.Text = MemoryStats.FormatBytes(memory.WorkingSetBytes);
            TotalAllocatedLabel.Text = MemoryStats.FormatBytes(memory.TotalAllocatedBytes);
            GcCountLabel.Text = $"{memory.Gen0Collections} / {memory.Gen1Collections} / {memory.Gen2Collections}";
            SubscribersLabel.Text = _workspace.ImageChangedSubscriberCount.ToString();
            DetailsInstancesLabel.Text = DetailsPage.AliveInstanceCount.ToString();
            HistoryLabel.Text = $"Historia: {ProcessingHistory.Count} obrazów, {MemoryStats.FormatBytes(ProcessingHistory.TotalBytes)}";

            if (_snapshotCounter == 0)
            {
                DotMemoryStatusLabel.Text = DotMemory.IsAttached
                    ? "dotMemory: profiler podłączony – przycisk zapisze nazwany snapshot w bieżącej sesji."
                    : "dotMemory: profiler niewykryty. Snapshoty możesz robić w samym dotMemory albo uruchomić aplikację pod profilerem, by działał przycisk.";
            }
        }

        private static string FormatDuration(TimeSpan duration) =>
            duration.TotalSeconds >= 1 ? $"{duration.TotalSeconds:0.00} s" : $"{duration.TotalMilliseconds:0} ms";
    }
}
