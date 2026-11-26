using Etalon.WpfDemo.Models.Rotation;

namespace Etalon.WpfDemo.ViewModels.Rotation;

// The rotation page: the view model of each of its cards.
public sealed class RotationViewModel
{
    public ShaftViewModel Shaft { get; } = new(new Shaft());
    public CycleViewModel Cycle { get; } = new(new Cycle());
    public WheelViewModel Wheel { get; } = new(new Wheel());
}
