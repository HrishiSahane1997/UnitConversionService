using UnitConversionService.Core;

namespace UnitConversionService.Tests;

/// <summary>
/// Tests for <inheritdoc cref="UnitConversionService"/>
/// </summary>
public class UnitConversionServiceTests
{
    private readonly IUnitConversionService _service;

    public UnitConversionServiceTests()
    {
        _service = new global::UnitConversionService.Core.UnitConversionService(new global::UnitConversionService.Core.IUnitConverter[]
        {
            new LengthUnitConverter(),
            new TemperatureUnitConverter(),
            new TimeUnitConverter(),
            new WeightUnitConverter()
        });
    }

    [Fact]
    public void Convert_Length_MeterToFeet_ReturnsExpectedValue()
    {
        var result = _service.Convert(new ConversionRequest("length", "m", "ft", 1d));
        Assert.Equal(3.28084d, result.ConvertedValue, 5);
    }

    [Fact]
    public void Convert_Temperature_CelsiusToFahrenheit_ReturnsExpectedValue()
    {
        var result = _service.Convert(new ConversionRequest("temperature", "c", "f", 100d));
        Assert.Equal(212d, result.ConvertedValue, 6);
    }

    [Fact]
    public void Convert_Weight_KilogramsToPounds_ReturnsExpectedValue()
    {
        var result = _service.Convert(new ConversionRequest("weight", "kg", "lb", 1d));
        Assert.Equal(2.20462262d, result.ConvertedValue, 6);
    }

    [Fact]
    public void Convert_Time_HoursToMinutes_ReturnsExpectedValue()
    {
        var result = _service.Convert(new ConversionRequest("time", "hr", "min", 2d));
        Assert.Equal(120d, result.ConvertedValue, 6);
    }

    [Fact]
    public void Convert_UnsupportedCategory_ThrowsUnsupportedCategoryException()
    {
        Assert.Throws<UnsupportedCategoryException>(() =>
            _service.Convert(new ConversionRequest("volume", "l", "ml", 1d)));
    }

    [Fact]
    public void Convert_UnsupportedUnit_ThrowsUnsupportedUnitException()
    {
        Assert.Throws<UnsupportedUnitException>(() =>
            _service.Convert(new ConversionRequest("length", "m", "mmmm", 1d)));
    }
}