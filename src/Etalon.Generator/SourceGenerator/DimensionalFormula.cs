namespace Etalon.Generator.SourceGenerator;

internal readonly struct DimensionalFormula : System.IEquatable<DimensionalFormula>
{
    public readonly int Mass, Length, Time, Current, Temperature, Amount, Luminous;

    public DimensionalFormula(
        int mass = 0, int length = 0, int time = 0,
        int current = 0, int temperature = 0,
        int amount = 0, int luminous = 0)
    {
        Mass = mass; Length = length; Time = time;
        Current = current; Temperature = temperature;
        Amount = amount; Luminous = luminous;
    }

    public static DimensionalFormula operator *(DimensionalFormula a, DimensionalFormula b) =>
        new DimensionalFormula(a.Mass + b.Mass, a.Length + b.Length, a.Time + b.Time,
            a.Current + b.Current, a.Temperature + b.Temperature,
            a.Amount + b.Amount, a.Luminous + b.Luminous);

    public static DimensionalFormula operator /(DimensionalFormula a, DimensionalFormula b) =>
        new DimensionalFormula(a.Mass - b.Mass, a.Length - b.Length, a.Time - b.Time,
            a.Current - b.Current, a.Temperature - b.Temperature,
            a.Amount - b.Amount, a.Luminous - b.Luminous);

    public DimensionalFormula Power(int exponent) =>
        new DimensionalFormula(Mass * exponent, Length * exponent, Time * exponent,
            Current * exponent, Temperature * exponent,
            Amount * exponent, Luminous * exponent);

    public bool Equals(DimensionalFormula o) =>
        Mass == o.Mass && Length == o.Length && Time == o.Time &&
        Current == o.Current && Temperature == o.Temperature &&
        Amount == o.Amount && Luminous == o.Luminous;

    public override bool Equals(object? obj) => obj is DimensionalFormula o && Equals(o);

    public override int GetHashCode()
    {
        unchecked
        {
            int h = 17;
            h = h * 31 + Mass; h = h * 31 + Length; h = h * 31 + Time;
            h = h * 31 + Current; h = h * 31 + Temperature;
            h = h * 31 + Amount; h = h * 31 + Luminous;
            return h;
        }
    }

    public override string ToString()
    {
        var parts = new System.Collections.Generic.List<string>();
        if (Mass != 0) parts.Add($"M{Exp(Mass)}");
        if (Length != 0) parts.Add($"L{Exp(Length)}");
        if (Time != 0) parts.Add($"T{Exp(Time)}");
        if (Current != 0) parts.Add($"I{Exp(Current)}");
        if (Temperature != 0) parts.Add("Θ" + Exp(Temperature));
        if (Amount != 0) parts.Add($"N{Exp(Amount)}");
        if (Luminous != 0) parts.Add($"J{Exp(Luminous)}");
        return parts.Count == 0 ? "1" : string.Join("·", parts);
    }

    private static string Exp(int e) => e == 1 ? "" : "^" + e.ToString(System.Globalization.CultureInfo.InvariantCulture);
}