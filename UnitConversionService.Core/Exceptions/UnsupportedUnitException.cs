namespace UnitConversionService.Core;

/// <summary>
/// Unsupported Unit Exception
/// </summary>
public class UnsupportedUnitException : Exception
{
    /// <summary>
    /// Unsupported Unit Exception
    /// </summary>
    /// <param name="category"></param>
    /// <param name="unit"></param>
    public UnsupportedUnitException(string category, string unit)
        : base($"Unsupported unit '{unit}' for category '{category}'.")
    {
    }
}
