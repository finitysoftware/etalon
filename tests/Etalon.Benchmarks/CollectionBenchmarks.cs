using BenchmarkDotNet.Attributes;
using Etalon.Quantities;

namespace Etalon.Benchmarks;

/// <summary>Arrays of readings as a program keeps them: a running sum of quantities and a sort.</summary>
public class CollectionBenchmarks
{
    private double[] _numbers = [];
    private Voltage[] _voltages = [];

    [GlobalSetup]
    public void Setup()
    {
        _numbers = Readings.Between(1, 100, seed: 1);
        _voltages = _numbers.Select(Voltage.FromVolts).ToArray();
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Sum of an array")]
    public double DoubleSum()
    {
        var sum = 0.0;
        foreach (var number in _numbers) sum += number;
        return sum;
    }

    [Benchmark, BenchmarkCategory("Sum of an array")]
    public Voltage Sum()
    {
        var sum = Voltage.Zero;
        foreach (var voltage in _voltages) sum += voltage;
        return sum;
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Sort of a copy")]
    public double[] DoubleSort()
    {
        var copy = (double[])_numbers.Clone();
        Array.Sort(copy);
        return copy;
    }

    [Benchmark, BenchmarkCategory("Sort of a copy")]
    public Voltage[] Sort()
    {
        var copy = (Voltage[])_voltages.Clone();
        Array.Sort(copy);
        return copy;
    }
}
