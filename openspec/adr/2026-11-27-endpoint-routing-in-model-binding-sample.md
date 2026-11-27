# Endpoint routing in the model binding sample

Status: Accepted
Change: model-binding-injection-sample-api

## Context

- `SampleApi.AsyncInjection` and `SampleApi.ManualInjection` keep the legacy `UseMvc()` routing (see the ADR "Keep the legacy UseMvc routing in the existing samples").

## Decision

`SampleApi.ModelBindingInjection` uses `AddControllers(o => o.Filters.Add<PartnerNameFilter>())` and `MapControllers()`.

Rejected `AddMvc(EnableEndpointRouting = false)` and `UseMvc()`.

## Consequences

- The samples of the tutorial use two routing styles.
