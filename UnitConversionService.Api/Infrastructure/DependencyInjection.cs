using UnitConversionService.Core;

namespace UnitConversionService.Api;

/// <summary>
/// Extension class for Dependency Injection
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Register Services and their Lifecycle scope.
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    public static IServiceCollection AddConversionServices(this IServiceCollection services)
    {
        services.AddSingleton<IUnitConverter, LengthUnitConverter>();
        services.AddSingleton<IUnitConverter, TemperatureUnitConverter>();
        services.AddSingleton<IUnitConverter, TimeUnitConverter>();
        services.AddSingleton<IUnitConverter, WeightUnitConverter>();
        services.AddSingleton<IUnitConversionService, UnitConversionService.Core.UnitConversionService>();
        return services;
    }
}
