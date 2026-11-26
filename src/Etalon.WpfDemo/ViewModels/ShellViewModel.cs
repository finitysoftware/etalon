using Etalon.WpfDemo.Models.Conversion;
using Etalon.WpfDemo.Models.Runtime;
using Etalon.WpfDemo.ViewModels.Conversion;
using Etalon.WpfDemo.ViewModels.Electricity;
using Etalon.WpfDemo.ViewModels.Mechanics;
using Etalon.WpfDemo.ViewModels.Rotation;
using Etalon.WpfDemo.ViewModels.Runtime;
using Etalon.WpfDemo.ViewModels.Thermal;

namespace Etalon.WpfDemo.ViewModels;

// The window: the view model of each of its pages.
public sealed class ShellViewModel
{
    public ConverterViewModel Converter { get; } = new(new Converter());
    public ElectricityViewModel Electricity { get; } = new();
    public MechanicsViewModel Mechanics { get; } = new();
    public RotationViewModel Rotation { get; } = new();
    public ThermalViewModel Heat { get; } = new();
    public RuntimeViewModel Runtime { get; } = new(new RuntimeCalculation());
}
