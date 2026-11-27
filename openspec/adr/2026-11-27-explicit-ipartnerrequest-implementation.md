# Implement IPartnerRequest.PartnerName explicitly

Status: Accepted
Change: model-binding-injection-sample-api

## Context

- 🔬 On `net11.0` with `AddControllers()` and `Microsoft.AspNetCore.OpenApi` 11.0.0, a public get-only union property on a complex GET parameter has two side effects. MVC model binding calls the getter once during binding. The OpenAPI document shows a fake query parameter `PartnerName.Value`. `[BindNever]` on the property does not remove the fake parameter. With an explicit interface implementation `PartnerNameResult IPartnerRequest.PartnerName`, the document shows only the real parameters, the body schema shows only `items`, MVC does not call the getter during binding, and a cast to `IPartnerRequest` returns the right case. Source: two temporary probe APIs with `dotnet run` and `curl`, on 2026-11-27.

## Decision

Each request DTO implements `IPartnerRequest.PartnerName` explicitly: `PartnerNameResult IPartnerRequest.PartnerName => ...`. `PartnerNameFilter` reads the member through `IPartnerRequest`.

Rejected a public property with `[BindNever]`, because the fake parameter stays.

## Consequences

- A new request DTO must also implement the member explicitly, or the OpenAPI document gets a fake parameter or field. A test in `SampleApi.ModelBindingInjection.Tests` checks the document.
