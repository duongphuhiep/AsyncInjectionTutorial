# The bound partner name has its own property

Status: Accepted
Change: model-binding-injection-sample-api

## Context

- The union member of each request DTO uses the name `PartnerName` (see the ADR "A C# 15 union type for the partner name result").
- The route template uses `{partnerName}`, and the header is `X-Partner-Name`.

## Decision

A public property `RawPartnerName` binds the raw value: `[FromRoute(Name = "partnerName")]` in the route DTO, and `[FromHeader(Name = "X-Partner-Name")]` in the header DTO. The union member reads `RawPartnerName`.

## Consequences

- The C# property name differs from the route and header names. The `Name =` argument keeps the public names.
