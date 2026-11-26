using CommunityToolkit.Mvvm.ComponentModel;
using Etalon.Quantities;
using Etalon.WpfDemo.Models.Electricity;

namespace Etalon.WpfDemo.ViewModels.Electricity;

// The RC circuit card over its model (RcCircuit): the view reads and writes the typed quantities through it.
public sealed class RcCircuitViewModel : ObservableObject
{
    private readonly RcCircuit model;

    public RcCircuitViewModel(RcCircuit model)
    {
        this.model = model;
        model.PropertyChanged += (_, e) => OnPropertyChanged(e);
    }

    public Voltage Supply { get => model.Supply; set => model.Supply = value; }
    public Resistance Resistance { get => model.Resistance; set => model.Resistance = value; }
    public Capacitance Capacitance { get => model.Capacitance; set => model.Capacitance = value; }
    public Time TimeConstant => model.TimeConstant;
    public Charge Charge => model.Charge;
}
