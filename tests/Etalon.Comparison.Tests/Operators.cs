using System.Reflection;

namespace Etalon.Comparison.Tests;

/// <summary>
/// The operators the compiler would find between two types. An expression with no such operator does not compile, and
/// a test cannot write it, so its absence is read from the operators each type declares.
/// </summary>
public static class Operators
{
    public static Type? Product(Type left, Type right) => ResultOf("op_Multiply", left, right);

    public static Type? Quotient(Type left, Type right) => ResultOf("op_Division", left, right);

    public static Type? Sum(Type left, Type right) => ResultOf("op_Addition", left, right);

    public static Type? Difference(Type left, Type right) => ResultOf("op_Subtraction", left, right);

    public static bool Converts(Type from, Type to) =>
        from.GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Concat(to.GetMethods(BindingFlags.Public | BindingFlags.Static))
            .Any(method => method.Name is "op_Implicit" or "op_Explicit"
                && method.ReturnType == to
                && method.GetParameters() is [var parameter] && parameter.ParameterType == from);

    /// <summary>Every operator <c>*</c> and <c>/</c> whose operands and result are all quantities.</summary>
    public static IReadOnlyList<MethodInfo> BetweenQuantities(IEnumerable<Type> quantities)
    {
        var set = quantities.ToHashSet();

        return set
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .Where(method => method.Name is "op_Multiply" or "op_Division")
            .Where(method => set.Contains(method.ReturnType)
                && method.GetParameters().All(parameter => set.Contains(parameter.ParameterType)))
            .ToArray();
    }

    private static Type? ResultOf(string name, Type left, Type right) =>
        left.GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Concat(right.GetMethods(BindingFlags.Public | BindingFlags.Static))
            .FirstOrDefault(method => method.Name == name
                && method.GetParameters() is [var first, var second]
                && first.ParameterType == left && second.ParameterType == right)
            ?.ReturnType;
}
