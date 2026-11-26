using CommunityToolkit.Mvvm.ComponentModel;
using Etalon.Quantities;

namespace Etalon.WpfDemo.Models.Thermal;

// Warming a mass by a temperature rise: its heat capacity, the heat it takes and the power that delivers it in the
// given time.
public sealed partial class Heating : ObservableObject
{
    [ObservableProperty, NotifyPropertyChangedFor(nameof(HeatCapacity), nameof(Heat), nameof(Power))]
    public partial Mass Mass { get; set; } = Mass.FromKilograms(1);

    [ObservableProperty, NotifyPropertyChangedFor(nameof(HeatCapacity), nameof(Heat), nameof(Power))]
    public partial SpecificHeatCapacity SpecificHeat { get; set; } = SpecificHeatCapacity.FromJoulesPerKilogramKelvin(4186);

    [ObservableProperty, NotifyPropertyChangedFor(nameof(Heat), nameof(Power))]
    public partial TemperatureDifference Rise { get; set; } = TemperatureDifference.FromKelvins(60);

    [ObservableProperty, NotifyPropertyChangedFor(nameof(Power))]
    public partial Time Duration { get; set; } = Time.FromMinutes(2);

    public HeatCapacity HeatCapacity => Mass * SpecificHeat;
    public Heat Heat => HeatCapacity * Rise;
    public Power Power => Heat / Duration;
}
