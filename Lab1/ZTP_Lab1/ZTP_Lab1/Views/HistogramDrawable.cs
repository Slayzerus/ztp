using ZTP_Lab1.Imaging;

namespace ZTP_Lab1.Views
{
    /// <summary>Histogram jasności (wypełniony) i kanałów R, G, B (linie), oś Y w skali pierwiastkowej.</summary>
    public sealed class HistogramDrawable : IDrawable
    {
        private static readonly Color RedLine = Color.FromRgb(229, 57, 53);
        private static readonly Color GreenLine = Color.FromRgb(67, 160, 71);
        private static readonly Color BlueLine = Color.FromRgb(30, 136, 229);

        public ImageStatistics? Statistics { get; set; }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            var area = new RectF(dirtyRect.X + 1, dirtyRect.Y + 1, dirtyRect.Width - 2, dirtyRect.Height - 2);
            canvas.StrokeColor = Colors.Gray.WithAlpha(0.4f);
            canvas.StrokeSize = 1;
            canvas.DrawRoundedRectangle(area, 6);

            var statistics = Statistics;
            if (statistics is null)
            {
                canvas.FontColor = Colors.Gray;
                canvas.FontSize = 13;
                canvas.DrawString("Histogram pojawi się po wczytaniu obrazu", area,
                    Microsoft.Maui.Graphics.HorizontalAlignment.Center, Microsoft.Maui.Graphics.VerticalAlignment.Center);
                return;
            }

            var plot = new RectF(area.X + 8, area.Y + 8, area.Width - 16, area.Height - 16);
            int[][] histograms = [statistics.LuminanceHistogram, statistics.RedHistogram, statistics.GreenHistogram, statistics.BlueHistogram];
            int max = histograms.Max(h => h.Max());
            if (max == 0)
                return;

            canvas.FillColor = Colors.Gray.WithAlpha(0.35f);
            canvas.FillPath(CreatePath(statistics.LuminanceHistogram, plot, max, closed: true));

            canvas.StrokeSize = 1.5f;
            DrawCurve(canvas, statistics.RedHistogram, plot, max, RedLine);
            DrawCurve(canvas, statistics.GreenHistogram, plot, max, GreenLine);
            DrawCurve(canvas, statistics.BlueHistogram, plot, max, BlueLine);
        }

        private static void DrawCurve(ICanvas canvas, int[] histogram, RectF plot, int max, Color color)
        {
            canvas.StrokeColor = color.WithAlpha(0.85f);
            canvas.DrawPath(CreatePath(histogram, plot, max, closed: false));
        }

        private static PathF CreatePath(int[] histogram, RectF plot, int max, bool closed)
        {
            var path = new PathF();
            float step = plot.Width / (histogram.Length - 1);
            if (closed)
                path.MoveTo(plot.Left, plot.Bottom);

            for (int v = 0; v < histogram.Length; v++)
            {
                float x = plot.Left + v * step;
                float y = plot.Bottom - plot.Height * MathF.Sqrt(histogram[v] / (float)max);
                if (v == 0 && !closed)
                    path.MoveTo(x, y);
                else
                    path.LineTo(x, y);
            }

            if (closed)
            {
                path.LineTo(plot.Right, plot.Bottom);
                path.Close();
            }

            return path;
        }
    }
}
