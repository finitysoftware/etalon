using System.Reflection;
using Etalon.Tests.Shared;

namespace Etalon.Tests.Snapshots;

/// <summary>
/// A known limit, measured. Each operator is a formula that holds, and a quantity that is neither side of a
/// conversion does not remember which side it came from: a frequency times a length is a velocity, and that velocity
/// over a time and over the same length is an angular acceleration. So a chain of operators whose operands cancel
/// can end on the other side of a conversion from the one it started on, with a number that is 2π off. No rule on
/// one operator closes this. The chains of four operators are listed, so that a new relation which adds one is seen.
/// </summary>
[TestFixture]
public class ChainsAcrossAConversionTests
{
    private const int Operators = 4;

    [Test]
    public void ChainsWhoseOperandsCancelAndThatEndAcrossAConversion_AreTheApprovedOnes()
    {
        var steps = Steps();
        var conversions = Conversions();
        var chains = new List<string>();
        foreach (var start in conversions.Select(pair => pair.From).Distinct())
            Follow(start, start, new Dictionary<Type, int>(), new List<string> { start.Name }, steps, conversions, chains);
        var found = chains.Order(StringComparer.Ordinal).ToArray();
        var approved = ApprovedList.Read("ChainsAcrossAConversion.approved.txt", found);

        var missingFromFile = string.Join(Environment.NewLine, found.Except(approved));
        var goneFromTheLibrary = string.Join(Environment.NewLine, approved.Except(found));

        Assert.Multiple(() =>
        {
            Assert.That(missingFromFile, Is.Empty, "A chain the operators allow that is not in ChainsAcrossAConversion.approved.txt");
            Assert.That(goneFromTheLibrary, Is.Empty, "In ChainsAcrossAConversion.approved.txt but no longer a chain");
        });
    }

    // Every operator with a quantity on its right, by the type on its left. A ratio and a number are left out as
    // operands: they scale, and a chain through a scaling is not two formulas that disagree.
    private static ILookup<Type, (string Symbol, Type Operand, Type Result)> Steps() =>
        QuantityTypes.All
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .Where(method => method.Name is "op_Multiply" or "op_Division")
            .Select(method => (method, parameters: method.GetParameters()))
            .Where(item => QuantityTypes.All.Contains(item.parameters[1].ParameterType) && item.parameters[1].ParameterType != typeof(Etalon.Quantities.Ratio))
            .ToLookup(
                item => item.parameters[0].ParameterType,
                item => (item.method.Name == "op_Multiply" ? "*" : "/", item.parameters[1].ParameterType, item.method.ReturnType));

    private static HashSet<(Type From, Type To)> Conversions() =>
        QuantityTypes.All
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            .Where(method => method.Name.StartsWith("To", StringComparison.Ordinal) && method.GetParameters().Length == 0)
            .Where(method => QuantityTypes.All.Contains(method.ReturnType))
            .Select(method => (method.DeclaringType!, method.ReturnType))
            .ToHashSet();

    private static void Follow(
        Type start, Type current, Dictionary<Type, int> balance, List<string> written,
        ILookup<Type, (string Symbol, Type Operand, Type Result)> steps, HashSet<(Type From, Type To)> conversions,
        List<string> chains)
    {
        var taken = (written.Count - 1) / 2;
        if (taken > 0 && balance.Values.All(count => count == 0) && conversions.Contains((start, current)))
            chains.Add($"{string.Join(" ", written)} -> {current.Name}");
        if (taken == Operators) return;

        foreach (var (symbol, operand, result) in steps[current])
        {
            var before = balance.GetValueOrDefault(operand);
            balance[operand] = before + (symbol == "*" ? 1 : -1);
            // What is still open must be closable in the operators that are left.
            if (balance.Values.Sum(Math.Abs) <= Operators - taken - 1)
            {
                written.Add(symbol);
                written.Add(operand.Name);
                Follow(start, result, balance, written, steps, conversions, chains);
                written.RemoveRange(written.Count - 2, 2);
            }

            balance[operand] = before;
        }
    }
}
