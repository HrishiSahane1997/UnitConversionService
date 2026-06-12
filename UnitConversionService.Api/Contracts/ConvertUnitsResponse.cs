namespace UnitConversionService.Api;

/// <summary>
/// Response object for Unit Conversion.
/// </summary>
public class ConvertUnitsResponse
{
    /// <summary>
    /// Gets or sets Category
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets From Unit
    /// </summary>
    public string FromUnit { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets To Unit
    /// </summary>
    public string ToUnit { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets Input Value
    /// </summary>
    public double InputValue { get; set; }

    /// <summary>
    /// Gets  or sets Converted Value
    /// </summary>
    public double ConvertedValue { get; set; }
}
