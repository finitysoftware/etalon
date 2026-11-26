using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Etalon.Quantities;
using Etalon.WpfDemo.Models.Runtime;

namespace Etalon.WpfDemo.ViewModels.Runtime;

// The runtime page over its model (RuntimeCalculation): the two operands and the operator the user puts together,
// what the library makes of them, and the examples that fill them in.
public sealed partial class RuntimeViewModel : ObservableObject
{
    private readonly RuntimeCalculation calculation;

    public RuntimeViewModel(RuntimeCalculation calculation)
    {
        this.calculation = calculation;
        Left = new(calculation.Left);
        Right = new(calculation.Right);
        calculation.PropertyChanged += (_, e) => OnPropertyChanged(e);
    }

    public IReadOnlyList<PhysicalQuantityType> Types => RuntimeCalculation.Types;
    public IReadOnlyList<OperatorChoice> Operators => OperatorChoice.All;
    public IReadOnlyList<RuntimeExample> Examples => RuntimeExamples.All;

    public OperandViewModel Left { get; }
    public OperandViewModel Right { get; }
    public Operator Operator { get => calculation.Operator; set => calculation.Operator = value; }
    public RuntimeOutcome Outcome => calculation.Outcome;

    [RelayCommand] private void Show(RuntimeExample example) => calculation.Show(example);
}
