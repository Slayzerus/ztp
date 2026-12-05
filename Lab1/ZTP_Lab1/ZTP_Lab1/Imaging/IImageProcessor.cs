namespace ZTP_Lab1.Imaging
{
    /// <summary>
    /// Operacje na obrazie. Każda operacja zwraca NOWY obraz – źródło pozostaje bez zmian
    /// (poprzedni obraz staje się śmieciem, chyba że ktoś go jeszcze trzyma, np. historia).
    /// </summary>
    public interface IImageProcessor
    {
        string Name { get; }

        PixelBuffer Grayscale(PixelBuffer source);

        PixelBuffer Invert(PixelBuffer source);

        PixelBuffer GaussianBlur(PixelBuffer source, int radius);

        /// <summary>Wykrywanie krawędzi operatorem Sobela (moduł gradientu jasności).</summary>
        PixelBuffer DetectEdges(PixelBuffer source);

        /// <summary>Binaryzacja z progiem wyznaczonym metodą Otsu.</summary>
        PixelBuffer Threshold(PixelBuffer source);

        ImageStatistics Analyze(PixelBuffer source);
    }
}
