using Etalon.Quantities;

namespace Etalon.WpfDemo.Models.Units;

// Every typed quantity of the library with its units. The library lists the quantities in alphabetical order and
// the units of each from the smallest to the largest.
public static class QuantityCatalog
{
    public static IReadOnlyList<Quantity> All { get; } = UnitConversion.QuantityTypes
        .Select(type => new Quantity(type, UnitsOf(type)))
        .ToArray();

    public static Quantity Of(Type type) => All.Single(quantity => quantity.Type == type);

    public static IEnumerable<Quantity> Matching(string text) =>
        All.Where(quantity => quantity.Title.Contains(text.Trim(), StringComparison.OrdinalIgnoreCase));

    private static Unit[] UnitsOf(Type type) =>
        UnitConversion.GetUnits(type).Select(unit => new Unit(unit.Name, unit.Symbol)).ToArray();
}
