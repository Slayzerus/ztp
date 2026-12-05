```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.22631.6199/23H2/2023Update/SunValley3)
11th Gen Intel Core i5-11400H 2.70GHz (Max: 2.69GHz), 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.401
  [Host]   : .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method           | Order  | N       | Mean        | Error        | StdDev     | Ratio         | RatioSD | Allocated | Alloc Ratio |
|----------------- |------- |-------- |------------:|-------------:|-----------:|--------------:|--------:|----------:|------------:|
| **Linq**             | **Random** | **1000000** | **4,932.76 μs** | **1,994.788 μs** | **109.341 μs** |  **1.53x slower** |   **0.03x** |     **136 B** |          **NA** |
| ScalarIf         | Random | 1000000 | 3,226.54 μs |   474.136 μs |  25.989 μs |      baseline |         |         - |          NA |
| ScalarBranchless | Random | 1000000 |   560.51 μs |    35.738 μs |   1.959 μs |  5.76x faster |   0.04x |         - |          NA |
| VectorT          | Random | 1000000 |    94.02 μs |    32.304 μs |   1.771 μs | 34.33x faster |   0.61x |         - |          NA |
| Avx2             | Random | 1000000 |    87.31 μs |     4.742 μs |   0.260 μs | 36.95x faster |   0.27x |         - |          NA |
|                  |        |         |             |              |            |               |         |           |             |
| **Linq**             | **Sorted** | **1000000** | **1,017.75 μs** |   **361.983 μs** |  **19.842 μs** |  **3.48x slower** |   **0.06x** |     **136 B** |          **NA** |
| ScalarIf         | Sorted | 1000000 |   292.74 μs |    11.508 μs |   0.631 μs |      baseline |         |         - |          NA |
| ScalarBranchless | Sorted | 1000000 |   566.43 μs |    45.791 μs |   2.510 μs |  1.93x slower |   0.01x |         - |          NA |
| VectorT          | Sorted | 1000000 |    88.36 μs |     1.806 μs |   0.099 μs |  3.31x faster |   0.01x |         - |          NA |
| Avx2             | Sorted | 1000000 |    86.99 μs |    10.786 μs |   0.591 μs |  3.37x faster |   0.02x |         - |          NA |
