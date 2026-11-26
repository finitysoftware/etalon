using System.Globalization;

namespace Etalon.Comparison.Tests;

/// <summary>How far a double is from the value it should hold.</summary>
public static class Precision
{
    /// <summary>The double nearest to a decimal value written out to as many digits as it has.</summary>
    public static double Exact(string value) => double.Parse(value, NumberStyles.Float, CultureInfo.InvariantCulture);

    /// <summary>
    /// The number of doubles between the two, of the same sign: 0 is the best a double can do, 1 is the last bit.
    /// </summary>
    public static long UlpsBetween(double actual, double expected) =>
        Math.Abs(BitConverter.DoubleToInt64Bits(actual) - BitConverter.DoubleToInt64Bits(expected));

    public static double RelativeError(double actual, double expected) => Math.Abs(actual - expected) / Math.Abs(expected);
}
