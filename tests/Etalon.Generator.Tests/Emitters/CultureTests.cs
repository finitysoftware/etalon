using System.Globalization;
using Etalon.Generator.SourceGenerator;

namespace Etalon.Generator.Tests.Emitters;

[TestFixture]
public class CultureTests
{
    [Test]
    public void UnitConversion_IsEmittedTheSameUnderTheTurkishCulture()
    {
        var invariant = Under(CultureInfo.InvariantCulture, UnitConversionEmitter.Emit);

        var turkish = Under(new CultureInfo("tr-TR"), UnitConversionEmitter.Emit);

        Assert.That(turkish, Is.EqualTo(invariant));
    }

    [Test]
    public void UnitName_StartsWithTheSameCapitalUnderTheTurkishCulture()
    {
        var name = Under(new CultureInfo("tr-TR"), () => CodeEmitter.PrefixedName("", "inches"));

        Assert.That(name, Is.EqualTo("Inches"));
    }

    private static string Under(CultureInfo culture, Func<string> emit)
    {
        var before = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = culture;
        try
        {
            return emit();
        }
        finally
        {
            CultureInfo.CurrentCulture = before;
        }
    }
}
