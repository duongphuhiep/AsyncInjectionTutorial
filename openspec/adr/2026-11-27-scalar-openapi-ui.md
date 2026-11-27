# Scalar as the OpenAPI UI

Status: Accepted
Change: upgrade-codebase-to-dotnet-11

## Context

- 📖 The .NET 11 docs show two UIs for the OpenAPI document: Swagger UI through `Swashbuckle.AspNetCore.SwaggerUi`, and Scalar through `Scalar.AspNetCore` with `MapScalarApiReference()` and `launchUrl` `scalar`. The docs recommend neither UI. Source: https://learn.microsoft.com/aspnet/core/fundamentals/openapi/using-openapi-documents?view=aspnetcore-11.0.
- The change removes Swashbuckle (see the ADR "Replace Swashbuckle with the built-in OpenAPI of ASP.NET Core").
- Before this change, the launch profiles of the samples opened a browser UI.

## Decision

Both sample APIs use `Scalar.AspNetCore` 3.3.0 with `MapScalarApiReference()` in the Development environment. Each launch profile has `launchUrl` `scalar`.

Rejected `Swashbuckle.AspNetCore.SwaggerUi`, because the package is part of Swashbuckle. Rejected no UI, because the samples opened a browser UI before this change.

## Consequences

- The UI is at `/scalar`, which redirects to `/scalar/`.
