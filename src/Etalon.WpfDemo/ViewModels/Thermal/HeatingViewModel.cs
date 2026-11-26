using CommunityToolkit.Mvvm.ComponentModel;
using Etalon.Quantities;
using Etalon.WpfDemo.Models.Thermal;

namespace Etalon.WpfDemo.ViewModels.Thermal;

// The heating card over its model (Heating): the view reads and writes the typed quantities through it.
public sealed class HeatingViewModel : ObservableObject
{
    private readonly Heating model;

    public HeatingViewModel(Heating model)
    {
        this.model = model;
        model.PropertyChanged += (_, e) => OnPropertyChanged(e);
    }

    public Mass Mass { get => model.Mass; set => model.Mass = value; }
    public SpecificHeatCapacity SpecificHeat { get => model.SpecificHeat; set => model.SpecificHeat = value; }
    public TemperatureDifference Rise { get => model.Rise; set => model.Rise = value; }
    public Time Duration { get => model.Duration; set => model.Duration = value; }
    public HeatCapacity HeatCapacity => model.HeatCapacity;
    public Heat Heat => model.Heat;
    public Power Power => model.Power;
}
