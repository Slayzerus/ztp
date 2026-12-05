namespace ZTP_Lab1.Imaging
{
    /// <summary>
    /// Wzory wspólne dla obu implementacji – dzięki temu wersja naiwna i zoptymalizowana dają te same wyniki,
    /// a różnią się wyłącznie sposobem korzystania z pamięci.
    /// </summary>
    public static class PixelMath
    {
        /// <summary>Jasność wg ITU-R BT.601 w arytmetyce całkowitej (wagi 77/150/29 sumują się do 256).</summary>
        public static int Luminance(int r, int g, int b) => (77 * r + 150 * g + 29 * b) >> 8;

        public static byte ToByte(double value) => (byte)Math.Clamp((int)(value + 0.5), 0, 255);

        public static byte SobelMagnitude(int gx, int gy) => ToByte(Math.Sqrt(gx * gx + gy * gy));

        /// <summary>Znormalizowane jądro Gaussa 1D o długości 2·radius + 1.</summary>
        public static double[] GaussianKernel(int radius)
        {
            double sigma = Math.Max(radius / 2.0, 0.5);
            var kernel = new double[2 * radius + 1];
            double sum = 0;
            for (int i = 0; i < kernel.Length; i++)
            {
                double d = i - radius;
                kernel[i] = Math.Exp(-(d * d) / (2 * sigma * sigma));
                sum += kernel[i];
            }

            for (int i = 0; i < kernel.Length; i++)
                kernel[i] /= sum;

            return kernel;
        }
    }

    /// <summary>Parametry grupowania k-means używanego do wyznaczania dominujących kolorów.</summary>
    public static class ColorClustering
    {
        public const int ClusterCount = 5;
        public const int Iterations = 10;
        public const int MaxSamples = 20_000;

        public static int SampleStep(int pixelCount) => Math.Max(1, pixelCount / MaxSamples);
    }
}
