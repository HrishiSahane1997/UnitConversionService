namespace UnitConversionService.Core;

public class TimeUnitConverter : LinearUnitConverterBase
{
    /// <summary>
    /// Time unit converter
    /// </summary>
    public TimeUnitConverter()
        : base(
            "time",
            "s",
            new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
            {
                { "ms", 0.001 },
                { "s", 1.0 },
                { "min", 60.0 },
                { "hr", 3600.0 },
                { "day", 86400.0 }
            })
    {
    }
}