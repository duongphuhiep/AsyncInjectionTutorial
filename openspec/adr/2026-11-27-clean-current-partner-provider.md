# A CurrentPartnerProvider with no semaphore that caches the Task

Status: Accepted
Change: model-binding-injection-sample-api

## Context

- The user chose to apply the clean-up fixes of a review of `SampleApi.AsyncInjection` in the new sample: no `Lazy<Task<PartnerContext>>` registration, no `SemaphoreSlim`, and a cached `Task` in `CurrentPartnerProvider`.

## Decision

The `CurrentPartnerProvider` of `SampleApi.ModelBindingInjection` has no `SemaphoreSlim`, and caches the `Task<PartnerContext>`, not the value. The sample has no `Lazy<Task<PartnerContext>>` registration.

## Consequences

- `SampleApi.AsyncInjection` keeps its `CurrentPartnerProvider`, so the two samples differ.
