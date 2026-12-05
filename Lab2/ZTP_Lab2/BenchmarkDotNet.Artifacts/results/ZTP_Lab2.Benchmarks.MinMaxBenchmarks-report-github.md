```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.22631.6199/23H2/2023Update/SunValley3)
11th Gen Intel Core i5-11400H 2.70GHz (Max: 2.69GHz), 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.401
  [Host]     : .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4
  DefaultJob : .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4


```
| Method  | N        | Mean            | Error         | StdDev        | Ratio         | RatioSD | Allocated | Alloc Ratio |
|-------- |--------- |----------------:|--------------:|--------------:|--------------:|--------:|----------:|------------:|
| **Linq**    | **1000**     |       **107.37 ns** |      **0.916 ns** |      **1.018 ns** |  **4.06x faster** |   **0.08x** |         **-** |          **NA** |
| Scalar  | 1000     |       435.94 ns |      8.109 ns |      7.585 ns |      baseline |         |         - |          NA |
| VectorT | 1000     |        74.97 ns |      0.667 ns |      0.592 ns |  5.82x faster |   0.11x |         - |          NA |
| Avx2    | 1000     |        72.04 ns |      0.578 ns |      0.541 ns |  6.05x faster |   0.11x |         - |          NA |
| Avx512  | 1000     |        40.15 ns |      0.325 ns |      0.304 ns | 10.86x faster |   0.20x |         - |          NA |
|         |          |                 |               |               |               |         |           |             |
| **Linq**    | **100000**   |    **10,102.30 ns** |    **171.974 ns** |    **160.864 ns** |  **3.70x faster** |   **0.06x** |         **-** |          **NA** |
| Scalar  | 100000   |    37,384.37 ns |    265.904 ns |    222.042 ns |      baseline |         |         - |          NA |
| VectorT | 100000   |     5,872.88 ns |     77.728 ns |     64.906 ns |  6.37x faster |   0.08x |         - |          NA |
| Avx2    | 100000   |     6,310.40 ns |     85.871 ns |     76.123 ns |  5.93x faster |   0.08x |         - |          NA |
| Avx512  | 100000   |     5,049.03 ns |     56.091 ns |     52.468 ns |  7.41x faster |   0.09x |         - |          NA |
|         |          |                 |               |               |               |         |           |             |
| **Linq**    | **10000000** | **4,206,701.56 ns** | **44,991.186 ns** | **42,084.783 ns** |  **1.12x faster** |   **0.01x** |         **-** |          **NA** |
| Scalar  | 10000000 | 4,704,590.44 ns | 22,594.224 ns | 21,134.651 ns |      baseline |         |         - |          NA |
| VectorT | 10000000 | 2,008,818.65 ns |  9,458.264 ns |  8,847.266 ns |  2.34x faster |   0.01x |         - |          NA |
| Avx2    | 10000000 | 2,006,035.99 ns |  8,796.326 ns |  8,228.089 ns |  2.35x faster |   0.01x |         - |          NA |
| Avx512  | 10000000 | 2,101,049.94 ns | 28,049.262 ns | 24,864.940 ns |  2.24x faster |   0.03x |         - |          NA |
