using CommunityToolkit.Mvvm.ComponentModel;
using Etalon.Quantities;
using Etalon.WpfDemo.Models.Rotation;

namespace Etalon.WpfDemo.ViewModels.Rotation;

// The shaft power card over its model (Shaft): the view reads and writes the typed quantities through it.
public sealed class ShaftViewModel : ObservableObject
{
    private readonly Shaft model;

    public ShaftViewModel(Shaft model)
    {
        this.model = model;
        model.PropertyChanged += (_, e) => OnPropertyChanged(e);
    }

    public Torque Torque { get => model.Torque; set => model.Torque = value; }
    public AngularVelocity Speed { get => model.Speed; set => model.Speed = value; }
    public Power Power => model.Power;
}
