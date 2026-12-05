namespace ZTP_Lab2.Operations
{
    /// <summary>
    /// Wspólne instancje implementacji. Pola mają typ konkretnej klasy <c>sealed</c>, a nie interfejsu, więc w benchmarkach
    /// JIT wywołuje metody bezpośrednio (bez wywołania wirtualnego) – mierzymy algorytm, a nie mechanizm wywołania.
    /// </summary>
    public static class Implementations
    {
        public static readonly LinqArrayOperations Linq = new();

        public static readonly ScalarArrayOperations Scalar = new();

        public static readonly VectorTArrayOperations VectorT = new();

        public static readonly Avx2ArrayOperations Avx2 = new();

        public static readonly Avx512ArrayOperations Avx512 = new();

        public static IReadOnlyList<IArrayOperations> All { get; } = [Linq, Scalar, VectorT, Avx2, Avx512];
    }
}
