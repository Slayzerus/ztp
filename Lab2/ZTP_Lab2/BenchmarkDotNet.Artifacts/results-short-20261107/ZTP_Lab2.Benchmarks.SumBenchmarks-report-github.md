```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.22631.6199/23H2/2023Update/SunValley3)
11th Gen Intel Core i5-11400H 2.70GHz (Max: 2.69GHz), 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.401
  [Host]   : .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method          | N        | Mean            | Error            | StdDev        | Ratio        | RatioSD | Code Size | Allocated | Alloc Ratio |
|---------------- |--------- |----------------:|-----------------:|--------------:|-------------:|--------:|----------:|----------:|------------:|
| **Linq**            | **1000**     |        **66.63 ns** |        **16.961 ns** |      **0.930 ns** | **4.60x faster** |   **0.06x** |     **852 B** |         **-** |          **NA** |
| Scalar          | 1000     |       306.63 ns |        11.662 ns |      0.639 ns |     baseline |         |      30 B |         - |          NA |
| VectorT         | 1000     |        56.26 ns |        12.497 ns |      0.685 ns | 5.45x faster |   0.06x |     115 B |         - |          NA |
| VectorTUnrolled | 1000     |        37.46 ns |         8.771 ns |      0.481 ns | 8.19x faster |   0.09x |     203 B |         - |          NA |
| Avx2            | 1000     |        51.84 ns |         0.542 ns |      0.030 ns | 5.92x faster |   0.01x |     115 B |         - |          NA |
| Avx512          | 1000     |        33.84 ns |         0.592 ns |      0.032 ns | 9.06x faster |   0.02x |     168 B |         - |          NA |
|                 |          |                 |                  |               |              |         |           |           |             |
| **Linq**            | **100000**   |     **6,159.50 ns** |     **2,696.481 ns** |    **147.803 ns** | **4.86x faster** |   **0.10x** |     **843 B** |         **-** |          **NA** |
| Scalar          | 100000   |    29,946.80 ns |       560.249 ns |     30.709 ns |     baseline |         |      30 B |         - |          NA |
| VectorT         | 100000   |     5,181.58 ns |       529.219 ns |     29.008 ns | 5.78x faster |   0.03x |     136 B |         - |          NA |
| VectorTUnrolled | 100000   |     3,359.56 ns |       535.701 ns |     29.364 ns | 8.91x faster |   0.07x |     239 B |         - |          NA |
| Avx2            | 100000   |     5,050.68 ns |       469.302 ns |     25.724 ns | 5.93x faster |   0.03x |     136 B |         - |          NA |
| Avx512          | 100000   |     4,477.12 ns |       363.838 ns |     19.943 ns | 6.69x faster |   0.03x |     160 B |         - |          NA |
|                 |          |                 |                  |               |              |         |           |           |             |
| **Linq**            | **10000000** | **2,219,317.84 ns** |   **387,029.275 ns** | **21,214.381 ns** | **1.71x faster** |   **0.03x** |     **835 B** |         **-** |          **NA** |
| Scalar          | 10000000 | 3,788,776.17 ns | 1,198,819.805 ns | 65,711.359 ns |     baseline |         |      30 B |         - |          NA |
| VectorT         | 10000000 | 1,647,621.16 ns |   174,851.638 ns |  9,584.208 ns | 2.30x faster |   0.04x |     136 B |         - |          NA |
| VectorTUnrolled | 10000000 | 1,602,301.30 ns |   339,137.241 ns | 18,589.257 ns | 2.36x faster |   0.04x |     232 B |         - |          NA |
| Avx2            | 10000000 | 1,756,069.66 ns |   328,217.109 ns | 17,990.687 ns | 2.16x faster |   0.04x |     136 B |         - |          NA |
| Avx512          | 10000000 | 1,769,490.49 ns |    94,050.149 ns |  5,155.206 ns | 2.14x faster |   0.03x |     168 B |         - |          NA |
