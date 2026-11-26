namespace Etalon.Benchmarks;

/// <summary>
/// The numbers the benchmarks run over. One operation on a quantity takes less than a nanosecond, which cannot be
/// timed, so each benchmark does it over this many readings.
/// </summary>
internal static class Readings
{
    public const int Count = 1000;

    public static double[] Between(double low, double high, int seed)
    {
        var random = new Random(seed);
        return Enumerable.Range(0, Count).Select(_ => low + random.NextDouble() * (high - low)).ToArray();
    }
}
