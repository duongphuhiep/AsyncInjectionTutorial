# Model binding injection

This sample serves the same multi-tenant `GetPayment` API as [SampleApi.AsyncInjection](../SampleApi.AsyncInjection/README.md), with one difference: the `partnerName` is not always in the route.

| Endpoint | Where is the `partnerName`? |
|---|---|
| `GET /route/payment/{partnerName}/{paymentId}` | in the route |
| `GET /header/payment/{paymentId}` | in the `X-Partner-Name` header |
| `POST /body/payments` | deep in the JSON body, at `$.batch.items[*].issuer.partner.name` |

The `PaymentRepository` still needs the `databaseLocation` of the `PartnerContext`, and the `PartnerContextService` still resolves the `PartnerContext` with an async call. So the sample keeps the deferred `Lazy<Task<IPaymentRepository>>` of the [original article](../README.md).

## Why not a middleware?

A middleware runs before model binding. To find the `partnerName`, a middleware must parse the route, the headers, or the JSON body itself, and it must know the location for each endpoint. That is not a generic process.

## Why a filter, and why the repository stays deferred

ASP.NET Core runs in this order for each request:

1. Middleware.
2. MVC creates the controller, and DI resolves its dependencies: `PaymentService`, then `Lazy<Task<IPaymentRepository>>`.
3. Model binding reads the route, the headers, and the JSON body into the request DTO.
4. Action filters run.
5. The action runs.

The `partnerName` is known only after step 3, but the services exist since step 2. So a global action filter, [`PartnerNameFilter`](./PartnerNameFilter.cs), provides the `partnerName` in step 4. The `Lazy<Task<IPaymentRepository>>` does the async lookup of the `PartnerContext` only when `PaymentService` first awaits it, in step 5.

## Each request DTO knows where its partner name is

Each request DTO implements [`IPartnerRequest`](./IPartnerRequest.cs). The filter does not know the location of the `partnerName`. The DTO knows it:

```csharp
public class HeaderPaymentRequest : IPartnerRequest
{
    [FromRoute]
    public int PaymentId { get; set; }

    [FromHeader(Name = "X-Partner-Name")]
    public string? RawPartnerName { get; set; }

    PartnerNameResult IPartnerRequest.PartnerName =>
        string.IsNullOrEmpty(RawPartnerName) ? new Missing() : new Found(RawPartnerName);
}
```

See also [`RoutePaymentRequest`](./Requests/RoutePaymentRequest.cs) and [`BodyPaymentsRequest`](./Requests/BodyPaymentsRequest.cs). The body DTO returns `Ambiguous` when the items carry different partner names.

### A C# 15 union type for the result

[`PartnerNameResult`](./PartnerNameResult.cs) is a C# 15 union of `Found`, `Missing`, and `Ambiguous`. The `switch` of the filter handles the 3 cases with no default arm:

| Case | Result |
|---|---|
| `Found` | the filter calls `ProvidePartnerName`, and the action runs |
| `Missing` | 400 `partnerName is missing` |
| `Ambiguous` | 400 `partnerName is ambiguous` |

An unknown partner name gives 500, as in the other samples, because `PartnerContextService` throws.

### Why `IPartnerRequest.PartnerName` is implemented explicitly

A public union property has two side effects on .NET 11:

- The built-in OpenAPI document shows a fake `PartnerName.Value` query parameter, or a fake `partnerName` field in the body schema. `[BindNever]` does not remove the fake parameter.
- MVC model binding calls a public getter during binding.

An explicit interface implementation is not public, so model binding, System.Text.Json, and the OpenAPI generator skip it. The union also stays inside the server: its JSON has no type field.

## Run it

- Tests: [SampleApi.ModelBindingInjection.Tests](../SampleApi.ModelBindingInjection.Tests/). Run `dotnet test` at the repo root.
- Manual requests: [test.http](./test.http). In Development, the API reference UI is at `/scalar`.
