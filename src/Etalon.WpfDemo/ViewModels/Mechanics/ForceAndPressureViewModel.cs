using CommunityToolkit.Mvvm.ComponentModel;
using Etalon.Quantities;
using Etalon.WpfDemo.Models.Mechanics;

namespace Etalon.WpfDemo.ViewModels.Mechanics;

// The force and pressure card over its model (ForceAndPressure): the view reads and writes the typed quantities through it.
public sealed class ForceAndPressureViewModel : ObservableObject
{
    private readonly ForceAndPressure model;

    public ForceAndPressureViewModel(ForceAndPressure model)
    {
        this.model = model;
        model.PropertyChanged += (_, e) => OnPropertyChanged(e);
    }

    public Mass Mass { get => model.Mass; set => model.Mass = value; }
    public Acceleration Acceleration { get => model.Acceleration; set => model.Acceleration = value; }
    public Area Area { get => model.Area; set => model.Area = value; }
    public Force Force => model.Force;
    public Pressure Pressure => model.Pressure;
}
