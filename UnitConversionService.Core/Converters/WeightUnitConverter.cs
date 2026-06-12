namespace UnitConversionService.Core;

public class WeightUnitConverter : LinearUnitConverterBase
{
    /// <summary>
    /// Weight unit converter
    /// </summary>
    /// </summary>
    public WeightUnitConverter()
        : base(
            "weight",
            "kg",
            new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
            {
            { "mg", 0.000001 },
            { "g", 0.001 },
            { "kg", 1.0 },
            { "lb", 0.45359237 },
            { "ton", 1000.0 }
            })
    {
    }
}
