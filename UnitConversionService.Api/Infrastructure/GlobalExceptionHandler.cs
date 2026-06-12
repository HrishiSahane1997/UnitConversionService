using Microsoft.AspNetCore.Diagnostics;
using UnitConversionService.Core;

namespace UnitConversionService.Api;

/// <summary>
/// Global Exception Handler
/// </summary>
public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    /// <summary>
    /// Initialiazes new instance of <see cref="GlobalExceptionHandler"/> class.
    /// </summary>
    /// <param name="logger"></param>
    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Implementation for global exception handling.
    /// </summary>
    /// <param name="httpContext"></param>
    /// <param name="exception"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (statusCode, title) = exception switch
        {
            UnsupportedCategoryException => (StatusCodes.Status400BadRequest, "Unsupported category"),
            UnsupportedUnitException => (StatusCodes.Status400BadRequest, "Unsupported unit"),
            _ => (StatusCodes.Status500InternalServerError, "Unhandled error")
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Unhandled exception while processing request.");
        }

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(new
        {
            title,
            status = statusCode,
            detail = exception.Message
        }, cancellationToken);

        return true;
    }
}
