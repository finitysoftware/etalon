using Etalon.WpfDemo.Models.Runtime;

namespace Etalon.WpfDemo.ViewModels.Runtime;

// An operator as the list shows it.
public sealed record OperatorChoice(Operator Operator, string Symbol)
{
    public static IReadOnlyList<OperatorChoice> All { get; } =
    [
        new(Operator.Multiply, "×"), new(Operator.Divide, "÷"), new(Operator.Add, "+"), new(Operator.Subtract, "−"),
    ];
}
