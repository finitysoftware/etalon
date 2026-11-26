namespace Etalon.Tests.Shared;

[TestFixture]
public class SuiteStructureTests
{
    [Test]
    public void EveryQuantity_HasItsTestClass()
    {
        var testAssembly = typeof(SuiteStructureTests).Assembly;

        var missing = QuantityTypes.All
            .Where(type => testAssembly.GetType($"Etalon.Tests.Quantities.{type.Name}Tests") is null)
            .Select(type => type.Name)
            .ToArray();

        Assert.That(missing, Is.Empty);
    }
}
