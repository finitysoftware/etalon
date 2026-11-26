using Etalon.Quantities;

// Ohm's law: V = I × R
var voltage = Voltage.FromVolts(10);
var resistance = Resistance.FromKiloohms(4.7);

var current = voltage / resistance;

Console.WriteLine($"Voltage:    {voltage}");
Console.WriteLine($"Resistance: {resistance}");
Console.WriteLine($"Current:    {current}");
Console.WriteLine($"Current:    {current.Milliamperes:F4} mA");

// Mechanical
var force = Force.FromNewtons(1000);
var area = Area.FromSquareMeters(0.01);
var pressure = force / area;
Console.WriteLine($"\n{force} / {area} = {pressure}");

// Conflict reinterpretation
var stress = pressure.AsStress();
Console.WriteLine($"Same value as stress: {stress}");
