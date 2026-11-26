using System.Globalization;
using BenchmarkDotNet.Attributes;
using Etalon.Quantities;

namespace Etalon.Benchmarks;

/// <summary>Writing a quantity as text and reading it back.</summary>
public class TextBenchmarks
{
    private double _volts;
    private Voltage _voltage;
    private string _number = "";
    private string _text = "";

    [GlobalSetup]
    public void Setup()
    {
        _volts = 12.5;
        _voltage = Voltage.FromVolts(12.5);
        _number = "12.5";
        _text = "12.5 mV";
    }

    [Benchmark(Baseline = true), BenchmarkCategory("Writing")]
    public string DoubleToString() => _volts.ToString(CultureInfo.InvariantCulture);

    [Benchmark, BenchmarkCategory("Writing")]
    public string QuantityToString() => _voltage.ToString(null, CultureInfo.InvariantCulture);

    [Benchmark(Baseline = true), BenchmarkCategory("Reading")]
    public double DoubleParse() => double.Parse(_number, CultureInfo.InvariantCulture);

    [Benchmark, BenchmarkCategory("Reading")]
    public Voltage QuantityParse() => Voltage.Parse(_text, CultureInfo.InvariantCulture);
}
