using Etalon.Quantities;

namespace Etalon.Tests.Snapshots;

[TestFixture]
public class PhysicalQuantityTypeTests
{
    [Test]
    public void EveryMember_KeepsItsApprovedNumber()
    {
        var members = Enum.GetValues<PhysicalQuantityType>().Select(type => $"{type} = {(int)type}");
        var approved = File.ReadAllLines(Path.Combine(TestContext.CurrentContext.TestDirectory, "Snapshots", "PhysicalQuantityTypes.approved.txt"));

        Assert.That(members, Is.EqualTo(approved));
    }
}
