using System.Globalization;
using Etalon.Quantities;

namespace Etalon.WpfDemo.Models.Units;

// A quantity as a number in one of its units, the way a text box shows it and reads it back.
public static class QuantityText
{
    public static string Number(IPhysicalQuantity quantity, string unit) =>
        QuantityCatalog.Of(quantity.GetType()).In(quantity, unit).ToString("G6", CultureInfo.CurrentCulture);

    public static IPhysicalQuantity? Read(string text, Type quantity, string unit) =>
        double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out var number)
            ? QuantityCatalog.Of(quantity).Of(number, unit)
            : null;
}
