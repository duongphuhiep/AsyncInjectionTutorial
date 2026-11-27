# A C# 15 union type for the partner name result

Status: Accepted
Change: model-binding-injection-sample-api

## Context

- The change upgrade-codebase-to-dotnet-11 placed the union type demo of C# 15 in the `PartnerNameFilter` of this sample (see the ADR "Where the C# 15 features go").

## Decision

`IPartnerRequest.PartnerName` has the type `union PartnerNameResult(Found, Missing, Ambiguous)`. `PartnerNameFilter` switches over the 3 cases, with no default arm:

- `Found`: the filter calls `ProvidePartnerName`.
- `Missing`: 400 with the text `partnerName is missing`.
- `Ambiguous`: 400 with the text `partnerName is ambiguous`.

## Consequences

- The two cases give two different 400 messages.
