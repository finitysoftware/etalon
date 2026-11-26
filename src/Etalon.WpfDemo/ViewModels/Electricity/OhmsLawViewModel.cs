using CommunityToolkit.Mvvm.ComponentModel;
using Etalon.Quantities;
using Etalon.WpfDemo.Models.Electricity;

namespace Etalon.WpfDemo.ViewModels.Electricity;

// The Ohm's law card over its model (OhmsLaw): the view reads and writes the typed quantities through it.
public sealed class OhmsLawViewModel : ObservableObject
{
    private readonly OhmsLaw model;

    public OhmsLawViewModel(OhmsLaw model)
    {
        this.model = model;
        model.PropertyChanged += (_, e) => OnPropertyChanged(e);
    }

    public Voltage Voltage { get => model.Voltage; set => model.Voltage = value; }
    public Resistance Resistance { get => model.Resistance; set => model.Resistance = value; }
    public ElectricCurrent Current => model.Current;
    public Power Power => model.Power;
    public Conductance Conductance => model.Conductance;
}
