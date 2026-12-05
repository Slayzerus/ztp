```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.22631.6199/23H2/2023Update/SunValley3)
11th Gen Intel Core i5-11400H 2.70GHz (Max: 2.69GHz), 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.401
  [Host]     : .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4
  DefaultJob : .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4


```
| Method           | Order  | N       | Mean       | Error    | StdDev    | Ratio         | RatioSD | Allocated | Alloc Ratio |
|----------------- |------- |-------- |-----------:|---------:|----------:|--------------:|--------:|----------:|------------:|
| **Linq**             | **Random** | **1000000** | **5,473.1 μs** | **73.29 μs** |  **57.22 μs** |  **1.46x slower** |   **0.05x** |     **136 B** |          **NA** |
| ScalarIf         | Random | 1000000 | 3,741.9 μs | 74.49 μs | 126.49 μs |      baseline |         |         - |          NA |
| ScalarBranchless | Random | 1000000 |   656.5 μs | 10.21 μs |   9.55 μs |  5.70x faster |   0.21x |         - |          NA |
| VectorT          | Random | 1000000 |   104.5 μs |  1.14 μs |   1.07 μs | 35.82x faster |   1.25x |         - |          NA |
| Avx2             | Random | 1000000 |   104.1 μs |  1.14 μs |   0.95 μs | 35.96x faster |   1.24x |         - |          NA |
|                  |        |         |            |          |           |               |         |           |             |
| **Linq**             | **Sorted** | **1000000** | **1,144.0 μs** | **14.45 μs** |  **13.52 μs** |  **3.22x slower** |   **0.09x** |     **136 B** |          **NA** |
| ScalarIf         | Sorted | 1000000 |   355.2 μs |  7.04 μs |   9.16 μs |      baseline |         |         - |          NA |
| ScalarBranchless | Sorted | 1000000 |   664.5 μs | 12.66 μs |  14.07 μs |  1.87x slower |   0.06x |         - |          NA |
| VectorT          | Sorted | 1000000 |   103.7 μs |  1.00 μs |   0.93 μs |  3.43x faster |   0.09x |         - |          NA |
| Avx2             | Sorted | 1000000 |   106.7 μs |  2.06 μs |   1.83 μs |  3.33x faster |   0.10x |         - |          NA |
