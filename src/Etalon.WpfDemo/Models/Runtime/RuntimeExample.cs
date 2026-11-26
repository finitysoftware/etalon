using Etalon.Quantities;

namespace Etalon.WpfDemo.Models.Runtime;

// An operation worth trying, and what it shows about the runtime layer.
public sealed record RuntimeExample(string Title, string About, PhysicalQuantity Left, Operator Operator, PhysicalQuantity Right);

public static class RuntimeExamples
{
    public static IReadOnlyList<RuntimeExample> All { get; } =
    [
        new("Voltage × Current", "A stated formula names the product.",
            new(12, PhysicalQuantityType.Voltage), Operator.Multiply, new(2, PhysicalQuantityType.Current)),
        new("Torque × Angular velocity", "P = τ · ω is stated for an angular velocity.",
            new(2, PhysicalQuantityType.Torque), Operator.Multiply, new(50, PhysicalQuantityType.AngularVelocity)),
        new("Torque × Frequency", "The same units, 2π away: refused.",
            new(2, PhysicalQuantityType.Torque), Operator.Multiply, new(50, PhysicalQuantityType.Frequency)),
        new("Torque ÷ Time", "A time does not say whether it is a period: refused.",
            new(2, PhysicalQuantityType.Torque), Operator.Divide, new(0.02, PhysicalQuantityType.Time)),
        new("Pressure ÷ Viscosity", "Units that two kinds share take the name of neither.",
            new(10, PhysicalQuantityType.Pressure), Operator.Divide, new(5, PhysicalQuantityType.DynamicViscosity)),
        new("Power × Power", "No quantity has these units: a power of the operand.",
            new(2, PhysicalQuantityType.Power), Operator.Multiply, new(3, PhysicalQuantityType.Power)),
        new("Frequency + Angular velocity", "One dimension, two kinds: refused.",
            new(50, PhysicalQuantityType.Frequency), Operator.Add, new(314, PhysicalQuantityType.AngularVelocity)),
        new("Temperature + Temperature", "Two points on a scale have no sum: refused.",
            new(293.15, PhysicalQuantityType.Temperature), Operator.Add, new(353.15, PhysicalQuantityType.Temperature)),
    ];
}
