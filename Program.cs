using System;
using System.Diagnostics;

const int Iterations = 50_000_000;

// Warmup and run benchmark for both methods
void RunBenchmark()
{
    Console.WriteLine($"Iterations: {Iterations:N0}\n");

    // Warmup
    for (int i = 0; i < 3; i++)
    {
        var w = Measure(MathUtils.SquareAggressiveInlining, 1000);
        var w2 = Measure(MathUtils.SquareNoInlining, 1000);
    }

    var sw1 = Measure(MathUtils.SquareAggressiveInlining, Iterations);
    Console.WriteLine($"AggressiveInlining -> Elapsed: {sw1.TotalMilliseconds} ms, Result sample: {sw1.Result}");

    var sw2 = Measure(MathUtils.SquareNoInlining, Iterations);
    Console.WriteLine($"NoInlining           -> Elapsed: {sw2.TotalMilliseconds} ms, Result sample: {sw2.Result}");
}

(TimeSpan TotalMilliseconds, long Result) Measure(Func<int,int> func, int iterations)
{
    GC.Collect();
    GC.WaitForPendingFinalizers();
    GC.Collect();

    var sw = Stopwatch.StartNew();
    long acc = 0;
    for (int i = 1; i <= iterations; i++)
    {
        acc += func(i);
    }
    sw.Stop();
    return (sw.Elapsed, acc);
}

RunBenchmark();
