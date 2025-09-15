# MethodImpl Sample

This sample demonstrates the use of `MethodImpl(MethodImplOptions.AggressiveInlining)` vs
`MethodImpl(MethodImplOptions.NoInlining)` in a simple benchmark.

## How to run

1. Install .NET SDK (recommended .NET 7.0 or later).
2. From the project folder run:
   ```
   dotnet run -c Release
   ```
3. Observe timings for AggressiveInlining vs NoInlining.

## Notes
- JIT makes the final decision about inlining, but the attribute influences the JIT.
- For real microbenchmarks prefer `BenchmarkDotNet`. This sample uses `Stopwatch` for simplicity.
