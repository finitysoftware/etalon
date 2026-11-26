using System.Globalization;
using Etalon.Quantities;

namespace Etalon.WpfDemo.Models.Units;

// One typed quantity of the library as the demo lists it: what it is called, what it is stored in, and the units it
// is read and written in.
public sealed record Quantity(Type Type, IReadOnlyList<Unit> Units)
{
    public string Title => Unit.Words(Type.Name);
    public string Symbol => Any.UnitSymbol;
    public string BaseFormula => Any.BaseFormula;
    public Unit SIUnit => Units.First(unit => unit.Symbol == Symbol);

    // A text that Parse reads: in the SI unit, or where its symbol cannot be typed, in the next larger unit whose
    // symbol can, and failing that in the smallest: "12.5 ac" and not "12.5 m²", nor "12.5 b" for a barn.
    public string Example => $"{12.5.ToString(CultureInfo.CurrentCulture)} {ExampleUnit.Symbol}";

    private Unit ExampleUnit =>
        Units.SkipWhile(unit => unit != SIUnit).FirstOrDefault(IsTypeable) ?? Units.FirstOrDefault(IsTypeable) ?? SIUnit;

    // Any value of the quantity says its symbol and its formula.
    private IPhysicalQuantity Any => UnitConversion.GetUnits(Type)[0].From(0);

    private static bool IsTypeable(Unit unit) => unit.Symbol.Length != 0 && unit.Symbol.All(char.IsAscii);

    public Unit UnitNamed(string name) => Units.Single(unit => unit.Name == name);

    // The quantity that is this many of the unit; no unit means SI.
    public IPhysicalQuantity Of(double value, string unit) => LibraryUnit(unit).From(value);

    // How many of the unit the quantity is; no unit means SI.
    public double In(IPhysicalQuantity quantity, string unit) => LibraryUnit(unit).Of(quantity);

    // The library's unit of that name, which makes the quantity and reads it.
    private IUnit LibraryUnit(string name) =>
        UnitConversion.GetUnits(Type).First(unit => name.Length == 0 ? unit.Symbol == Symbol : unit.Name == name);

    // Reads a number followed by one of the quantity's unit symbols, such as "500 mV", with the quantity's own parser.
    public IPhysicalQuantity? Parse(string text) =>
        UnitConversion.TryParse(Type, text, CultureInfo.CurrentCulture, out var quantity) ? quantity : null;
}
