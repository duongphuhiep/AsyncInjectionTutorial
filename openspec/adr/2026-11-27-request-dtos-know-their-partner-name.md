# Each request DTO knows where its partner name is

Status: Accepted
Change: model-binding-injection-sample-api

## Context

- 👤 We own the request DTOs of the demo. The DTOs are not black-box types. Source: the user.

## Decision

The request DTOs implement `IPartnerRequest`. The `PartnerName` member of each DTO reads the route, the header, or the nested JSON node. The filter does not know the location of the partner name.

## Consequences

- An extractor for a request type that we cannot change is not part of the sample.
