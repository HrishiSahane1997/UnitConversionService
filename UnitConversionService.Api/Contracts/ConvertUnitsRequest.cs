using System.ComponentModel.DataAnnotations;

namespace UnitConversionService.Api;

/// <summary>
/// Request Object for Unit Conversion
/// </summary>
public class ConvertUnitsRequest
{
    /// <summary>
    /// gets or sets Category
    /// </summary>
    [Required]
    public string Category { get; init; } = string.Empty;

    /// <summary>
    /// Gets or sets From Unit 
    /// </summary>
    [Required]
    public string FromUnit { get; init; } = string.Empty;

    /// <summary>
    /// Gets or sets To Unit 
    /// </summary>
    [Required]
    public string ToUnit { get; init; } = string.Empty;

    /// <summary>
    /// Gets or sets Value
    /// </summary>
    public double Value { get; init; }
}
