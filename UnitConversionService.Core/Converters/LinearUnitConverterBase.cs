namespace UnitConversionService.Core;

/// <summary>
/// Implements <inheritdoc cref="IUnitConverter"/>
/// </summary>
public class LinearUnitConverterBase : IUnitConverter
{
    private readonly Dictionary<string, double> _factorToBase;

    /// <summary>
    /// Initializes new instance of <see cref="LinearUnitConverterBase"/> class.
    /// </summary>
    /// <param name="category"></param>
    /// <param name="baseUnit"></param>
    /// <param name="factorToBase"></param>
    public LinearUnitConverterBase(string category, string baseUnit, IDictionary<string, double> factorToBase)
    {
        Category = category;
        _factorToBase = new Dictionary<string, double>(factorToBase, StringComparer.OrdinalIgnoreCase)
        {
            [baseUnit] = 1d
        };
    }

    /// <inheritdoc cref="IUnitConverter.Category" />
    public string Category { get; }

    /// <inheritdoc cref="IUnitConverter.GetSupportedUnits()" />
    public IReadOnlyCollection<string> GetSupportedUnits() => _factorToBase.Keys.OrderBy(x => x).ToArray();

    /// <inheritdoc cref="IUnitConverter.Convert(double, string, string)" />
    public double Convert(double value, string fromUnit, string toUnit)
    {
        if (!_factorToBase.TryGetValue(fromUnit, out var fromFactor))
        {
            throw new UnsupportedUnitException(Category, fromUnit);
        }

        if (!_factorToBase.TryGetValue(toUnit, out var toFactor))
        {
            throw new UnsupportedUnitException(Category, toUnit);
        }

        // Convert from source unit to category base unit, then from base to target.
        var baseValue = value * fromFactor;
        return baseValue / toFactor;
    }
}
