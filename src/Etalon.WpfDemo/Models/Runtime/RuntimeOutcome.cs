using Etalon.Quantities;

namespace Etalon.WpfDemo.Models.Runtime;

// What the runtime layer made of an operation: the quantity it resolved, or the message it refused with.
public sealed record RuntimeOutcome(PhysicalQuantity? Result, string Refusal)
{
    public bool HasResult => Result is not null;
    public bool IsRefused => Result is null;
    public string Text => Result?.ToString() ?? "";
    public string Type => Result is { } result ? result.Exponent == 1 ? $"{result.Type}" : $"{result.Type}^{result.Exponent}" : "";
    public string Units => Result?.BaseFormula ?? "";
}
