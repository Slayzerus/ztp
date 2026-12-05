namespace ZTP_Lab1.Imaging
{
    /// <summary>
    /// Obraz trzymany w całości w pamięci zarządzanej: piksele RGBA (4 bajty na piksel) w jednej tablicy byte[].
    /// Tablica większa niż 85 000 B trafia na Large Object Heap – w dotMemory widać ją jako jeden duży byte[]
    /// (np. 1920×1080 = 7,9 MB, 4000×3000 = 45,8 MB).
    /// </summary>
    public sealed class PixelBuffer
    {
        public const int BytesPerPixel = 4;

        public PixelBuffer(int width, int height)
            : this(width, height, new byte[checked(width * height * BytesPerPixel)])
        {
        }

        public PixelBuffer(int width, int height, byte[] data)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
            if (data.Length != (long)width * height * BytesPerPixel)
                throw new ArgumentException("Rozmiar bufora nie pasuje do wymiarów obrazu.", nameof(data));

            Width = width;
            Height = height;
            Data = data;
        }

        public int Width { get; }

        public int Height { get; }

        /// <summary>Piksele w kolejności wierszy, kanały R, G, B, A.</summary>
        public byte[] Data { get; }

        public int PixelCount => Width * Height;

        public int Stride => Width * BytesPerPixel;

        public long SizeInBytes => Data.LongLength;
    }
}
