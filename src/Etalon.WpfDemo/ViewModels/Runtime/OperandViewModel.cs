using CommunityToolkit.Mvvm.ComponentModel;
using Etalon.Quantities;
using Etalon.WpfDemo.Models.Runtime;

namespace Etalon.WpfDemo.ViewModels.Runtime;

// One operand of the runtime page over its model (Operand).
public sealed class OperandViewModel : ObservableObject
{
    private readonly Operand operand;

    public OperandViewModel(Operand operand)
    {
        this.operand = operand;
        operand.PropertyChanged += (_, e) => OnPropertyChanged(e);
    }

    public PhysicalQuantityType Type { get => operand.Type; set => operand.Type = value; }
    public double Value { get => operand.Value; set => operand.Value = value; }
    public int Exponent { get => operand.Exponent; set => operand.Exponent = value; }
}
