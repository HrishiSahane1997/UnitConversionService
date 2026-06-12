namespace UnitConversionService.Core;

/// <summary>
/// Conversion Request object
/// </summary>
/// <param name="Category"></param>
/// <param name="FromUnit"></param>
/// <param name="ToUnit"></param>
/// <param name="Value"></param>
public record ConversionRequest(
    string Category,
    string FromUnit,
    string ToUnit,
    double Value);
