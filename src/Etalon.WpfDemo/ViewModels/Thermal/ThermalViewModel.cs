using Etalon.WpfDemo.Models.Thermal;

namespace Etalon.WpfDemo.ViewModels.Thermal;

// The heat page: the view model of each of its cards.
public sealed class ThermalViewModel
{
    public WarmingViewModel Warming { get; } = new(new Warming());
    public HeatingViewModel Heating { get; } = new(new Heating());
}
