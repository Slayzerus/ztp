```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.22631.6199/23H2/2023Update/SunValley3)
11th Gen Intel Core i5-11400H 2.70GHz (Max: 2.69GHz), 1 CPU, 12 logical and 6 physical cores
.NET SDK 10.0.401
  [Host]  : .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4
  BezSIMD : .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT
  SIMD128 : .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4
  SIMD256 : .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4
  SIMD512 : .NET 10.0.12 (10.0.12, 10.0.1226.42308), X64 RyuJIT x86-64-v4


```
| Method                | Job     | EnvironmentVariables          | Vector‹int›.Count | Categories     | N      | Mean       | Error      | StdDev     | Median     | Ratio           | RatioSD | Allocated | Alloc Ratio |
|---------------------- |-------- |------------------------------ |------------------ |--------------- |------- |-----------:|-----------:|-----------:|-----------:|----------------:|--------:|----------:|------------:|
| ScalarAddSaturate     | BezSIMD | DOTNET_EnableHWIntrinsic=0    | 4 (emulacja)      | AddSaturate    | 100000 | 451.222 μs |  8.9753 μs | 13.7062 μs | 447.752 μs |        baseline |         |         - |          NA |
| VectorTAddSaturate    | BezSIMD | DOTNET_EnableHWIntrinsic=0    | 4 (emulacja)      | AddSaturate    | 100000 | 531.320 μs | 10.4256 μs | 12.8036 μs | 531.295 μs |    1.18x slower |   0.04x |         - |          NA |
|                       |         |                               |                   |                |        |            |            |            |            |                 |         |           |             |
| ScalarAddSaturate     | SIMD128 | DOTNET_MaxVectorTBitWidth=128 | 4                 | AddSaturate    | 100000 | 457.283 μs |  9.0729 μs | 22.4259 μs | 448.837 μs |        baseline |         |         - |          NA |
| VectorTAddSaturate    | SIMD128 | DOTNET_MaxVectorTBitWidth=128 | 4                 | AddSaturate    | 100000 |   4.741 μs |  0.0431 μs |  0.0360 μs |   4.747 μs |   96.45x faster |   4.75x |         - |          NA |
|                       |         |                               |                   |                |        |            |            |            |            |                 |         |           |             |
| ScalarAddSaturate     | SIMD256 | DOTNET_MaxVectorTBitWidth=256 | 8                 | AddSaturate    | 100000 | 430.611 μs |  6.6382 μs |  6.2094 μs | 431.032 μs |        baseline |         |         - |          NA |
| VectorTAddSaturate    | SIMD256 | DOTNET_MaxVectorTBitWidth=256 | 8                 | AddSaturate    | 100000 |   2.633 μs |  0.0517 μs |  0.0653 μs |   2.643 μs | 163.639x faster |   4.62x |         - |          NA |
|                       |         |                               |                   |                |        |            |            |            |            |                 |         |           |             |
| ScalarAddSaturate     | SIMD512 | DOTNET_MaxVectorTBitWidth=512 | 16                | AddSaturate    | 100000 | 442.744 μs |  6.0381 μs |  5.6481 μs | 444.809 μs |        baseline |         |         - |          NA |
| VectorTAddSaturate    | SIMD512 | DOTNET_MaxVectorTBitWidth=512 | 16                | AddSaturate    | 100000 |   2.866 μs |  0.0324 μs |  0.0287 μs |   2.869 μs | 154.504x faster |   2.43x |         - |          NA |
|                       |         |                               |                   |                |        |            |            |            |            |                 |         |           |             |
| ScalarSum             | BezSIMD | DOTNET_EnableHWIntrinsic=0    | 4 (emulacja)      | Sum            | 100000 |  47.269 μs |  0.4993 μs |  0.4671 μs |  47.337 μs |        baseline |         |         - |          NA |
| VectorTSum            | BezSIMD | DOTNET_EnableHWIntrinsic=0    | 4 (emulacja)      | Sum            | 100000 | 244.208 μs |  4.4901 μs |  4.2001 μs | 244.585 μs |    5.17x slower |   0.10x |         - |          NA |
|                       |         |                               |                   |                |        |            |            |            |            |                 |         |           |             |
| ScalarSum             | SIMD128 | DOTNET_MaxVectorTBitWidth=128 | 4                 | Sum            | 100000 |  38.342 μs |  1.4980 μs |  4.4169 μs |  37.526 μs |        baseline |         |         - |          NA |
| VectorTSum            | SIMD128 | DOTNET_MaxVectorTBitWidth=128 | 4                 | Sum            | 100000 |  11.817 μs |  0.2330 μs |  0.5446 μs |  11.842 μs |    3.25x faster |   0.40x |         - |          NA |
|                       |         |                               |                   |                |        |            |            |            |            |                 |         |           |             |
| ScalarSum             | SIMD256 | DOTNET_MaxVectorTBitWidth=256 | 8                 | Sum            | 100000 |  34.066 μs |  0.6814 μs |  1.4667 μs |  33.564 μs |        baseline |         |         - |          NA |
| VectorTSum            | SIMD256 | DOTNET_MaxVectorTBitWidth=256 | 8                 | Sum            | 100000 |   5.655 μs |  0.1125 μs |  0.2446 μs |   5.571 μs |    6.03x faster |   0.36x |         - |          NA |
|                       |         |                               |                   |                |        |            |            |            |            |                 |         |           |             |
| ScalarSum             | SIMD512 | DOTNET_MaxVectorTBitWidth=512 | 16                | Sum            | 100000 |  34.565 μs |  0.6880 μs |  1.6747 μs |  34.378 μs |        baseline |         |         - |          NA |
| VectorTSum            | SIMD512 | DOTNET_MaxVectorTBitWidth=512 | 16                | Sum            | 100000 |   5.267 μs |  0.1052 μs |  0.2734 μs |   5.216 μs |    6.58x faster |   0.46x |         - |          NA |
|                       |         |                               |                   |                |        |            |            |            |            |                 |         |           |             |
| ScalarSumGreaterThan  | BezSIMD | DOTNET_EnableHWIntrinsic=0    | 4 (emulacja)      | SumGreaterThan | 100000 |  64.776 μs |  1.2778 μs |  3.3885 μs |  64.051 μs |        baseline |         |         - |          NA |
| VectorTSumGreaterThan | BezSIMD | DOTNET_EnableHWIntrinsic=0    | 4 (emulacja)      | SumGreaterThan | 100000 | 510.061 μs | 10.1898 μs | 28.5734 μs | 501.127 μs |    7.89x slower |   0.59x |         - |          NA |
|                       |         |                               |                   |                |        |            |            |            |            |                 |         |           |             |
| ScalarSumGreaterThan  | SIMD128 | DOTNET_MaxVectorTBitWidth=128 | 4                 | SumGreaterThan | 100000 |  64.278 μs |  1.2766 μs |  3.2262 μs |  63.207 μs |        baseline |         |         - |          NA |
| VectorTSumGreaterThan | SIMD128 | DOTNET_MaxVectorTBitWidth=128 | 4                 | SumGreaterThan | 100000 |  15.471 μs |  0.3082 μs |  0.4008 μs |  15.298 μs |    4.16x faster |   0.23x |         - |          NA |
|                       |         |                               |                   |                |        |            |            |            |            |                 |         |           |             |
| ScalarSumGreaterThan  | SIMD256 | DOTNET_MaxVectorTBitWidth=256 | 8                 | SumGreaterThan | 100000 |  61.261 μs |  0.3404 μs |  0.3184 μs |  61.165 μs |        baseline |         |         - |          NA |
| VectorTSumGreaterThan | SIMD256 | DOTNET_MaxVectorTBitWidth=256 | 8                 | SumGreaterThan | 100000 |   9.991 μs |  0.0750 μs |  0.0585 μs |   9.985 μs |    6.13x faster |   0.05x |         - |          NA |
|                       |         |                               |                   |                |        |            |            |            |            |                 |         |           |             |
| ScalarSumGreaterThan  | SIMD512 | DOTNET_MaxVectorTBitWidth=512 | 16                | SumGreaterThan | 100000 |  61.548 μs |  0.6200 μs |  0.5496 μs |  61.397 μs |        baseline |         |         - |          NA |
| VectorTSumGreaterThan | SIMD512 | DOTNET_MaxVectorTBitWidth=512 | 16                | SumGreaterThan | 100000 |   5.021 μs |  0.0356 μs |  0.0333 μs |   5.007 μs |   12.26x faster |   0.13x |         - |          NA |
