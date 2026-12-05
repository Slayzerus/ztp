```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.22631.6199/23H2/2023Update/SunValley3)
11th Gen Intel Core i5-11400H 2.70GHz (Max: 2.69GHz), 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.401
  [Host]   : .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method  | N        | Mean             | Error             | StdDev         | Ratio         | RatioSD | Gen0   | Allocated | Alloc Ratio |
|-------- |--------- |-----------------:|------------------:|---------------:|--------------:|--------:|-------:|----------:|------------:|
| **Linq**    | **1000**     |      **3,534.73 ns** |        **191.358 ns** |      **10.489 ns** |  **4.07x slower** |   **0.01x** | **0.0229** |     **160 B** |          **NA** |
| Scalar  | 1000     |        868.23 ns |         36.957 ns |       2.026 ns |      baseline |         |      - |         - |          NA |
| VectorT | 1000     |         84.40 ns |          0.912 ns |       0.050 ns | 10.29x faster |   0.02x |      - |         - |          NA |
| Avx2    | 1000     |         84.97 ns |          3.790 ns |       0.208 ns | 10.22x faster |   0.03x |      - |         - |          NA |
| Avx512  | 1000     |         46.60 ns |         11.006 ns |       0.603 ns | 18.63x faster |   0.21x |      - |         - |          NA |
|         |          |                  |                   |                |               |         |        |           |             |
| **Linq**    | **100000**   |    **351,306.92 ns** |     **12,787.400 ns** |     **700.921 ns** |  **3.91x slower** |   **0.01x** |      **-** |     **160 B** |          **NA** |
| Scalar  | 100000   |     89,824.55 ns |      3,666.398 ns |     200.968 ns |      baseline |         |      - |         - |          NA |
| VectorT | 100000   |     11,813.68 ns |      1,168.290 ns |      64.038 ns |  7.60x faster |   0.04x |      - |         - |          NA |
| Avx2    | 100000   |     11,588.38 ns |      3,051.993 ns |     167.290 ns |  7.75x faster |   0.10x |      - |         - |          NA |
| Avx512  | 100000   |      8,733.00 ns |         75.169 ns |       4.120 ns | 10.29x faster |   0.02x |      - |         - |          NA |
|         |          |                  |                   |                |               |         |        |           |             |
| **Linq**    | **10000000** | **40,426,648.72 ns** | **16,581,139.771 ns** | **908,868.225 ns** |  **3.88x slower** |   **0.12x** |      **-** |     **160 B** |          **NA** |
| Scalar  | 10000000 | 10,432,595.83 ns |  5,005,423.087 ns | 274,364.131 ns |      baseline |         |      - |         - |          NA |
| VectorT | 10000000 |  3,326,505.08 ns |  1,295,099.742 ns |  70,988.787 ns |  3.14x faster |   0.09x |      - |         - |          NA |
| Avx2    | 10000000 |  3,357,346.35 ns |  1,961,954.982 ns | 107,541.373 ns |  3.11x faster |   0.11x |      - |         - |          NA |
| Avx512  | 10000000 |  3,639,389.19 ns |  1,022,342.867 ns |  56,038.063 ns |  2.87x faster |   0.08x |      - |         - |          NA |
