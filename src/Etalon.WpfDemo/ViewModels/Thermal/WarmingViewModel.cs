using CommunityToolkit.Mvvm.ComponentModel;
using Etalon.Quantities;
using Etalon.WpfDemo.Models.Thermal;

namespace Etalon.WpfDemo.ViewModels.Thermal;

// The temperature rise card over its model (Warming): the view reads and writes the typed quantities through it.
public sealed class WarmingViewModel : ObservableObject
{
    private readonly Warming model;

    public WarmingViewModel(Warming model)
    {
        this.model = model;
        model.PropertyChanged += (_, e) => OnPropertyChanged(e);
    }

    public Temperature Initial { get => model.Initial; set => model.Initial = value; }
    public Temperature Final { get => model.Final; set => model.Final = value; }
    public TemperatureDifference Rise => model.Rise;
}
