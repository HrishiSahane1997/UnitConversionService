namespace UnitConversionService.Core;

/// <summary>
/// Unit Conversion Service
/// </summary>
public interface IUnitConversionService
{
    /// <summary>
    /// Convert the data.
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    ConversionResult Convert(ConversionRequest request);

    /// <summary>
    /// Get supported Categories for the request.
    /// </summary>
    /// <returns></returns>
    IReadOnlyCollection<string> GetSupportedCategories();

    /// <summary>
    /// Get supported units for the request.
    /// </summary>
    /// <param name="category"></param>
    /// <returns></returns>
    IReadOnlyCollection<string> GetSupportedUnits(string category);
}
