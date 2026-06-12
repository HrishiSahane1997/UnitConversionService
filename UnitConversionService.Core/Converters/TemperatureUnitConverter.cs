namespace UnitConversionService.Core;

/// <summary>
/// Implementation for Temperature Unit Converter
/// </summary>
public class TemperatureUnitConverter : IUnitConverter
{
    private static readonly string[] Units = ["c", "f", "k"];

    /// <inheritdoc cref="IUnitConverter.Category" />
    public string Category => "temperature";

    /// <inheritdoc cref="IUnitConverter.GetSupportedUnits()" />
    public IReadOnlyCollection<string> GetSupportedUnits() => Units;

    /// <inheritdoc cref="IUnitConverter.Convert(double, string, string)" />
    public double Convert(double value, string fromUnit, string toUnit)
    {
        var normalizedFrom = fromUnit.Trim().ToLowerInvariant();
        var normalizedTo = toUnit.Trim().ToLowerInvariant();

        if (!Units.Contains(normalizedFrom))
        {
            throw new UnsupportedUnitException(Category, fromUnit);
        }

        if (!Units.Contains(normalizedTo))
        {
            throw new UnsupportedUnitException(Category, toUnit);
        }

        // Normalize through Kelvin to keep all temperature mappings consistent.
        var kelvin = normalizedFrom switch
        {
            "c" => value + 273.15d,
            "f" => (value - 32d) * (5d / 9d) + 273.15d,
            "k" => value,
            _ => throw new UnsupportedUnitException(Category, fromUnit)
        };

        return normalizedTo switch
        {
            "c" => kelvin - 273.15d,
            "f" => (kelvin - 273.15d) * (9d / 5d) + 32d,
            "k" => kelvin,
            _ => throw new UnsupportedUnitException(Category, toUnit)
        };
    }
}
