namespace ZTP_Lab1.Imaging
{
    public readonly record struct RgbColor(byte R, byte G, byte B)
    {
        public string ToHex() => $"#{R:X2}{G:X2}{B:X2}";
    }

    /// <param name="Share">Udział koloru w obrazie (0–1).</param>
    public sealed record DominantColor(RgbColor Color, double Share);

    /// <summary>Wynik analizy obrazu.</summary>
    public sealed class ImageStatistics
    {
        public required int Width { get; init; }

        public required int Height { get; init; }

        public required int[] LuminanceHistogram { get; init; }

        public required int[] RedHistogram { get; init; }

        public required int[] GreenHistogram { get; init; }

        public required int[] BlueHistogram { get; init; }

        public required double MeanLuminance { get; init; }

        public required double StdDevLuminance { get; init; }

        public required int MedianLuminance { get; init; }

        public required int MinLuminance { get; init; }

        public required int MaxLuminance { get; init; }

        public required double MeanRed { get; init; }

        public required double MeanGreen { get; init; }

        public required double MeanBlue { get; init; }

        /// <summary>Entropia jasności w bitach.</summary>
        public required double Entropy { get; init; }

        public required int OtsuThreshold { get; init; }

        /// <summary>Wariancja Laplasjanu jasności – im większa, tym ostrzejszy obraz.</summary>
        public required double Sharpness { get; init; }

        public required IReadOnlyList<DominantColor> DominantColors { get; init; }
    }
}
