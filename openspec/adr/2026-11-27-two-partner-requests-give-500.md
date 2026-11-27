# Two partner-scoped arguments in one action give 500

Status: Accepted
Change: model-binding-injection-sample-api

## Context

- No endpoint of the sample has 2 or more `IPartnerRequest` arguments.

## Decision

`PartnerNameFilter` uses `SingleOrDefault()` to find the `IPartnerRequest` argument. An action with 2 or more `IPartnerRequest` arguments throws `InvalidOperationException`, and the API returns 500.

Rejected a pick of the first argument, because a silent pick can hide the error.

## Consequences

- An action with 2 or more `IPartnerRequest` arguments is a programming error, and it fails on each request.
