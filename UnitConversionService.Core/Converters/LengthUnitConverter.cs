namespace UnitConversionService.Core;

/// <summary>
/// Length Unit Converter
/// </summary>
public class LengthUnitConverter : LinearUnitConverterBase
{
    /// <summary>
    /// Lenght Unit COnverter
    /// </summary>
    public LengthUnitConverter()
    : base(
        "length",
        "m",
        new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
        {
            { "mm", 0.001 },
            { "cm", 0.01 },
            { "m", 1.0 },
            { "km", 1000.0 },
            { "in", 0.0254 },
            { "ft", 0.3048 },
            { "yd", 0.9144 },
            { "mi", 1609.344 }
        })
    {
    }
}
