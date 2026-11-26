using BenchmarkDotNet.Attributes;
using Etalon.Quantities;

namespace Etalon.Benchmarks;

/// <summary>
/// The runtime layer against the typed one, which is its baseline here: a PhysicalQuantity resolves the quantity of
/// each result as it runs, and a quantity read through its interface is boxed.
/// </summary>
public class RuntimeBenchmarks
{
    private Voltage[] _voltages = [];
    private Resistance[] _resistances = [];
    private PhysicalQuantity[] _runtimeVoltages = [];
    private PhysicalQuantity[] _runtimeResistances = [];

    [GlobalSetup]
    public void Setup()
    {
        _voltages = Readings.Between(1, 100, seed: 1).Select(Voltage.FromVolts).ToArray();
        _resistances = Readings.Between(1, 100, seed: 2).Select(Resistance.FromOhms).ToArray();
        _runtimeVoltages = _voltages.Select(voltage => (PhysicalQuantity)voltage).ToArray();
        _runtimeResistances = _resistances.Select(resistance => (PhysicalQuantity)resistance).ToArray();
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Sum")]
    public double TypedSum()
    {
        var total = 0.0;
        for (var i = 0; i < _voltages.Length; i++) total += (_voltages[i] + _voltages[i]).Value;
        return total;
    }

    [Benchmark, BenchmarkCategory("Sum")]
    public double RuntimeSum()
    {
        var total = 0.0;
        for (var i = 0; i < _runtimeVoltages.Length; i++) total += (_runtimeVoltages[i] + _runtimeVoltages[i]).Value;
        return total;
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Quotient: I = U/R")]
    public double TypedQuotient()
    {
        var total = 0.0;
        for (var i = 0; i < _voltages.Length; i++) total += (_voltages[i] / _resistances[i]).Value;
        return total;
    }

    [Benchmark, BenchmarkCategory("Quotient: I = U/R")]
    public double RuntimeQuotient()
    {
        var total = 0.0;
        for (var i = 0; i < _runtimeVoltages.Length; i++) total += (_runtimeVoltages[i] / _runtimeResistances[i]).Value;
        return total;
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Reading the value")]
    public double TypedValue()
    {
        var total = 0.0;
        foreach (var voltage in _voltages) total += voltage.Value;
        return total;
    }

    [Benchmark, BenchmarkCategory("Reading the value")]
    public double ValueThroughTheInterface()
    {
        var total = 0.0;
        foreach (var voltage in _voltages) total += ValueOf(voltage);
        return total;
    }

    [Benchmark, BenchmarkCategory("Reading the value")]
    public double ValueThroughAConstraint()
    {
        var total = 0.0;
        foreach (var voltage in _voltages) total += ValueOfAny(voltage);
        return total;
    }

    private static double ValueOf(IPhysicalQuantity quantity) => quantity.Value;

    private static double ValueOfAny<T>(T quantity) where T : IPhysicalQuantity => quantity.Value;
}
