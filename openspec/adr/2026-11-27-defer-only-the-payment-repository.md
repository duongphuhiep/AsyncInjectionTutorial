# Defer only the black-boxed PaymentRepository

Status: Accepted
Change: model-binding-injection-sample-api

## Context

- The `databaseLocation` comes from the `PartnerContext`.
- `PartnerContextService` resolves the `PartnerContext` from a `partnerName` with an async call.
- `PaymentRepository` is a black-boxed third-party type that takes a `databaseLocation` string.

## Decision

The sample keeps `Lazy<Task<IPaymentRepository>>` for the black-boxed `PaymentRepository`. The sample has no `Lazy<Task<PartnerContext>>` registration.

## Consequences

- `PaymentService` awaits `Lazy<Task<IPaymentRepository>>`. The async lookup of the `PartnerContext` happens only when `PaymentService` first awaits it.
