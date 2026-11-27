# A global action filter provides the partner name

Status: Accepted
Change: model-binding-injection-sample-api

## Context

- The `partnerName` can come from the route, a header, or the JSON body, and some requests need a custom parse.
- A middleware cannot do a generic extraction, because the extraction must work after model binding.

## Decision

A global action filter, `PartnerNameFilter`, finds the action argument of type `IPartnerRequest`, and calls `ProvidePartnerName`. The filter returns 400 when the partner name is missing or ambiguous. The actions do not call `ProvidePartnerName`.

Rejected a middleware.

## Consequences

- An endpoint that needs a partner takes a request DTO that implements `IPartnerRequest`. An endpoint with no such argument is not partner-scoped, and the filter does nothing.
