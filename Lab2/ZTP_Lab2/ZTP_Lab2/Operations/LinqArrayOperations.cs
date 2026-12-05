namespace ZTP_Lab2.Operations
{
    /// <summary>
    /// Implementacja "naiwna": wszystko przez LINQ, tak jak często pisze się kod "na szybko".
    ///
    /// LINQ nie zawsze jest wolny: Enumerable.Sum, Min i Max dla int[] od .NET 8 wewnętrznie korzystają z Vector&lt;T&gt;,
    /// więc proste redukcje bywają zaskakująco szybkie. Wersje z lambdą (Where, Zip, Select) płacą za wywołanie delegata
    /// na każdy element, za enumeratory, domknięcia i – przy ToArray – za nową tablicę.
    ///
    /// Czego szukać w wynikach BenchmarkDotNet: Sum i MinMax blisko wersji SIMD; DotProduct, SumGreaterThan i AddSaturate
    /// wielokrotnie wolniejsze od zwykłej pętli; w kolumnie Allocated – alokacje (w AddSaturate cała tablica wynikowa).
    /// </summary>
    public sealed class LinqArrayOperations : IArrayOperations
    {
        public string Name => "naiwna (LINQ)";

        public bool IsSupported => true;

        public int Sum(int[] data) => data.Sum();

        public (int Min, int Max) MinMax(int[] data)
        {
            ArrayGuard.NotEmpty(data);
            // Dwa osobne przejścia po tablicy.
            return (data.Min(), data.Max());
        }

        public float DotProduct(float[] a, float[] b)
        {
            ArrayGuard.SameLength(a, b);
            return a.Zip(b, (x, y) => x * y).Sum();
        }

        public int SumGreaterThan(int[] data, int threshold) => data.Where(v => v > threshold).Sum();

        public void AddSaturate(byte[] source, byte value, byte[] destination)
        {
            ArrayGuard.DestinationFits(source, destination);
            byte[] result = source.Select(b => (byte)Math.Min(b + value, byte.MaxValue)).ToArray();
            result.CopyTo(destination, 0);
        }
    }
}
