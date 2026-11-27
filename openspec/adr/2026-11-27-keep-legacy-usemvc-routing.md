# Keep the legacy UseMvc routing in the existing samples

Status: Accepted
Change: upgrade-codebase-to-dotnet-11

## Context

- 🔬 The built-in OpenAPI document lists the endpoints of a POCO controller with `[ApiExplorerSettings(IgnoreApi = false)]`, also with legacy `UseMvc()`. Source: `dotnet run` of a temporary copy of the repo, and `curl /openapi/v1.json`.
- The goal of the change does not need a routing change.

## Decision

`SampleApi.AsyncInjection` and `SampleApi.ManualInjection` keep `AddMvc(opt => opt.EnableEndpointRouting = false)` and `UseMvc()`.

Rejected `AddControllers()` and `MapControllers()`.

## Consequences

- The plan of the change `model-binding-injection-sample-api` uses `AddControllers()` and `MapControllers()`, so the samples use two routing styles.
