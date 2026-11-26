using CommunityToolkit.Mvvm.ComponentModel;
using Etalon.Quantities;
using Etalon.WpfDemo.Models.Electricity;

namespace Etalon.WpfDemo.ViewModels.Electricity;

// The reactance card over its model (Reactances): the view reads and writes the typed quantities through it.
public sealed class ReactanceViewModel : ObservableObject
{
    private readonly Reactances model;

    public ReactanceViewModel(Reactances model)
    {
        this.model = model;
        model.PropertyChanged += (_, e) => OnPropertyChanged(e);
    }

    public Frequency Frequency { get => model.Frequency; set => model.Frequency = value; }
    public Inductance Inductance { get => model.Inductance; set => model.Inductance = value; }
    public Capacitance Capacitance { get => model.Capacitance; set => model.Capacitance = value; }
    public AngularVelocity AngularFrequency => model.AngularFrequency;
    public Reactance InductiveReactance => model.InductiveReactance;
    public Susceptance CapacitiveSusceptance => model.CapacitiveSusceptance;
}
