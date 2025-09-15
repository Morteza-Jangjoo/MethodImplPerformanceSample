using System.Runtime.CompilerServices;

public static class MathUtils
{
    // Small method marked AggressiveInlining
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int SquareAggressiveInlining(int v) => v * v;

    // Same implementation but forbid inlining
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int SquareNoInlining(int v)
    {
        return v * v;
    }
}
