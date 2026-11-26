using System;
using System.Collections.Generic;
using System.Linq;
using static Etalon.Generator.SourceGenerator.PhysicsDefinitions;

namespace Etalon.Generator.SourceGenerator;

/// <summary>
/// Turns the domains, bridges and relations into the rules: every relation Result = Left × Right gives the
/// product in both orders and both quotients, so no direction can be forgotten.
/// </summary>
internal static class RuleBuilder
{
    public static Dictionary<(QType, Op, QType), QType> Build() => Build(AllRelations().ToList(), Decided);

    /// <summary>
    /// The expressions that get no rule because two relations give them differently and nothing can choose, each
    /// with its two readings. The runtime layer refuses them by name.
    /// </summary>
    public static Dictionary<(QType, Op, QType), (QType First, QType Second)> Undecided()
    {
        Build(AllRelations().ToList(), Decided, out var undecided);
        return undecided;
    }

    public static Dictionary<(QType, Op, QType), QType> Build(
        IReadOnlyCollection<Relation> relations, Dictionary<(QType, Op, QType), QType> decided) =>
        Build(relations, decided, out _);

    private static Dictionary<(QType, Op, QType), QType> Build(
        IReadOnlyCollection<Relation> relations, Dictionary<(QType, Op, QType), QType> decided,
        out Dictionary<(QType, Op, QType), (QType First, QType Second)> neither)
    {
        // Every result that the relations give an expression, in the order they are stated. They are gathered before
        // anything is settled, so that what an expression becomes does not depend on that order.
        var given = new Dictionary<(QType, Op, QType), List<QType>>();
        foreach (var relation in relations)
        {
            if (!(Dimensions[relation.Left] * Dimensions[relation.Right]).Equals(Dimensions[relation.Result]))
                throw new InvalidOperationException(
                    $"{relation.Result} = {relation.Left} × {relation.Right} does not hold: the units do not match.");

            foreach (var (expression, result) in Expressions(relation))
            {
                if (!given.TryGetValue(expression, out var results))
                    given.Add(expression, results = new List<QType>());
                if (!results.Contains(result))
                    results.Add(result);
            }
        }

        // A decision chooses between stated formulas; it does not state one.
        foreach (var decision in decided)
        {
            if (!given.TryGetValue(decision.Key, out var results) || !results.Contains(decision.Value))
                throw new InvalidOperationException(
                    $"{decision.Key.Item1} {decision.Key.Item2} {decision.Key.Item3} is decided as {decision.Value}, " +
                    "which no relation gives. State the formula as a relation or remove the decision.");
        }

        var rules = new Dictionary<(QType, Op, QType), QType>();
        neither = new Dictionary<(QType, Op, QType), (QType First, QType Second)>();
        foreach (var claim in given)
        {
            var expression = claim.Key;
            var results = claim.Value;
            var isDecided = decided.TryGetValue(expression, out var chosen);

            // The two sides of a conversion hold different numbers. An expression that is as much the one as the
            // other would, as either, be off by the factor between them wherever the other was meant: a wavelength
            // times a frequency, over the wavelength, would come back as an angular velocity. Two kinds of their own
            // hold the same number and cannot be relabelled, so a curvature times an arc, over the arc, would come
            // back as an angular wavenumber and stay one. Such an expression is neither and no operator, as one over
            // a time is none, and no decision chooses. A decision is for a quantity and a plain one beside it, as a
            // ratio is beside an angle.
            if (Apart(results) is (QType, QType) apart)
            {
                if (isDecided)
                    throw new InvalidOperationException(
                        $"{expression.Item1} {expression.Item2} {expression.Item3} is decided as {chosen}, and a relation " +
                        $"gives {(apart.Item1 == chosen ? apart.Item2 : apart.Item1)}. Nothing chooses between the two sides " +
                        "of a conversion, or between two kinds of quantity of their own: remove the decision, and the " +
                        "expression is no operator.");

                neither.Add(expression, apart);
                continue;
            }

            if (!isDecided && results.Count > 1)
                throw new InvalidOperationException(
                    $"{expression.Item1} {expression.Item2} {expression.Item3} gives both {results[0]} and {results[1]}. " +
                    "Decide which one it is in PhysicsDefinitions.Decided.");

            rules.Add(expression, isDecided ? chosen : results[0]);
        }

        return rules;
    }

