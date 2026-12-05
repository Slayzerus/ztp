using System.Runtime.InteropServices;

namespace ZTP_Lab1.Imaging
{
    /// <summary>Operacje pomocnicze (podgląd, kanały, obrót) – wspólne dla obu trybów, nie biorą udziału w porównaniu.</summary>
    public static class ImageTransforms
    {
        /// <summary>
        /// Zmniejsza obraz (uśrednianie bloków pikseli) tak, by dłuższy bok miał co najwyżej <paramref name="maxSize"/> px.
        /// Jeśli obraz jest już wystarczająco mały, zwraca ten sam obiekt bez kopiowania.
        /// </summary>
        public static PixelBuffer Downscale(PixelBuffer source, int maxSize)
        {
            int longest = Math.Max(source.Width, source.Height);
            if (longest <= maxSize)
                return source;

            double scale = (double)maxSize / longest;
            int sw = source.Width, sh = source.Height;
            int w = Math.Max(1, (int)Math.Round(sw * scale));
            int h = Math.Max(1, (int)Math.Round(sh * scale));
            var result = new PixelBuffer(w, h);
            byte[] src = source.Data, dst = result.Data;

            Parallel.For(0, h, y =>
            {
                int y0 = (int)((long)y * sh / h);
                int y1 = Math.Max(y0 + 1, (int)((long)(y + 1) * sh / h));
                for (int x = 0; x < w; x++)
                {
                    int x0 = (int)((long)x * sw / w);
                    int x1 = Math.Max(x0 + 1, (int)((long)(x + 1) * sw / w));
                    long r = 0, g = 0, b = 0, a = 0;
                    for (int sy = y0; sy < y1; sy++)
                    {
                        for (int sx = x0, i = (sy * sw + x0) * 4; sx < x1; sx++, i += 4)
                        {
                            r += src[i];
                            g += src[i + 1];
                            b += src[i + 2];
                            a += src[i + 3];
                        }
                    }

                    int count = (y1 - y0) * (x1 - x0);
                    int o = (y * w + x) * 4;
                    dst[o] = (byte)((r + count / 2) / count);
                    dst[o + 1] = (byte)((g + count / 2) / count);
                    dst[o + 2] = (byte)((b + count / 2) / count);
                    dst[o + 3] = (byte)((a + count / 2) / count);
                }
            });

            return result;
        }

        /// <summary>Zostawia jeden kanał (0 = R, 1 = G, 2 = B) w jego własnym kolorze.</summary>
        public static PixelBuffer ExtractChannel(PixelBuffer source, int channel)
        {
            if (channel is < 0 or > 2)
                throw new ArgumentOutOfRangeException(nameof(channel));

            var result = new PixelBuffer(source.Width, source.Height);
            ReadOnlySpan<byte> src = source.Data;
            Span<byte> dst = result.Data;
            for (int i = 0; i < src.Length; i += 4)
            {
                dst[i + channel] = src[i + channel];
                dst[i + 3] = 255;
            }

            return result;
        }

        public static PixelBuffer RotateClockwise(PixelBuffer source, int quarterTurns)
        {
            quarterTurns = ((quarterTurns % 4) + 4) % 4;
            if (quarterTurns == 0)
                return source;

            int w = source.Width, h = source.Height;
            var result = quarterTurns == 2 ? new PixelBuffer(w, h) : new PixelBuffer(h, w);
            int resultWidth = result.Width;

            // Piksel RGBA traktujemy jako jedną liczbę 32-bitową – przenosimy go w całości.
            ReadOnlySpan<uint> src = MemoryMarshal.Cast<byte, uint>(source.Data);
            Span<uint> dst = MemoryMarshal.Cast<byte, uint>(result.Data.AsSpan());
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    (int dx, int dy) = quarterTurns switch
                    {
                        1 => (h - 1 - y, x),
                        2 => (w - 1 - x, h - 1 - y),
                        _ => (y, w - 1 - x),
                    };
                    dst[dy * resultWidth + dx] = src[y * w + x];
                }
            }

            return result;
        }
    }
}
