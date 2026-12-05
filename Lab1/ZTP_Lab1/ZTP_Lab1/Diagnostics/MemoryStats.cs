using System.Runtime;

namespace ZTP_Lab1.Diagnostics
{
    public readonly record struct MemorySnapshot(
        long ManagedHeapBytes,
        long LargeObjectHeapBytes,
        long WorkingSetBytes,
        long TotalAllocatedBytes,
        int Gen0Collections,
        int Gen1Collections,
        int Gen2Collections);

    /// <summary>Liczniki GC do porównania z tym, co pokazuje dotMemory.</summary>
    public static class MemoryStats
    {
        public static MemorySnapshot Capture()
        {
            // GenerationInfo: [0] gen0, [1] gen1, [2] gen2, [3] LOH, [4] POH – rozmiary po ostatnim odśmiecaniu.
            var info = GC.GetGCMemoryInfo();
            var generations = info.GenerationInfo;
            long loh = generations.Length > 3 ? generations[3].SizeAfterBytes : 0;

            return new MemorySnapshot(
                GC.GetTotalMemory(forceFullCollection: false),
                loh,
                Environment.WorkingSet,
                GC.GetTotalAllocatedBytes(),
                GC.CollectionCount(0),
                GC.CollectionCount(1),
                GC.CollectionCount(2));
        }

        /// <summary>Pełne odśmiecanie z jednorazową kompaktacją LOH (domyślnie LOH nie jest kompaktowany).</summary>
        public static void ForceFullCollection()
        {
            GCSettings.LargeObjectHeapCompactionMode = GCLargeObjectHeapCompactionMode.CompactOnce;
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
        }

        public static string FormatBytes(long bytes) => bytes switch
        {
            >= 1L << 30 => $"{bytes / (double)(1L << 30):0.00} GB",
            >= 1L << 20 => $"{bytes / (double)(1L << 20):0.0} MB",
            >= 1L << 10 => $"{bytes / (double)(1L << 10):0.0} KB",
            _ => $"{bytes} B",
        };
    }
}
