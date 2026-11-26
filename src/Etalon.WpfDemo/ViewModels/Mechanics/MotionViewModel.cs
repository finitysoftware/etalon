using CommunityToolkit.Mvvm.ComponentModel;
using Etalon.Quantities;
using Etalon.WpfDemo.Models.Mechanics;

namespace Etalon.WpfDemo.ViewModels.Mechanics;

// The motion card over its model (Motion): the view reads and writes the typed quantities through it.
public sealed class MotionViewModel : ObservableObject
{
    private readonly Motion model;

    public MotionViewModel(Motion model)
    {
        this.model = model;
        model.PropertyChanged += (_, e) => OnPropertyChanged(e);
    }

    public Mass Mass { get => model.Mass; set => model.Mass = value; }
    public Velocity Velocity { get => model.Velocity; set => model.Velocity = value; }
    public Momentum Momentum => model.Momentum;
    public Energy KineticEnergy => model.KineticEnergy;
}
