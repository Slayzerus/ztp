using JetBrains.Profiler.Api;

namespace ZTP_Lab1.Diagnostics
{
    /// <summary>
    /// Sterowanie dotMemory z kodu (JetBrains.Profiler.Api). Bez profilera wywołania nic nie robią,
    /// więc aplikacja działa normalnie także poza sesją profilowania.
    /// </summary>
    public static class DotMemory
    {
        public static bool IsAttached
        {
            get
            {
                try
                {
                    return (MemoryProfiler.GetFeatures() & MemoryFeatures.Ready) != 0;
                }
                catch (Exception)
                {
                    // Na platformach bez wsparcia profilera (np. Android) API może nie być dostępne.
                    return false;
                }
            }
        }

        /// <summary>Wykonuje snapshot w bieżącej sesji dotMemory (profiler sam wymusza wcześniej pełne GC).</summary>
        public static void TakeSnapshot(string name) => MemoryProfiler.GetSnapshot(name);
    }
}
