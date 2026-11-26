using Etalon.Quantities;

namespace Etalon.Tests.Shared;

[TestFixture]
public class QuantityInterfaceTests
{
    [Test]
    public void Value_IsReadableThroughTheInterface()
    {
        IPhysicalQuantity quantity = Length.FromMeters(5);

        var value = quantity.Value;

        Assert.That(value, Is.EqualTo(5.0));
    }

    [Test]
    public void UnitSymbol_IsReadableThroughTheInterface()
    {
        IPhysicalQuantity quantity = Length.FromMeters(5);

        var unitSymbol = quantity.UnitSymbol;

        Assert.That(unitSymbol, Is.EqualTo("m"));
    }

    [Test]
    public void BaseFormula_IsReadableThroughTheInterface()
    {
        IPhysicalQuantity quantity = Length.FromMeters(5);

        var baseFormula = quantity.BaseFormula;

        Assert.That(baseFormula, Is.EqualTo("m"));
    }

    [Test]
    public void GenericInterface_TakesTheQuantityItselfAsItsType()
    {
        IPhysicalQuantity<Length> quantity = Length.FromMeters(5);

        var value = quantity.Value;

        Assert.That(value, Is.EqualTo(5.0));
    }

    [Test]
    public void EveryPublicMember_SaysWhetherItTakesOrGivesNull()
    {
        var context = new System.Reflection.NullabilityInfoContext();
        var flags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance
            | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.DeclaredOnly;
        var silent = new List<string>();

        foreach (var type in typeof(Length).Assembly.GetExportedTypes())
        {
            // What the compiler writes for a record, such as its ToString, carries no annotation and is not ours to give one.
            var written = type.GetMethods(flags)
                .Where(method => !method.IsDefined(typeof(System.Runtime.CompilerServices.CompilerGeneratedAttribute), false));
            foreach (var method in written)
            {
                if (IsSilent(context.Create(method.ReturnParameter))) silent.Add($"{type.Name}.{method.Name}: return");
                silent.AddRange(method.GetParameters()
                    .Where(parameter => IsSilent(context.Create(parameter)))
                    .Select(parameter => $"{type.Name}.{method.Name}: {parameter.Name}"));
            }

            silent.AddRange(type.GetProperties(flags)
                .Where(property => IsSilent(context.Create(property)))
                .Select(property => $"{type.Name}.{property.Name}"));
        }

        Assert.That(silent.Distinct(), Is.Empty);
    }

    // A reference that carries no annotation: neither "may be null" nor "is not null".
    private static bool IsSilent(System.Reflection.NullabilityInfo info) =>
        !info.Type.IsValueType && !info.Type.IsGenericParameter && !info.Type.IsByRef
        && info.ReadState == System.Reflection.NullabilityState.Unknown && info.WriteState == System.Reflection.NullabilityState.Unknown;
}
