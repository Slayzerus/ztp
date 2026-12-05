using System.Runtime;
Console.WriteLine($"Server={GCSettings.IsServerGC} LOHThreshold(appctx)={AppContext.GetData("GCLOHThreshold")} env={Environment.GetEnvironmentVariable("DOTNET_GCLOHThreshold")}");
foreach (int size in new[] { 84_000, 90_000, 1_000_000, 3_686_400, 4_000_000, 4_194_304, 8_294_400, 16_000_000, 33_000_000 })
{
    var a = new byte[size];
    Console.WriteLine($"  byte[{size,11:N0}] -> generacja {GC.GetGeneration(a)} {(GC.GetGeneration(a) == 2 ? "(LOH)" : "(SOH)")}");
}
