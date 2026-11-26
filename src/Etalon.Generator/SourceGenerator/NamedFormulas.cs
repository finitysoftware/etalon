using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using static Etalon.Generator.SourceGenerator.PhysicsDefinitions;

namespace Etalon.Generator.SourceGenerator;

/// <summary>The named formulas that give a quantity, each held to its units before it is emitted.</summary>
internal static class NamedFormulas
{
    public static IEnumerable<Formula> Giving(QType result) =>
        Formulas.Where(formula => formula.Result == result).Select(Checked);

    public static Formula Checked(Formula formula)
    {
        if (formula.Factor == 0 || double.IsNaN(formula.Factor) || double.IsInfinity(formula.Factor))
            throw new InvalidOperationException(
                $"{formula.Result}.{formula.Name} has the factor " +
                $"{formula.Factor.ToString("R", CultureInfo.InvariantCulture)}, which computes nothing.");

        var units = formula.Terms.Aggregate(
            formula.Constant is null ? new DimensionalFormula() : formula.Constant.Units.Power(formula.ConstantPower),
            (product, term) => product * Dimensions[term.Type].Power(term.Power));

        if (!units.Equals(Dimensions[formula.Result]))
            throw new InvalidOperationException(
                $"{formula.Result}.{formula.Name} does not hold: the units do not match.");

        return formula;
    }
}
