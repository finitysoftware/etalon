using CommunityToolkit.Mvvm.ComponentModel;
using Etalon.Quantities;
using Etalon.WpfDemo.Models.Units;

namespace Etalon.WpfDemo.Models.Conversion;

// One quantity chosen from the whole library and a value of it, which the page shows in every unit at once. Another
// quantity starts at one of its SI unit.
public sealed partial class Converter : ObservableObject
{
    [ObservableProperty]
    public partial Quantity Quantity { get; set; } = QuantityCatalog.Of(typeof(Length));

    [ObservableProperty]
    public partial IPhysicalQuantity Value { get; set; } = Length.FromMeters(1);

    partial void OnQuantityChanged(Quantity value) => Value = value.Of(1, "");

    // Takes the value from a text such as "500 mV", and says whether the text was one of this quantity.
    public bool Read(string text)
    {
        if (Quantity.Parse(text) is not { } parsed) return false;
        Value = parsed;
        return true;
    }
}
