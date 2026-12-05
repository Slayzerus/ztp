namespace ZTP_Lab1.Imaging
{
    /// <summary>
    /// Obraz testowy liczony od zera (fraktal Mandelbrota) – pozwala ćwiczyć bez żadnego pliku
    /// i dowolnie dobierać rozmiar, a więc i wielkość alokacji.
    /// </summary>
    public static class TestImageGenerator
    {
        public static PixelBuffer CreateMandelbrot(int width, int height, int maxIterations = 300)
        {
            var image = new PixelBuffer(width, height);
            byte[] data = image.Data;
            const double centerX = -0.65, centerY = 0.0;
            double scale = Math.Max(3.0 / width, 2.4 / height);

            Parallel.For(0, height, y =>
            {
                double ci = centerY + (y - height / 2.0) * scale;
                for (int x = 0; x < width; x++)
                {
                    double cr = centerX + (x - width / 2.0) * scale;
                    double t = SmoothEscapeTime(cr, ci, maxIterations);
                    int o = (y * width + x) * 4;
                    if (t < 0)
                    {
                        data[o] = 10;
                        data[o + 1] = 8;
                        data[o + 2] = 24;
                    }
                    else
                    {
                        // Paleta kosinusowa: kolor = 0.5 + 0.5·cos(2π(v + przesunięcie kanału)).
                        double v = Math.Sqrt(t) * 0.18;
                        data[o] = PixelMath.ToByte(255 * (0.5 + 0.5 * Math.Cos(2 * Math.PI * (v + 0.55))));
                        data[o + 1] = PixelMath.ToByte(255 * (0.5 + 0.5 * Math.Cos(2 * Math.PI * (v + 0.65))));
                        data[o + 2] = PixelMath.ToByte(255 * (0.5 + 0.5 * Math.Cos(2 * Math.PI * (v + 0.80))));
                    }

                    data[o + 3] = 255;
                }
            });

            return image;
        }

        /// <summary>Wygładzona liczba iteracji do ucieczki; -1 dla punktów należących do zbioru.</summary>
        private static double SmoothEscapeTime(double cr, double ci, int maxIterations)
        {
            // Szybki test: główna kardioida i koło okresu 2 na pewno należą do zbioru.
            double q = (cr - 0.25) * (cr - 0.25) + ci * ci;
            if (q * (q + (cr - 0.25)) <= 0.25 * ci * ci || (cr + 1) * (cr + 1) + ci * ci <= 0.0625)
                return -1;

            double zr = 0, zi = 0;
            for (int n = 0; n < maxIterations; n++)
            {
                double zr2 = zr * zr, zi2 = zi * zi;
                if (zr2 + zi2 > 256)
                    return n + 1 - Math.Log2(Math.Log2(zr2 + zi2) / 2);

                zi = 2 * zr * zi + ci;
                zr = zr2 - zi2 + cr;
            }

            return -1;
        }
    }
}
