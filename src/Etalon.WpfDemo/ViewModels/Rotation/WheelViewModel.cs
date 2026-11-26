using CommunityToolkit.Mvvm.ComponentModel;
using Etalon.Quantities;
using Etalon.WpfDemo.Models.Rotation;

namespace Etalon.WpfDemo.ViewModels.Rotation;

// The wheel card over its model (Wheel): the view reads and writes the typed quantities through it.
public sealed class WheelViewModel : ObservableObject
{
    private readonly Wheel model;

    public WheelViewModel(Wheel model)
    {
        this.model = model;
        model.PropertyChanged += (_, e) => OnPropertyChanged(e);
    }

    public Length Radius { get => model.Radius; set => model.Radius = value; }
    public Angle Angle { get => model.Angle; set => model.Angle = value; }
    public AngularVelocity Speed { get => model.Speed; set => model.Speed = value; }
    public Length Arc => model.Arc;
    public Velocity RimVelocity => model.RimVelocity;
}
