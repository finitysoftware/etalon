using Etalon.WpfDemo.Models.Electricity;

namespace Etalon.WpfDemo.ViewModels.Electricity;

// The electricity page: the view model of each of its cards.
public sealed class ElectricityViewModel
{
    public OhmsLawViewModel OhmsLaw { get; } = new(new OhmsLaw());
    public ReactanceViewModel Reactance { get; } = new(new Reactances());
    public RcCircuitViewModel RcCircuit { get; } = new(new RcCircuit());
}
