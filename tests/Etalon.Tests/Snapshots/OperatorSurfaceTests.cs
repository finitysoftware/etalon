using System.Reflection;
using Etalon.Quantities;
using Etalon.Tests.Shared;

namespace Etalon.Tests.Snapshots;

[TestFixture]
public class OperatorSurfaceTests
{
    [Test]
    public void Operators_AreTheApprovedOnes()
    {
        var symbols = new Dictionary<string, string> { ["op_Multiply"] = "*", ["op_Division"] = "/" };
        var methods = QuantityTypes.All
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            .ToArray();
        var operators = methods
            .Where(method => symbols.ContainsKey(method.Name))
            .Select(method => (method, parameters: method.GetParameters()))
            .Where(item => QuantityTypes.All.Contains(item.parameters[1].ParameterType))
            .Where(item => QuantityTypes.All.Contains(item.parameters[0].ParameterType)
                || (item.parameters[0].ParameterType == typeof(double) && item.method.Name == "op_Division"))
            .Select(item => $"{item.parameters[0].ParameterType.Name} {symbols[item.method.Name]} {item.parameters[1].ParameterType.Name} -> {item.method.ReturnType.Name}");
        var derivations = methods
            .Where(method => !method.IsStatic && method.GetParameters().Length == 0 && QuantityTypes.All.Contains(method.ReturnType))
            .Where(method => method.Name is "Pow2" or "Pow3" or "Sqrt" || method.Name.StartsWith("As", StringComparison.Ordinal) || method.Name.StartsWith("To", StringComparison.Ordinal))
            .Select(method => $"{method.DeclaringType!.Name}.{method.Name}() -> {method.ReturnType.Name}");
        var surface = operators.Concat(derivations).Order(StringComparer.Ordinal).ToArray();
        var approved = ApprovedList.Read("Operators.approved.txt", surface);

        var missingFromFile = string.Join(Environment.NewLine, surface.Except(approved));
        var goneFromAssembly = string.Join(Environment.NewLine, approved.Except(surface));

        Assert.Multiple(() =>
        {
            Assert.That(missingFromFile, Is.Empty, "In the assembly but not in Operators.approved.txt");
            Assert.That(goneFromAssembly, Is.Empty, "In Operators.approved.txt but no longer in the assembly");
        });
    }

    [Test]
    public void Operators_GiveTheSameQuantityInTheRuntimeLayer()
    {
        var toRuntime = (Type type, double value) => (PhysicalQuantity)type.GetMethod("op_Implicit", new[] { type })!
            .Invoke(null, new[] { type.GetMethod("FromSI")!.Invoke(null, new object[] { value }) })!;
        var operators = QuantityTypes.All
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .Where(method => method.Name is "op_Multiply" or "op_Division")
            .Where(method => method.GetParameters().All(parameter => QuantityTypes.All.Contains(parameter.ParameterType)));

        var disagreements = operators
            .Select(method =>
            {
                var left = toRuntime(method.GetParameters()[0].ParameterType, 6);
                var right = toRuntime(method.GetParameters()[1].ParameterType, 3);
                var runtime = method.Name == "op_Multiply" ? left * right : left / right;
                var typed = method.ReturnType == typeof(double) ? PhysicalQuantityType.Dimensionless : toRuntime(method.ReturnType, 1).Type;
                return (method, runtime, typed);
            })
            .Where(item => (item.runtime.Type, item.runtime.Exponent) != (item.typed, 1))
            .Select(item => $"{item.method.GetParameters()[0].ParameterType.Name} {item.method.Name} {item.method.GetParameters()[1].ParameterType.Name}: typed {item.typed}, runtime {item.runtime.Type}^{item.runtime.Exponent}");

        Assert.That(string.Join(Environment.NewLine, disagreements), Is.Empty);
    }
}
