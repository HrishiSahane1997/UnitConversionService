using Microsoft.AspNetCore.Mvc;
using UnitConversionService.Core;

namespace UnitConversionService.Api.Controllers;

/// <summary>
/// Controller Class for Conversion
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ConversionsController : ControllerBase
{
    private readonly IUnitConversionService _conversionService;

    /// <summary>
    /// Intialize constructor
    /// </summary>
    /// <param name="conversionService"></param>
    public ConversionsController(IUnitConversionService conversionService)
    {
        _conversionService = conversionService;
    }

    /// <summary>
    /// Convert API
    /// </summary>
    /// <param name="request"></param>
    /// <returns>Http Response after conversion</returns>
    [HttpPost("convert")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(ConvertUnitsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<ConvertUnitsResponse> Convert([FromBody] ConvertUnitsRequest request)
    {
        var result = _conversionService.Convert(new ConversionRequest(
            Category: request.Category,
            FromUnit: request.FromUnit,
            ToUnit: request.ToUnit,
            Value: request.Value));

        return Ok(new ConvertUnitsResponse
        {
            Category = result.Category,
            FromUnit = result.FromUnit,
            ToUnit = result.ToUnit,
            InputValue = result.InputValue,
            ConvertedValue = result.ConvertedValue
        });
    }

    /// <summary>
    /// Fetch all categories
    /// </summary>
    /// <returns>Http response of all categories</returns>
    [HttpGet("categories")]
    [ProducesResponseType(typeof(IReadOnlyCollection<string>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyCollection<string>> GetCategories()
    {
        return Ok(_conversionService.GetSupportedCategories());
    }

    /// <summary>
    /// Fetch unit by category
    /// </summary>
    /// <returns>Https response of supported units</returns>
    [HttpGet("categories/{category}/units")]
    [ProducesResponseType(typeof(IReadOnlyCollection<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<IReadOnlyCollection<string>> GetUnits([FromRoute] string category)
    {
        return Ok(_conversionService.GetSupportedUnits(category));
    }
}
