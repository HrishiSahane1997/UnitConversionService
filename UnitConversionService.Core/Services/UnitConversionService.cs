namespace UnitConversionService.Core;

/// <summary>
/// Implementation for <inheritdoc cref="IUnitConversionService"/>
/// </summary>
public class UnitConversionService : IUnitConversionService
{
    private readonly IReadOnlyDictionary<string, IUnitConverter> _converters;

    /// Initialization of class <inheritdoc cref="UnitConversionService"/>
    public UnitConversionService(IEnumerable<IUnitConverter> converters)
    {
        _converters = converters.ToDictionary(c => c.Category, StringComparer.OrdinalIgnoreCase);
    }

    /// <inheritdoc cref="IUnitConversionService.Convert(ConversionRequest)" />
    public ConversionResult Convert(ConversionRequest request)
    {
        if (!_converters.TryGetValue(request.Category, out var converter))
        {
            throw new UnsupportedCategoryException(request.Category);
        }

        var result = converter.Convert(request.Value, request.FromUnit, request.ToUnit);
        return new ConversionResult(request.Category, request.FromUnit, request.ToUnit, request.Value, result);
    }

    /// <inheritdoc cref="IUnitConversionService.GetSupportedCategories()" />
    public IReadOnlyCollection<string> GetSupportedCategories() => _converters.Keys.OrderBy(x => x).ToArray();

    /// <inheritdoc cref="IUnitConversionService.GetSupportedUnits(string)" />
    public IReadOnlyCollection<string> GetSupportedUnits(string category)
    {
        if (!_converters.TryGetValue(category, out var converter))
        {
            throw new UnsupportedCategoryException(category);
        }

        return converter.GetSupportedUnits();
    }
}
