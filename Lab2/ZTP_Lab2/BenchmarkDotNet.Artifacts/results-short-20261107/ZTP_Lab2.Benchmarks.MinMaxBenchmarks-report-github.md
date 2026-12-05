```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.22631.6199/23H2/2023Update/SunValley3)
11th Gen Intel Core i5-11400H 2.70GHz (Max: 2.69GHz), 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.401
  [Host]   : .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4
  ShortRun : .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method  | N        | Mean            | Error            | StdDev        | Ratio         | RatioSD | Allocated | Alloc Ratio |
|-------- |--------- |----------------:|-----------------:|--------------:|--------------:|--------:|----------:|------------:|
| **Linq**    | **1000**     |        **95.37 ns** |        **19.616 ns** |      **1.075 ns** |  **4.32x faster** |   **0.08x** |         **-** |          **NA** |
| Scalar  | 1000     |       412.28 ns |       140.887 ns |      7.722 ns |      baseline |         |         - |          NA |
| VectorT | 1000     |        68.10 ns |         4.102 ns |      0.225 ns |  6.05x faster |   0.10x |         - |          NA |
| Avx2    | 1000     |        62.67 ns |         3.457 ns |      0.189 ns |  6.58x faster |   0.11x |         - |          NA |
| Avx512  | 1000     |        35.01 ns |         4.670 ns |      0.256 ns | 11.78x faster |   0.20x |         - |          NA |
|         |          |                 |                  |               |               |         |           |             |
| **Linq**    | **100000**   |     **8,769.33 ns** |       **105.002 ns** |      **5.756 ns** |  **3.92x faster** |   **0.07x** |         **-** |          **NA** |
| Scalar  | 100000   |    34,416.14 ns |    13,000.709 ns |    712.613 ns |      baseline |         |         - |          NA |
| VectorT | 100000   |     5,583.92 ns |       138.197 ns |      7.575 ns |  6.16x faster |   0.11x |         - |          NA |
| Avx2    | 100000   |     5,602.68 ns |        55.713 ns |      3.054 ns |  6.14x faster |   0.11x |         - |          NA |
| Avx512  | 100000   |     4,386.00 ns |        54.478 ns |      2.986 ns |  7.85x faster |   0.14x |         - |          NA |
|         |          |                 |                  |               |               |         |           |             |
| **Linq**    | **10000000** | **3,675,766.41 ns** | **1,416,207.513 ns** | **77,627.113 ns** |  **1.15x faster** |   **0.02x** |         **-** |          **NA** |
| Scalar  | 10000000 | 4,233,780.86 ns |   156,260.834 ns |  8,565.184 ns |      baseline |         |         - |          NA |
| VectorT | 10000000 | 1,808,277.44 ns |   520,796.336 ns | 28,546.605 ns |  2.34x faster |   0.03x |         - |          NA |
| Avx2    | 10000000 | 1,819,566.02 ns |   126,626.854 ns |  6,940.845 ns |  2.33x faster |   0.01x |         - |          NA |
| Avx512  | 10000000 | 1,860,188.28 ns |   389,941.698 ns | 21,374.020 ns |  2.28x faster |   0.02x |         - |          NA |
