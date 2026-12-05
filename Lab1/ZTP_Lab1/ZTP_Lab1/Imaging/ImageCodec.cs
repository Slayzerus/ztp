using SkiaSharp;

namespace ZTP_Lab1.Imaging
{
    /// <summary>
    /// Dekodowanie i kodowanie plików graficznych przez SkiaSharp. Piksele są dekodowane prosto do tablicy
    /// zarządzanej (<see cref="PixelBuffer.Data"/>), więc cały obraz jest widoczny dla GC i dotMemory.
    /// Obiekty SkiaSharp (SKCodec, SKImage, SKData) trzymają pamięć niezarządzaną – dlatego zawsze <c>using</c>.
    /// </summary>
    public static class ImageCodec
    {
        public static PixelBuffer Decode(Stream stream)
        {
            using var codec = SKCodec.Create(stream)
                ?? throw new NotSupportedException("Nieobsługiwany format obrazu (obsługiwane: JPEG, PNG, WebP, GIF, BMP).");

            var info = new SKImageInfo(codec.Info.Width, codec.Info.Height, SKColorType.Rgba8888, SKAlphaType.Unpremul);
            var image = new PixelBuffer(info.Width, info.Height);
            var result = codec.GetPixels(info, image.Data);
            if (result is not (SKCodecResult.Success or SKCodecResult.IncompleteInput))
                throw new InvalidDataException($"Nie udało się zdekodować obrazu ({result}).");

            return ApplyOrientation(image, codec.EncodedOrigin);
        }

        public static byte[] EncodePng(PixelBuffer image)
        {
            var info = new SKImageInfo(image.Width, image.Height, SKColorType.Rgba8888, SKAlphaType.Unpremul);
            using var skImage = SKImage.FromPixelCopy(info, image.Data);
            using var data = skImage.Encode(SKEncodedImageFormat.Png, 100);
            return data.ToArray();
        }

        /// <summary>Zdjęcia z telefonu zapisują obrót w EXIF – obracamy piksele, żeby obraz nie leżał na boku.</summary>
        private static PixelBuffer ApplyOrientation(PixelBuffer image, SKEncodedOrigin origin) => origin switch
        {
            SKEncodedOrigin.RightTop => ImageTransforms.RotateClockwise(image, 1),
            SKEncodedOrigin.BottomRight => ImageTransforms.RotateClockwise(image, 2),
            SKEncodedOrigin.LeftBottom => ImageTransforms.RotateClockwise(image, 3),
            _ => image,
        };
    }
}
