using System.Diagnostics.CodeAnalysis;
using CommunityToolkit.Mvvm.ComponentModel;
using Etalon.Quantities;
using Etalon.WpfDemo.Models.Conversion;
using Etalon.WpfDemo.Models.Units;

namespace Etalon.WpfDemo.ViewModels.Conversion;

// The converter page over its model (Converter): the quantity chosen from the filtered list, its value, which every
// unit row reads and writes, and a text the quantity's own parser reads.
public sealed partial class ConverterViewModel : ObservableObject
{
    private readonly Converter converter;

    public ConverterViewModel(Converter converter)
    {
        this.converter = converter;
        converter.PropertyChanged += (_, e) => OnPropertyChanged(e);
    }

    [ObservableProperty, NotifyPropertyChangedFor(nameof(Quantities))]
    public partial string Filter { get; set; } = "";
    public IEnumerable<Quantity> Quantities => QuantityCatalog.Matching(Filter);

    // A list that no longer shows the chosen quantity reports nothing selected; the quantity stays.
    [AllowNull]
    public Quantity Quantity
    {
        get => converter.Quantity;
        set
        {
            if (value is null) return;
            converter.Quantity = value;
            Text = "";
        }
    }

    public IPhysicalQuantity Value { get => converter.Value; set => converter.Value = value; }

    // A text such as "500 mV": the model takes the value from it or the page says it is not this quantity.
    [ObservableProperty]
    public partial string Text { get; set; } = "";

    [ObservableProperty]
    public partial bool IsTextRejected { get; private set; }

    partial void OnTextChanged(string value) => IsTextRejected = value.Length != 0 && !converter.Read(value);
}
