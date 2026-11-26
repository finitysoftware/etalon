using System;
using System.Collections.Generic;
using System.Linq;
using static Etalon.Generator.SourceGenerator.PhysicsDefinitions;

namespace Etalon.Generator.SourceGenerator;

internal class OperatorInfo
{
    public string Symbol { get; }
    public QType Right { get; }
    public QType Result { get; }

    public OperatorInfo(string symbol, QType right, QType result)
    {
        Symbol = symbol;
        Right = right;
        Result = result;
    }
}

/// <summary>
/// The operators of the typed quantities, read from the rules. Besides them a quantity can only be scaled by a
/// ratio, which leaves it what it was unless a rule says otherwise.
/// </summary>
internal static class Operators
{
    public static Dictionary<QType, List<OperatorInfo>> All()
    {
        var operators = Dimensions.Keys
            .Where(type => type != QType.Dimensionless)
            .ToDictionary(type => type, _ => new List<OperatorInfo>());

        foreach (var expression in RulesAndRatioScaling())
        {
            var (left, op, right) = expression.Key;
            // A number over a quantity has no struct to live on, and a quantity over itself is emitted apart.
            if (left == QType.Dimensionless || (op == Op.Divide && left == right)) continue;
            operators[left].Add(new OperatorInfo(op == Op.Multiply ? "*" : "/", right, expression.Value));
        }

        return operators;
    }

    private static Dictionary<(QType, Op, QType), QType> RulesAndRatioScaling()
    {
        var expressions = new Dictionary<(QType, Op, QType), QType>(Rules);
        foreach (var type in Dimensions.Keys.Where(type => type != QType.Dimensionless && !IsAffine(type)))
        {
            TryAdd(expressions, (type, Op.Multiply, QType.Ratio), type);
            TryAdd(expressions, (QType.Ratio, Op.Multiply, type), type);
            TryAdd(expressions, (type, Op.Divide, QType.Ratio), type);
        }

        return expressions;
    }

    private static void TryAdd(Dictionary<(QType, Op, QType), QType> expressions, (QType, Op, QType) expression, QType result)
    {
        if (!expressions.ContainsKey(expression)) expressions.Add(expression, result);
    }

    public static QType? Reciprocal(QType type) => Reciprocal(type, Reciprocals);

    public static QType? Reciprocal(QType type, IEnumerable<(QType Of, QType Is)> reciprocals)
    {
        var stated = reciprocals.Where(pair => pair.Of == type).ToList();
        if (stated.Count > 1)
            throw new InvalidOperationException(
                $"One over {type} is stated twice, as {stated[0].Is} and as {stated[1].Is}. It is one quantity.");

        foreach (var (of, reciprocal) in stated)
        {
            if (!(Dimensions[of] * Dimensions[reciprocal]).Equals(new DimensionalFormula()))
                throw new InvalidOperationException(
                    $"{of} and {reciprocal} are not one over the other: the units do not match.");

            return reciprocal;
        }

        return null;
    }

    public static QType SameTypeQuotient(QType type) =>
        Rules.TryGetValue((type, Op.Divide, type), out var result) ? result : QType.Dimensionless;

    public static List<QType> GetConflictSiblings(QType type)
    {
        var formula = Dimensions[type];
        return Dimensions
            .Where(kvp => kvp.Value.Equals(formula) && kvp.Key != type && kvp.Key != QType.Dimensionless)
            .Where(kvp => !NotRelabellable.Contains(type) && !NotRelabellable.Contains(kvp.Key))
            .Select(kvp => kvp.Key)
            .ToList();
    }

    /// <summary>The quantity a relation with two equal operands gives: Area = Length × Length.</summary>
    public static QType? Square(QType type) => Product(type, type);

    /// <summary>The square times the quantity once more: Volume = Area × Length.</summary>
    public static QType? Cube(QType type) => Square(type) is QType square ? Product(square, type) : null;

    public static QType? SquareRoot(QType type) =>
        Rules
            .Where(rule => rule.Key.Item2 == Op.Multiply && rule.Key.Item1 == rule.Key.Item3 && rule.Value == type)
            .Select(rule => (QType?)rule.Key.Item1)
            .FirstOrDefault();

    private static QType? Product(QType left, QType right) =>
        Rules.TryGetValue((left, Op.Multiply, right), out var result) ? result : null;
}
