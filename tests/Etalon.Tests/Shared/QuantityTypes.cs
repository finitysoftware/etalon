using Etalon.Quantities;

namespace Etalon.Tests.Shared;

public static class QuantityTypes
{
    public static IReadOnlyList<Type> All { get; } = typeof(IPhysicalQuantity).Assembly
        .GetExportedTypes()
        .Where(type => type.GetInterfaces().Any(implemented =>
            implemented.IsGenericType && implemented.GetGenericTypeDefinition() == typeof(IPhysicalQuantity<>)))
        .ToArray();
}
