namespace UnitConversionService.Core;

/// <summary>
/// Conversion Result object
/// </summary>
/// <param name="Category"></param>
/// <param name="FromUnit"></param>
/// <param name="ToUnit"></param>
/// <param name="InputValue"></param>
/// <param name="ConvertedValue"></param>
public record ConversionResult(
    string Category,
    string FromUnit,
    string ToUnit,
    double InputValue,
    double ConvertedValue);
