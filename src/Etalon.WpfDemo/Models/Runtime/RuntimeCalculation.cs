using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Etalon.Quantities;

namespace Etalon.WpfDemo.Models.Runtime;

// One operation of the runtime layer on two quantities chosen while the program runs. The library names the result
// by a stated formula or by its units, or it refuses the operation, and its message says why.
public sealed partial class RuntimeCalculation : ObservableObject
{
    public static IReadOnlyList<PhysicalQuantityType> Types { get; } =
        Enum.GetValues<PhysicalQuantityType>().OrderBy(type => type.ToString(), StringComparer.Ordinal).ToArray();

    public RuntimeCalculation()
    {
        Show(RuntimeExamples.All[0]);
        Left.PropertyChanged += FollowOperand;
        Right.PropertyChanged += FollowOperand;
    }

    private void FollowOperand(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(Operand.Quantity)) OnPropertyChanged(nameof(Outcome));
    }

    public Operand Left { get; } = new();
    public Operand Right { get; } = new();

    [ObservableProperty, NotifyPropertyChangedFor(nameof(Outcome))]
    public partial Operator Operator { get; set; }

    public RuntimeOutcome Outcome
    {
        get
        {
            try
            {
                return new(Apply(Left.Quantity, Right.Quantity), "");
            }
            catch (InvalidOperationException refusal)
            {
                return new(null, refusal.Message);
            }
        }
    }

    public void Show(RuntimeExample example)
    {
        Left.Show(example.Left);
        Right.Show(example.Right);
        Operator = example.Operator;
    }

    private PhysicalQuantity Apply(PhysicalQuantity left, PhysicalQuantity right) => Operator switch
    {
        Operator.Multiply => left * right,
        Operator.Divide => left / right,
        Operator.Add => left + right,
        _ => left - right,
    };
}
