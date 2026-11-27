# Replace Swashbuckle with the built-in OpenAPI of ASP.NET Core

Status: Accepted
Change: upgrade-codebase-to-dotnet-11

## Context

- 📖 `Microsoft.AspNetCore.OpenApi` is the first-party package for OpenAPI documents, and ships no UI. Source: https://learn.microsoft.com/aspnet/core/fundamentals/openapi/overview?view=aspnetcore-11.0.
- The user chose to remove Swashbuckle, and to migrate to the OpenAPI library that .NET 11 recommends. The user rejected a Swashbuckle version that supports .NET 11.

## Decision

Both sample APIs use `Microsoft.AspNetCore.OpenApi` 11.0.0 with `AddOpenApi()`, and `MapOpenApi()` in the Development environment. The sample APIs reference no Swashbuckle package.

## Consequences

- The OpenAPI document is at `/openapi/v1.json`, not at the Swashbuckle path.
- The package ships no UI, so the samples need a separate UI package. See the ADR "Scalar as the OpenAPI UI".
