# Unit Conversion Service (.NET 8)

A production-style ASP.NET Core Web API solution for converting numeric values between measurement units.

Supported categories:
- length
- temperature
- time
- weight

The solution is split into layers:
- `UnitConversionService.Api` - HTTP API, middleware pipeline, controllers, contracts
- `UnitConversionService.Core` - business logic service layer, interfaces, converter implementations
- `UnitConversionService.Tests` - unit tests for the core service

## Design Summary

- Uses interface-based abstractions (`IUnitConverter`, `IUnitConversionService`) to support mocking and testability.
- Uses strategy-style converters per category to follow SOLID principles.
- Adding new categories requires creating a new `IUnitConverter` implementation and registering it in DI.
- For linear conversions (length/weight/time), reusable `LinearUnitConverterBase` minimizes duplicate code.
- Non-linear conversions (temperature) are encapsulated in a dedicated converter.

## Tech Stack

- .NET 8
- ASP.NET Core Web API
- xUnit for unit tests
- Swagger/OpenAPI for API exploration

## Middleware Pipeline

Configured middleware includes:
- Global exception handling (`IExceptionHandler`)
- Problem details support
- Status code pages
- HTTPS redirection
- HTTP logging
- Swagger UI (Development)

## Run Locally

From the solution root:

```powershell
dotnet restore
dotnet build UnitConversionService.sln
dotnet run --project .\UnitConversionService.Api\UnitConversionService.Api.csproj
```

- `If the application opens with a security warning like “Connection not secure”, run the following command once:
```powershell
dotnet dev-certs https --trust
```
Then restart the application:

Swagger UI:
- `https://localhost:xxxx/swagger` (port from launch profile output)

## API Endpoints

Base route: `/api/conversions`

1) Convert value
- `POST /api/conversions/convert`
- Body:

```json
{
  "category": "length",
  "fromUnit": "m",
  "toUnit": "ft",
  "value": 12.5
}
```

```json
{
  "category": "time",
  "fromUnit": "s",
  "toUnit": "ms",
  "value": 60
}
```

```json
{
  "category": "weight",
  "fromUnit": "kg",
  "toUnit": "g",
  "value": 2
}
```

```json
{
  "category": "temperature",
  "fromUnit": "c",
  "toUnit": "f",
  "value": 24
}
```

- Example response:

```json
{
  "category": "length",
  "fromUnit": "m",
  "toUnit": "ft",
  "inputValue": 12.5,
  "convertedValue": 41.01049868766404
}
```

2) List categories
- `GET /api/conversions/categories`

3) List units for category
- `GET /api/conversions/categories/{category}/units`

## Test

```powershell
dotnet test UnitConversionService.sln
```

## Trade-offs and Future Enhancements

Current implementation keeps conversion definitions hardcoded for simplicity and speed.

To support hundreds of units and categories in future:
- move unit metadata to configuration/database
- add caching and startup validation for conversion definitions
- consider versioned conversion catalogs
- add integration tests and contract tests
- introduce API versioning and authentication/authorization as needed
