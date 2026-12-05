using ZTP_Lab1.Imaging;

namespace ZTP_Lab1.Services
{
    public sealed record HistoryEntry(DateTime Timestamp, string Operation, string Implementation, PixelBuffer Image, ImageStatistics? Statistics);

    /// <summary>
    /// SCENARIUSZ WYCIEKU #1 – nieograniczony cache w polu statycznym.
    ///
    /// Każdy wpis trzyma pełny obraz (byte[] na LOH). Pole statyczne jest korzeniem GC, więc nic z tej listy
    /// nie zostanie zwolnione, dopóki ktoś jej nie wyczyści – pamięć rośnie z każdą operacją.
    /// W dotMemory: porównaj dwa snapshoty → przyrost byte[] / PixelBuffer, a ścieżka do korzenia (Key Retention Paths)
    /// prowadzi przez List&lt;HistoryEntry&gt; do statycznego pola ProcessingHistory.s_entries.
    /// </summary>
    public static class ProcessingHistory
    {
        private static readonly List<HistoryEntry> s_entries = [];

        public static IReadOnlyList<HistoryEntry> Entries => s_entries;

        public static int Count => s_entries.Count;

        public static long TotalBytes => s_entries.Sum(e => e.Image.SizeInBytes);

        public static void Add(HistoryEntry entry) => s_entries.Add(entry);

        public static void Clear() => s_entries.Clear();
    }
}
