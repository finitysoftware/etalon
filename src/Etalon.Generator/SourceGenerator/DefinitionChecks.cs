using System;
using System.Globalization;
using System.Linq;
using static Etalon.Generator.SourceGenerator.PhysicsDefinitions;

namespace Etalon.Generator.SourceGenerator;

/// <summary>
/// Mistakes in the definitions that would build without a word, or stop the build with a message that names
/// nothing. Each is refused here with what is wrong, before anything is emitted.
/// </summary>
internal static class DefinitionChecks
{
    public static void Check()
    {
        foreach (QType type in Enum.GetValues(typeof(QType)))
            Declared(type, Dimensions.ContainsKey(type), Units.ContainsKey(type) || type == QType.Dimensionless);

        foreach (var unit in Units)
            BaseUnit(unit.Key, unit.Value.BaseToSI);

        foreach (var units in AlternateUnits)
            foreach (var unit in units.Value)
                Unit(units.Key, unit);

        foreach (var conversion in Conversions)
            Conversion(conversion.Key.Source, conversion.Key.Target, conversion.Value);
    }

    public static void Declared(QType type, bool hasDimensions, bool hasUnit)
    {
        if (!hasDimensions) throw new InvalidOperationException($"{type} is a member of QType and has no dimensions.");
        if (!hasUnit) throw new InvalidOperationException($"{type} is a member of QType and has no unit.");
    }

    public static void BaseUnit(QType type, double baseToSI)
    {
        if (!Prefixes.Any(prefix => Math.Abs(prefix.Multiplier * baseToSI - 1.0) < 1e-15))
            throw new InvalidOperationException(
                $"The unit of {type} is declared as {Written(baseToSI)} of its SI unit, which no SI prefix is.");
    }

    public static void Unit(QType type, AltUnit unit)
    {
        Converts(type, unit, "factor", unit.Factor);
        Converts(type, unit, "divisor", unit.Divisor);
    }

    private static void Converts(QType type, AltUnit unit, string role, double number)
    {
        if (number == 0 || double.IsNaN(number) || double.IsInfinity(number))
            throw new InvalidOperationException($"{unit.Name} of {type} has the {role} {Written(number)}, which converts nothing.");
    }

    public static void Conversion(QType source, QType target, double factor)
    {
        if (!Dimensions[source].Equals(Dimensions[target]))
            throw new InvalidOperationException(
                $"{source} converts to {target}, which has other units: a conversion is a factor between two quantities " +
                "of one dimension.");

        if (factor == 0 || factor == 1 || double.IsNaN(factor) || double.IsInfinity(factor))
            throw new InvalidOperationException(
                $"{source} converts to {target} by the factor {Written(factor)}, which converts nothing.");

        // Two quantities that are neither a kind of their own get As...() between them, which keeps the number. A
        // conversion beside it would give the same pair a second number.
        if (!NotRelabellable.Contains(source) && !NotRelabellable.Contains(target))
            throw new InvalidOperationException(
                $"{source} converts to {target}, and each is relabelled as the other with the same number: " +
                "a conversion is between two kinds of quantity.");
    }

    /// <summary>
    /// A mistake in a table of the definitions is thrown where the table is built, inside the type initializer, and
    /// the build would only say that the initializer failed. This says what it failed on.
    /// </summary>
    public static void ShowingTheCause(Action generate)
    {
        try
        {
            generate();
        }
        catch (TypeInitializationException failure) when (failure.InnerException is not null)
        {
            throw new InvalidOperationException($"The definitions could not be read: {failure.InnerException.Message}", failure);
        }
    }

    private static string Written(double number) => number.ToString("R", CultureInfo.InvariantCulture);
}
