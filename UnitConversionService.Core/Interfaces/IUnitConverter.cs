namespace UnitConversionService.Core;

/// <summary>
/// Unit Converter
/// </summary>
public interface IUnitConverter
{
    /// <summary>
    /// Gets Unit Measurement Category
    /// </summary>
    string Category { get; }

    /// <summary>
    /// Get suppported unit list
    /// </summary>
    /// <returns></returns>
    IReadOnlyCollection<string> GetSupportedUnits();

    /// <summary>
    /// Conversion from one unit to another
    /// </summary>
    /// <param name="value"></param>
    /// <param name="fromUnit"></param>
    /// <param name="toUnit"></param>
    /// <returns></returns>
    double Convert(double value, string fromUnit, string toUnit);
}
