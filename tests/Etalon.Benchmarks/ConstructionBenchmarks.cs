using BenchmarkDotNet.Attributes;
using Etalon.Quantities;

namespace Etalon.Benchmarks;

/// <summary>Making a quantity from a number in a unit, and reading it back in one.</summary>
public class ConstructionBenchmarks
{
    private double[] _numbers = [];
    private Voltage[] _voltages = [];

    [GlobalSetup]
    public void Setup()
    {
        _numbers = Readings.Between(1, 100, seed: 1);
        _voltages = _numbers.Select(Voltage.FromVolts).ToArray();
    }

    [Benchmark(Baseline = true), BenchmarkCategory("From the SI unit")]
    public double Doubles()
    {
        var sum = 0.0;
        foreach (var number in _numbers) sum += number;
        return sum;
    }

    [Benchmark, BenchmarkCategory("From the SI unit")]
    public double FromVolts()
    {
        var sum = 0.0;
        foreach (var number in _numbers) sum += Voltage.FromVolts(number).Value;
        return sum;
    }

    [Benchmark(Baseline = true), BenchmarkCategory("From a prefixed unit")]
    public double DoublesOverAThousand()
    {
        var sum = 0.0;
        foreach (var number in _numbers) sum += number / 1000;
        return sum;
    }

    [Benchmark, BenchmarkCategory("From a prefixed unit")]
    public double FromMillivolts()
    {
        var sum = 0.0;
        foreach (var number in _numbers) sum += Voltage.FromMillivolts(number).Value;
        return sum;
    }

    [Benchmark(Baseline = true), BenchmarkCategory("To a prefixed unit")]
    public double DoublesTimesAThousand()
    {
        var sum = 0.0;
        foreach (var number in _numbers) sum += number * 1000;
        return sum;
    }

    [Benchmark, BenchmarkCategory("To a prefixed unit")]
    public double Millivolts()
    {
        var sum = 0.0;
        foreach (var voltage in _voltages) sum += voltage.Millivolts;
        return sum;
    }
}
