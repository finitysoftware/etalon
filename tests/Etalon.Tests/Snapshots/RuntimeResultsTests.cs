using Etalon.Quantities;

namespace Etalon.Tests.Snapshots;

[TestFixture]
public class RuntimeResultsTests
{
    // Under a culture whose minus sign is not the ASCII one, so that the list does not depend on the machine it is
    // compared or approved on.
    [Test]
    [SetCulture("sv-SE")]
    public void EveryProductAndQuotientOfTwoQuantities_GivesTheApprovedResult()
    {
        var types = Enum.GetValues<PhysicalQuantityType>();
        var results = (
            from left in types
            from right in types
            from op in new[] { "*", "/" }
            let result = Resolved(left, op, right)
            where result is not null
            select $"{left} {op} {right} -> {result}").Order(StringComparer.Ordinal).ToArray();
        var approved = ApprovedList.Read("RuntimeResults.approved.txt", results);

        var missingFromFile = string.Join(Environment.NewLine, results.Except(approved));
        var goneFromTheLayer = string.Join(Environment.NewLine, approved.Except(results));

        Assert.Multiple(() =>
        {
            Assert.That(missingFromFile, Is.Empty, "Resolved by the runtime layer but not in RuntimeResults.approved.txt");
            Assert.That(goneFromTheLayer, Is.Empty, "In RuntimeResults.approved.txt but no longer resolved by the runtime layer");
        });
    }

    // What the runtime layer names a product or a quotient, or null where it refuses it.
    private static string? Resolved(PhysicalQuantityType left, string op, PhysicalQuantityType right)
    {
        var first = new PhysicalQuantity(6, left);
        var second = new PhysicalQuantity(3, right);

        try
        {
            var result = op == "*" ? first * second : first / second;
            return result.Exponent == 1 ? $"{result.Type}" : FormattableString.Invariant($"{result.Type}^{result.Exponent}");
        }
        catch (InvalidOperationException)
        {
            return null;
        }
    }
}
