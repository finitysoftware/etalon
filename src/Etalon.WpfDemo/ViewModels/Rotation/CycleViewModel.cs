using CommunityToolkit.Mvvm.ComponentModel;
using Etalon.Quantities;
using Etalon.WpfDemo.Models.Rotation;

namespace Etalon.WpfDemo.ViewModels.Rotation;

// The period card over its model (Cycle): the view reads and writes the typed quantities through it.
public sealed class CycleViewModel : ObservableObject
{
    private readonly Cycle model;

    public CycleViewModel(Cycle model)
    {
        this.model = model;
        model.PropertyChanged += (_, e) => OnPropertyChanged(e);
    }

    public Period Period { get => model.Period; set => model.Period = value; }
    public Frequency Frequency => model.Frequency;
    public AngularVelocity AngularVelocity => model.AngularVelocity;
}
