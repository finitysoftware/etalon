using CommunityToolkit.Mvvm.ComponentModel;
using Etalon.Quantities;
using Etalon.WpfDemo.Models.Mechanics;

namespace Etalon.WpfDemo.ViewModels.Mechanics;

// The work and power card over its model (WorkAndPower): the view reads and writes the typed quantities through it.
public sealed class WorkAndPowerViewModel : ObservableObject
{
    private readonly WorkAndPower model;

    public WorkAndPowerViewModel(WorkAndPower model)
    {
        this.model = model;
        model.PropertyChanged += (_, e) => OnPropertyChanged(e);
    }

    public Force Force { get => model.Force; set => model.Force = value; }
    public Length Distance { get => model.Distance; set => model.Distance = value; }
    public Time Duration { get => model.Duration; set => model.Duration = value; }
    public Work Work => model.Work;
    public Power Power => model.Power;
    public Velocity Velocity => model.Velocity;
}
