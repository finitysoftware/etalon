using BenchmarkDotNet.Attributes;
using Etalon.Quantities;

namespace Etalon.Benchmarks;

/// <summary>Operators between different quantities, and a named formula.</summary>
public class OperatorBenchmarks
{
    private double[] _volts = [];
    private double[] _ohms = [];
    private double[] _kilograms = [];
    private double[] _metersPerSecondSquared = [];
    private double[] _meters = [];
    private double[] _seconds = [];
    private double[] _metersPerSecond = [];
    private Voltage[] _voltages = [];
    private Resistance[] _resistances = [];
    private Mass[] _masses = [];
    private Acceleration[] _accelerations = [];
    private Length[] _lengths = [];
    private Time[] _times = [];
    private Velocity[] _velocities = [];

    [GlobalSetup]
    public void Setup()
    {
        _volts = Readings.Between(1, 100, seed: 1);
        _ohms = Readings.Between(1, 100, seed: 2);
        _kilograms = Readings.Between(1, 100, seed: 3);
        _metersPerSecondSquared = Readings.Between(1, 10, seed: 4);
        _meters = Readings.Between(1, 100, seed: 5);
        _seconds = Readings.Between(1, 10, seed: 6);
        _metersPerSecond = Readings.Between(1, 30, seed: 7);
        _voltages = _volts.Select(Voltage.FromVolts).ToArray();
        _resistances = _ohms.Select(Resistance.FromOhms).ToArray();
        _masses = _kilograms.Select(Mass.FromKilograms).ToArray();
        _accelerations = _metersPerSecondSquared.Select(Acceleration.FromMetersPerSecondSquared).ToArray();
        _lengths = _meters.Select(Length.FromMeters).ToArray();
        _times = _seconds.Select(Time.FromSeconds).ToArray();
        _velocities = _metersPerSecond.Select(Velocity.FromMetersPerSecond).ToArray();
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Quotient: I = U/R")]
    public double DoubleQuotient()
    {
        var total = 0.0;
        for (var i = 0; i < _volts.Length; i++) total += _volts[i] / _ohms[i];
        return total;
    }

    [Benchmark, BenchmarkCategory("Quotient: I = U/R")]
    public double Quotient()
    {
        var total = 0.0;
        for (var i = 0; i < _voltages.Length; i++) total += (_voltages[i] / _resistances[i]).Value;
        return total;
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Product: F = m·a")]
    public double DoubleProduct()
    {
        var total = 0.0;
        for (var i = 0; i < _kilograms.Length; i++) total += _kilograms[i] * _metersPerSecondSquared[i];
        return total;
    }

    [Benchmark, BenchmarkCategory("Product: F = m·a")]
    public double Product()
    {
        var total = 0.0;
        for (var i = 0; i < _masses.Length; i++) total += (_masses[i] * _accelerations[i]).Value;
        return total;
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Chain: P = m·a·s/t")]
    public double DoubleChain()
    {
        var total = 0.0;
        for (var i = 0; i < _kilograms.Length; i++)
            total += _kilograms[i] * _metersPerSecondSquared[i] * (_meters[i] / _seconds[i]);
        return total;
    }

    [Benchmark, BenchmarkCategory("Chain: P = m·a·s/t")]
    public double Chain()
    {
        var total = 0.0;
        for (var i = 0; i < _masses.Length; i++)
            total += (_masses[i] * _accelerations[i] * (_lengths[i] / _times[i])).Value;
        return total;
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Named formula: E = ½·m·v²")]
    public double DoubleNamedFormula()
    {
        var total = 0.0;
        for (var i = 0; i < _kilograms.Length; i++) total += 0.5 * _kilograms[i] * _metersPerSecond[i] * _metersPerSecond[i];
        return total;
    }

    [Benchmark, BenchmarkCategory("Named formula: E = ½·m·v²")]
    public double NamedFormula()
    {
        var total = 0.0;
        for (var i = 0; i < _masses.Length; i++) total += Energy.Kinetic(_masses[i], _velocities[i]).Value;
        return total;
    }
}
