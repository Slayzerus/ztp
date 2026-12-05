namespace ZTP_Lab1.Pomiary
{
    /// <summary>Komplet wyników zapisywany do JSON – z niego generowane są tabele i wykresy w sprawozdaniu.</summary>
    public sealed record Lab1Results(
        EnvironmentInfo Environment,
        IReadOnlyList<OperationResult> Operations,
        IReadOnlyList<TimelineSeries> Timelines,
        IReadOnlyList<LeakSeries> HistoryLeak,
        IReadOnlyList<EventLeakSeries> EventLeak,
        IReadOnlyList<GcModeResult> GcModes);

    public sealed record EnvironmentInfo(
        string Runtime,
        string Os,
        int LogicalProcessors,
        long TotalAvailableMemoryBytes,
        bool IsServerGc,
        string Timestamp);

    /// <summary>Jedna operacja na obrazie: mediana czasu i alokacji z kilku powtórzeń, średnia liczba GC na wywołanie.</summary>
    public sealed record OperationResult(
        string Implementation,
        string Operation,
        int Width,
        int Height,
        int Repetitions,
        double MedianMs,
        double MinMs,
        long AllocatedBytes,
        double Gen0PerRun,
        double Gen1PerRun,
        double Gen2PerRun);

    /// <summary>Próbki zajętości sterty zarządzanej w czasie – własny odpowiednik osi czasu z dotMemory.</summary>
    public sealed record TimelineSeries(
        string Implementation,
        string Description,
        double DurationMs,
        long AllocatedBytes,
        int Gen0,
        int Gen1,
        int Gen2,
        double[] TimeMs,
        double[] ManagedMb);

    /// <summary>Scenariusz wycieku #1: pamięć po pełnym GC po każdej iteracji pipeline'u.</summary>
    public sealed record LeakSeries(
        string Name,
        bool KeepHistory,
        double BaselineMb,
        double[] MemoryAfterGcMb,
        int[] HistoryEntries,
        double AfterClearMb);

    /// <summary>Scenariusz wycieku #2 (model bez UI): żywe „strony” i pamięć po każdym otwarciu i zamknięciu.</summary>
    public sealed record EventLeakSeries(
        string Name,
        bool Leak,
        double BaselineMb,
        int[] AliveInstances,
        int[] Subscribers,
        double[] MemoryAfterGcMb,
        int RefreshesAfterImageChanged);

    /// <summary>Pipeline w procesie potomnym z określoną konfiguracją GC.</summary>
    public sealed record GcModeResult(
        string Mode,
        string Implementation,
        bool IsServerGc,
        string LohThreshold,
        int Iterations,
        double ElapsedMs,
        long AllocatedBytes,
        int Gen0,
        int Gen1,
        int Gen2,
        double GcPauseMs,
        long PeakWorkingSetBytes);
}
