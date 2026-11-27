# Make the POCO controllers visible to the API explorer

Status: Accepted
Change: upgrade-codebase-to-dotnet-11

## Context

- 🔬 With `AddOpenApi()` and `MapOpenApi()`, `/openapi/v1.json` of `SampleApi.AsyncInjection` had no paths. The cause is the controller: a POCO class with no `[ApiController]` and no `[ApiExplorerSettings]`. The result was the same with legacy `UseMvc()` and with `MapControllers()`. With `[ApiExplorerSettings(IgnoreApi = false)]` or `[ApiController]` on the controller, the document listed `/payment/{partnerName}/{paymentId}`, also with `UseMvc()`. Source: `dotnet run` of a temporary copy of the repo, and `curl /openapi/v1.json`.

## Decision

Each `PaymentController` of the sample APIs has `[ApiExplorerSettings(IgnoreApi = false)]`.

Rejected `[ApiController]`, because the attribute adds automatic 400 responses and binding-source inference. The claim that the inference can change how a complex parameter binds was not checked.

## Consequences

- A new POCO controller needs the same attribute, or the OpenAPI document does not list its endpoints.
