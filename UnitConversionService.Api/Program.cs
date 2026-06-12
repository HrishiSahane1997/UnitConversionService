using UnitConversionService.Api;

var builder = WebApplication.CreateBuilder(args);

var applicationUrl = builder.Configuration["Urls"];

if (!string.IsNullOrWhiteSpace(applicationUrl))
{
    builder.WebHost.UseUrls(applicationUrl);
}

// Configure services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpLogging(_ => { });

//Global exception handler
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();

//Dependency injection
builder.Services.AddConversionServices();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//Global exception handler middleware
app.UseExceptionHandler();
app.UseStatusCodePages(async statusCodeContext =>
{
    var response = statusCodeContext.HttpContext.Response;

    if (response.HasStarted)
    {
        return;
    }

    response.ContentType = "application/json";

    await response.WriteAsJsonAsync(new
    {
        title = "Request failed",
        status = response.StatusCode,
        detail = $"Request failed with status code {response.StatusCode}."
    });
});
app.UseHttpsRedirection();
app.UseHttpLogging();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", (HttpContext httpContext) =>
{
    var swaggerUrl = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}/swagger";

    return Results.Json(new
    {
        message = "Welcome to Unit Conversion API",
        swaggerUrl
    });
});

app.MapControllers();

app.Run();
