using System.Text.RegularExpressions;

namespace Etalon.WpfDemo.Models.Units;

// One unit of a quantity. Its name is that of the readback property, and of the factory method without "From":
// Millivolts, DegreesCelsius.
public sealed partial record Unit(string Name, string Symbol)
{
    public string Title => Words(Name);
    public string Caption => Symbol.Length == 0 ? Title : $"{Symbol}  ·  {Title}";

    // "DegreesCelsius" as "Degrees Celsius".
    public static string Words(string name) => WordStart().Replace(name, " ");

    [GeneratedRegex("(?<=[a-z])(?=[A-Z])")]
    private static partial Regex WordStart();
}
