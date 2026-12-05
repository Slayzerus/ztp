namespace ZTP_Lab2.Operations
{
    /// <summary>
    /// Operacje na tablicach – odpowiednik IImageProcessor z Lab1. Każda implementacja liczy dokładnie to samo
    /// (dla float – z dokładnością do kolejności sumowania), a różni się wyłącznie sposobem wykonania:
    /// LINQ, zwykła pętla, SIMD przez Vector&lt;T&gt;, intrinsics AVX2 i AVX-512.
    /// Poprawność wszystkich wersji sprawdza Diagnostics.Verification przed uruchomieniem benchmarków.
    /// </summary>
    public interface IArrayOperations
    {
        string Name { get; }

        /// <summary>Czy implementacja może działać na tym procesorze (intrinsics wymagają konkretnych zestawów instrukcji).</summary>
        bool IsSupported { get; }

        /// <summary>Suma elementów (arytmetyka bez kontroli przepełnienia, jak zwykłe <c>+</c> w C#).</summary>
        int Sum(int[] data);

        /// <summary>Minimum i maksimum w jednym przejściu. Dla pustej tablicy – <see cref="InvalidOperationException"/>.</summary>
        (int Min, int Max) MinMax(int[] data);

        /// <summary>Iloczyn skalarny Σ aᵢ·bᵢ. Tablice muszą mieć tę samą długość.</summary>
        float DotProduct(float[] a, float[] b);

        /// <summary>Suma elementów większych od progu – warunek w pętli (scenariusz przewidywania skoków).</summary>
        int SumGreaterThan(int[] data, int threshold);

        /// <summary>
        /// destination[i] = min(source[i] + value, 255) – dodawanie z nasyceniem (np. rozjaśnianie obrazu).
        /// Na bajtach mieści się 4× więcej elementów w wektorze niż na intach: Vector&lt;byte&gt;.Count = 4 · Vector&lt;int&gt;.Count.
        /// </summary>
        void AddSaturate(byte[] source, byte value, byte[] destination);
    }

    /// <summary>
    /// Wspólne sprawdzenia argumentów. W wersjach SIMD są niezbędne: czytamy i piszemy przez <c>LoadUnsafe</c>/<c>StoreUnsafe</c>
    /// bez kontroli zakresów, więc za krótka tablica oznaczałaby odczyt lub zapis poza nią.
    /// </summary>
    internal static class ArrayGuard
    {
        public static void NotEmpty(int[] data)
        {
            ArgumentNullException.ThrowIfNull(data);
            if (data.Length == 0)
                throw new InvalidOperationException("Tablica jest pusta – minimum i maksimum nie istnieją.");
        }

        public static void SameLength(float[] a, float[] b)
        {
            ArgumentNullException.ThrowIfNull(a);
            ArgumentNullException.ThrowIfNull(b);
            if (a.Length != b.Length)
                throw new ArgumentException("Wektory muszą mieć tę samą długość.", nameof(b));
        }

        public static void DestinationFits(byte[] source, byte[] destination)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(destination);
            if (destination.Length < source.Length)
                throw new ArgumentException("Tablica docelowa jest krótsza niż źródłowa.", nameof(destination));
        }
    }
}