    private static IEnumerable<Relation> AllRelations()
    {
        foreach (var domain in Domains)
        {
            yield return new Relation(QType.Power, domain.Effort, domain.Flow);
            foreach (var relation in Optional(domain.Energy, domain.Effort, domain.Displacement)) yield return relation;
            foreach (var relation in Optional(domain.Momentum, domain.Effort, QType.Time)) yield return relation;
            foreach (var relation in Optional(domain.Displacement, domain.Flow, QType.Time)) yield return relation;
            foreach (var relation in Optional(domain.Effort, domain.Resistance, domain.Flow)) yield return relation;
            foreach (var relation in Optional(domain.Flow, domain.Conductance, domain.Effort)) yield return relation;
            foreach (var relation in Optional(domain.Displacement, domain.Capacitance, domain.Effort)) yield return relation;
            foreach (var relation in Optional(domain.Momentum, domain.Inertia, domain.Flow)) yield return relation;
            // Twice the energy stored in the inertia: m·v² in translation, I·ω² in rotation.
            foreach (var relation in Optional(QType.Energy, domain.Momentum, domain.Flow)) yield return relation;
            foreach (var relation in Optional(domain.Flow, domain.FlowRate, QType.Time)) yield return relation;
            foreach (var relation in Optional(domain.Effort, domain.Inertia, domain.FlowRate)) yield return relation;

            // What turns or swings steadily changes by its own size times the angular velocity ω, so each
            // "per time" above has its "times ω": the peak current of a swinging charge, the pull that keeps
            // a momentum on a circle. In rotation ω is the flow itself and the two could not be told apart.
            if (domain.Flow == QType.AngularVelocity) continue;
            foreach (var relation in Optional(domain.Effort, domain.Momentum, QType.AngularVelocity)) yield return relation;
            foreach (var relation in Optional(domain.Flow, domain.Displacement, QType.AngularVelocity)) yield return relation;
            foreach (var relation in Optional(domain.FlowRate, domain.Flow, QType.AngularVelocity)) yield return relation;
            // What an inertia and a capacitance are to a flow that swings is a reactance and a susceptance, not the
            // resistance that turns power to heat: X = ω·L and B = ω·C, with U = X·I and I = B·U for the magnitudes.
            foreach (var relation in Optional(domain.Reactance, domain.Inertia, QType.AngularVelocity)) yield return relation;
            foreach (var relation in Optional(domain.Susceptance, domain.Capacitance, QType.AngularVelocity)) yield return relation;
            foreach (var relation in Optional(domain.Effort, domain.Reactance, domain.Flow)) yield return relation;
            foreach (var relation in Optional(domain.Flow, domain.Susceptance, domain.Effort)) yield return relation;
        }

        // The power is the same on both sides of a bridge, so what the modulus multiplies on one side
        // it divides on the other.
        foreach (var bridge in Bridges)
        {
            foreach (var relation in Optional(bridge.High.Effort, bridge.Low.Effort, bridge.Modulus)) yield return relation;
            foreach (var relation in Optional(bridge.High.Momentum, bridge.Low.Momentum, bridge.Modulus)) yield return relation;
            foreach (var relation in Optional(bridge.Low.Flow, bridge.High.Flow, bridge.Modulus)) yield return relation;
            foreach (var relation in Optional(bridge.Low.FlowRate, bridge.High.FlowRate, bridge.Modulus)) yield return relation;
            foreach (var relation in Optional(bridge.Low.Displacement, bridge.High.Displacement, bridge.Modulus)) yield return relation;
        }

        foreach (var relation in Relations)
            yield return relation;
    }

    // A domain does not have every role: hydraulics has no named momentum. A relation with a missing role is skipped.
    private static IEnumerable<Relation> Optional(QType? result, QType? left, QType? right)
    {
        if (result.HasValue && left.HasValue && right.HasValue)
            yield return new Relation(result.Value, left.Value, right.Value);
    }

    private static IEnumerable<((QType, Op, QType) Expression, QType Result)> Expressions(Relation relation)
    {
        yield return ((relation.Left, Op.Multiply, relation.Right), relation.Result);
        yield return ((relation.Right, Op.Multiply, relation.Left), relation.Result);
        yield return ((relation.Result, Op.Divide, relation.Left), relation.Right);
        yield return ((relation.Result, Op.Divide, relation.Right), relation.Left);
    }

    // The first two of the results that nothing can choose between, or null where a decision can.
    private static (QType, QType)? Apart(List<QType> results)
    {
        for (var first = 0; first < results.Count; first++)
            for (var second = first + 1; second < results.Count; second++)
                if (CannotBeDecided(results[first], results[second]))
                    return (results[first], results[second]);

        return null;
    }

    private static bool CannotBeDecided(QType first, QType second) =>
        (SideOf(first) is QType one && SideOf(second) is QType other
            && (Conversions.ContainsKey((one, other)) || Conversions.ContainsKey((other, one))))
        || (NotRelabellable.Contains(first) && NotRelabellable.Contains(second));

    // The side of a conversion that a quantity is, or is another name of: a decay constant is relabelled as a
    // frequency with the same number, so it is no more an angular velocity than the frequency is.
    private static QType? SideOf(QType type)
    {
        foreach (var conversion in Conversions.Keys)
            foreach (var side in new[] { conversion.Source, conversion.Target })
                if (side == type || (Dimensions[side].Equals(Dimensions[type])
                    && !NotRelabellable.Contains(side) && !NotRelabellable.Contains(type)))
                    return side;

        return null;
    }
}
