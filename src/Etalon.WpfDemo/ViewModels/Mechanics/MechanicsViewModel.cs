using Etalon.WpfDemo.Models.Mechanics;

namespace Etalon.WpfDemo.ViewModels.Mechanics;

// The mechanics page: the view model of each of its cards.
public sealed class MechanicsViewModel
{
    public ForceAndPressureViewModel ForceAndPressure { get; } = new(new ForceAndPressure());
    public MotionViewModel Motion { get; } = new(new Motion());
    public WorkAndPowerViewModel WorkAndPower { get; } = new(new WorkAndPower());
}
