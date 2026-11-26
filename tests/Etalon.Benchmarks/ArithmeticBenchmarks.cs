using BenchmarkDotNet.Attributes;
using Etalon.Quantities;

namespace Etalon.Benchmarks;

/// <summary>Arithmetic within one quantity: sums, scaling, ratios, powers and comparison.</summary>
public class ArithmeticBenchmarks
{
    private double[] _a = [];
    private double[] _b = [];
    private Voltage[] _first = [];
    private Voltage[] _second = [];
    private Length[] _lengths = [];
    private Area[] _areas = [];

    [GlobalSetup]
    public void Setup()
    {
        _a = Readings.Between(1, 100, seed: 1);
        _b = Readings.Between(1, 100, seed: 2);
        _first = _a.Select(Voltage.FromVolts).ToArray();
        _second = _b.Select(Voltage.FromVolts).ToArray();
        _lengths = _a.Select(Length.FromMeters).ToArray();
        _areas = _a.Select(Area.FromSquareMeters).ToArray();
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Sum")]
    public double DoubleSum()
    {
        var total = 0.0;
        for (var i = 0; i < _a.Length; i++) total += _a[i] + _b[i];
        return total;
    }

    [Benchmark, BenchmarkCategory("Sum")]
    public double Sum()
    {
        var total = 0.0;
        for (var i = 0; i < _first.Length; i++) total += (_first[i] + _second[i]).Value;
        return total;
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Scaling")]
    public double DoubleScaling()
    {
        var total = 0.0;
        for (var i = 0; i < _a.Length; i++) total += _a[i] * 2.5;
        return total;
    }

    [Benchmark, BenchmarkCategory("Scaling")]
    public double Scaling()
    {
        var total = 0.0;
        for (var i = 0; i < _first.Length; i++) total += (_first[i] * 2.5).Value;
        return total;
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Ratio")]
    public double DoubleRatio()
    {
        var total = 0.0;
        for (var i = 0; i < _a.Length; i++) total += _a[i] / _b[i];
        return total;
    }

    [Benchmark, BenchmarkCategory("Ratio")]
    public double Ratio()
    {
        var total = 0.0;
        for (var i = 0; i < _first.Length; i++) total += _first[i] / _second[i];
        return total;
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Square")]
    public double DoubleSquare()
    {
        var total = 0.0;
        for (var i = 0; i < _a.Length; i++) total += _a[i] * _a[i];
        return total;
    }

    [Benchmark, BenchmarkCategory("Square")]
    public double Square()
    {
        var total = 0.0;
        for (var i = 0; i < _lengths.Length; i++) total += _lengths[i].Pow2().Value;
        return total;
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Square root")]
    public double DoubleSquareRoot()
    {
        var total = 0.0;
        for (var i = 0; i < _a.Length; i++) total += Math.Sqrt(_a[i]);
        return total;
    }

    [Benchmark, BenchmarkCategory("Square root")]
    public double SquareRoot()
    {
        var total = 0.0;
        for (var i = 0; i < _areas.Length; i++) total += _areas[i].Sqrt().Value;
        return total;
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Comparison")]
    public int DoubleComparison()
    {
        var total = 0;
        for (var i = 0; i < _a.Length; i++) total += _a[i].CompareTo(_b[i]);
        return total;
    }

    [Benchmark, BenchmarkCategory("Comparison")]
    public int Comparison()
    {
        var total = 0;
        for (var i = 0; i < _first.Length; i++) total += _first[i].CompareTo(_second[i]);
        return total;
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Minimum")]
    public double DoubleMinimum()
    {
        var total = 0.0;
        for (var i = 0; i < _a.Length; i++) total += Math.Min(_a[i], _b[i]);
        return total;
    }

    [Benchmark, BenchmarkCategory("Minimum")]
    public double Minimum()
    {
        var total = 0.0;
        for (var i = 0; i < _first.Length; i++) total += Voltage.Min(_first[i], _second[i]).Value;
        return total;
    }
}
