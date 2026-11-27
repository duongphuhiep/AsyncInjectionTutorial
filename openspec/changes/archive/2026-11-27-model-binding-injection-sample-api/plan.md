<!-- Each C, OQ, F, and D ID is unique in this file only. Give each new item a number higher than each ID of its kind in this file. Gaps and any order are OK. Use the IDs only in this file, in tasks-preview.md, and in a reply to the user. In another file, refer to an item by its title, or a short form of its text, with the change name. -->

## Goal
<!-- The outcome(s) this change delivers. Prefer one outcome per change. More than one related outcome is OK: one per bullet, one or two sentences each. The first outcome is the main outcome. Keep each outcome that touches the same code as the main outcome. Otherwise, if an outcome can ship alone, ask the user to make it a separate change. -->
- A new project `SampleApi.ModelBindingInjection` demonstrates how a generic action filter injects the `partnerName` at runtime, when each request carries the `partnerName` in a different place.

## Background
<!-- Optional. List scope items and link to source documents that set the context. -->
- `README.md` and `SampleApi.AsyncInjection/README.md` describe the `Lazy<Task<T>>` pattern. In `SampleApi.AsyncInjection`, the controller calls `ProvidePartnerName` itself.
- A middleware cannot do a generic extraction, because the `partnerName` can come from the route, a header, or the JSON body, and some requests need a custom parse.

## Non-Goals
<!-- What this change will not do. One item per line. -->
- An `IPartnerNameExtractor<T>` for a request type that we cannot change (a black-box DTO).

## Constraints
<!-- Limits on the result that a user or a program sees, or what the change must not add, for example from the user, a ticket, or the platform. One item per line, as "- C<n>: <constraint>". A constraint is not a choice. If the result breaks it, the change is not done. A choice of how to meet the goal is a decision. -->
- C1: The new project has the name `SampleApi.ModelBindingInjection`.
- C2: The project has 3 endpoints: one endpoint with the `partnerName` in the route, one endpoint with the `partnerName` in a header, and one endpoint with the `partnerName` nested deep in the JSON body.
- C3: The change does not change the constructor of `PaymentRepository` in `Common`. `PaymentRepository` stays a black-boxed third-party type that takes a `databaseLocation` string.
- C4: The change does not change `SampleApi.ManualInjection`.
- C5: The `databaseLocation` comes from the `PartnerContext`.
- C6: `PartnerContextService` resolves the `PartnerContext` from a `partnerName` with an async call. The change keeps that async resolution.
- C7: The nested-body endpoint shows the collection case: several JSON nodes carry the `partnerName`. The endpoint returns 400 when the names differ.

## Open Questions
<!-- Open points, as "- OQ<n>: <question>". Apply and the tasks preview keep only a point that they cannot decide and cannot find the answer to. Keep a question that the user said to keep open, and end it with "(kept open by the user)". When a question gets an answer, remove it: an answer of the user goes to another section of the plan. An answer that the agent found goes to another section, or only to the summary when the answer is obvious or is a choice that the decision rule does not record. -->

## Facts
<!-- Non-obvious facts found during exploration, grilling, the tasks preview, or apply, as "- F<n>: <fact>", with the source and a source emoji: 👤 the user, 📖 documentation, 🎫 a ticket, 📊 an external report, 🌐 online research or a community, 🔬 a test run or a probe, 🔍 a long analysis of the code. A non-obvious fact needs an answer of the user, a run or a test result, research of remote sources (documentation on the internet, another repo, logs, a remote database), a long analysis of the code, or other work that is worth an agent to find it. A run alone is not enough: if a reader can see the result in the code or in the file list, the fact is obvious. A fact that the user gave (👤) is always non-obvious. Do not record a guess. Do not record an obvious fact or a well-known fact: write such a fact in the "because" part of the 🤖 decision that it justifies. Do not record numbers or statistics that soon go out of date. A number as a reference or an example is OK. -->
- F1: 👤 We own the request DTOs of the demo. The DTOs are not black-box types. Source: the user.
- F3: 🔬 With `Microsoft.AspNetCore.OpenApi` 11.0.0 on `net11.0`, a C# 15 union type gets the schema `{"type": "object"}`, with no `oneOf` and no case types. A get-only union property of a `[FromBody]` DTO shows in the request body schema as a normal property, with no `readOnly` flag. With `[JsonIgnore]`, the property is not in the schema. System.Text.Json ignores a value for the get-only property in the request body, with no error. A union in a response serializes as the JSON of the case value only, with no type field. The document generation gives no error in each case. Source: a temporary probe API with `dotnet run` and `curl /openapi/v1.json`, on 2026-11-27.
- F4: 🔬 On `net11.0` with `AddControllers()` and `Microsoft.AspNetCore.OpenApi` 11.0.0, a public get-only union property on a complex GET parameter has two side effects. MVC model binding calls the getter once during binding. The OpenAPI document shows a fake query parameter `PartnerName.Value`. `[BindNever]` on the property does not remove the fake parameter. With an explicit interface implementation `PartnerNameResult IPartnerRequest.PartnerName`, the document shows only the real parameters (`partnerName` and `PaymentId` in the path), the body schema shows only `items`, MVC does not call the getter during binding, and a cast to `IPartnerRequest` returns the right case. Source: two temporary probe APIs with `dotnet run` and `curl`, on 2026-11-27.

## Decisions
<!-- Keep only the current decisions, not a history. When you add a decision, check the others. Remove each 🤖 decision that a new decision supersedes. If a new instruction of the user supersedes a decision with no 🤖, remove the old decision. Update each 🤖 decision that a new decision makes stale. Change a decision with no 🤖 only on an answer or an instruction of the user, or to move a choice that you added into its own 🤖 decision. Then remove each fact that justifies no current decision or constraint, except a non-obvious fact. -->
<!-- ### Decision D<n>: <title>, then "Chose X because Y." One decision records one choice. Add "Rejected Z because W." when there was an alternative. An agent ends the heading with 🤖, unless the decision records an answer or an instruction of the user. A decision with no 🤖 belongs to the user. Remove the 🤖 to accept a decision. -->
### Decision D1: A global action filter provides the partner name
Chose a global action filter that finds the action argument of type `IPartnerRequest`, and calls `ProvidePartnerName`. The filter returns 400 when the `partnerName` is missing. Rejected a middleware because the extraction must work after model binding, and a middleware cannot parse each request in a generic way. Reason not checked.

### Decision D2: The request DTOs implement `IPartnerRequest`
Chose request DTOs that implement `IPartnerRequest`, and whose `PartnerName` getter reads the route, the header, or the nested JSON node. Reason not checked.

### Decision D3: Keep the deferred `Lazy<Task<T>>` injection
Chose to keep `Lazy<Task<IPaymentRepository>>` for the black-box `PaymentRepository`. Reason not checked.

### Decision D4: Apply the clean-up fixes of the review
Chose to remove the `Lazy<Task<PartnerContext>>` registration, to remove the `SemaphoreSlim`, and to cache the `Task` in `CurrentPartnerProvider` of the new project. Reason not checked.

### Decision D5: Tests go in a new test project
Chose a new test project `SampleApi.ModelBindingInjection.Tests` for the tests of the 3 endpoints. Rejected `SmallExamples`. Reason not checked.

### Decision D6: Add a README for the new project
Chose to add `SampleApi.ModelBindingInjection/README.md`, and a link to the new project in the root `README.md`. Reason not checked.

### Decision D7: Add a `test.http` file
Chose to add a `test.http` file with one request for each endpoint. Reason not checked.

### Decision D8: Route endpoint 🤖
Chose `GET /route/payment/{partnerName}/{paymentId}`, with a request DTO that binds both values with `[FromRoute]`. Reason not checked.

### Decision D9: Header endpoint 🤖
Chose `GET /header/payment/{paymentId}`, with the `partnerName` in the `X-Partner-Name` header. Reason not checked.

### Decision D10: Nested-body endpoint 🤖
Chose `POST /body/payments`, with the `partnerName` at the JSON path `$.batch.items[*].issuer.partner.name`. Each item also has a `paymentId`. The endpoint returns the array of derived payments, because each item asks for one payment, and a list gives the collection case of C7.

### Decision D11: Two 400 messages for a missing or an ambiguous name 🤖
Chose a 400 response with the text `partnerName is missing` for the `Missing` case, and `partnerName is ambiguous` for the `Ambiguous` case, because the union type of D16 tells the two cases apart. Rejected one message for both cases because the union type removes the reason for one message.
The cases come from these conditions:
- `Missing`: the route or header value is empty or absent. For the body: `batch` or `items` is absent, `items` is empty, or no item has a name.
- `Ambiguous`: the items of the body carry 2 or more different values. A mix of one name and items with no name is also `Ambiguous`, because the absent name counts as one more value.

### Decision D12: An unknown partner name gives 500 🤖
Chose to keep the behavior of `SampleApi.AsyncInjection` for an unknown `partnerName`: `PartnerContextService` throws `KeyNotFoundException`, and the API returns 500. Rejected a 404 mapping because no other sample has the mapping, and the Goal does not ask for the mapping.

### Decision D13: Integration tests with `WebApplicationFactory`
Chose `WebApplicationFactory<Program>` from `Microsoft.AspNetCore.Mvc.Testing` 11.0.0, and the xUnit v3 packages of `SmallExamples`: `xunit.v3.mtp-off` 4.0.3 and `xunit.runner.visualstudio` 4.0.1. The tests send real HTTP requests through model binding and the action filter. Rejected unit tests of the filter alone because they do not run model binding. Reason not checked.

### Decision D14: Target `net11.0`
Chose `net11.0` for both new projects, as the other projects of the solution after the change `upgrade-codebase-to-dotnet-11`. The tests run with a plain `dotnet test`. Reason not checked.

### Decision D15: Endpoint routing with `AddControllers` 🤖
Chose `AddControllers(o => o.Filters.Add<PartnerNameFilter>())` and `MapControllers()`. Rejected `AddMvc(EnableEndpointRouting = false)` and `UseMvc()` of the other samples. Reason not checked.

### Decision D16: A C# 15 union type for the partner name result
Chose `IPartnerRequest.PartnerName` of the type `union PartnerNameResult(Found, Missing, Ambiguous)`, and a `PartnerNameFilter` that switches over the 3 cases. Reason not checked.

### Decision D17: Built-in OpenAPI with Scalar
Chose `Microsoft.AspNetCore.OpenApi` 11.0.0 with `AddOpenApi()` and `MapOpenApi()`, `Scalar.AspNetCore` 3.3.0 with `MapScalarApiReference()` in Development, `launchUrl` `scalar`, and `[ApiExplorerSettings(IgnoreApi = false)]` on each controller, as in the other samples. Rejected Swashbuckle. Reason not checked.

### Decision D18: The union type stays inside the server
Chose to use the union type only inside the server, and not in a response, because the JSON of a union has no type field (F3). Chose no `[JsonIgnore]` on the union property, because the explicit interface implementation of D19 already hides the property from System.Text.Json and from the OpenAPI document (F4).

### Decision D19: Explicit interface implementation of the union property 🤖
Chose to implement `IPartnerRequest.PartnerName` explicitly in each request DTO (`PartnerNameResult IPartnerRequest.PartnerName => ...`), because a public union property adds a fake `PartnerName.Value` query parameter to the OpenAPI document, `[BindNever]` does not remove the fake parameter, and MVC calls a public getter during binding (F4). The `PartnerNameFilter` reads the property through `IPartnerRequest`. Rejected a public property with `[BindNever]` because the fake parameter stays (F4).

### Decision D20: The bound partner name has its own property 🤖
Chose a public property `RawPartnerName` that binds the raw value: `[FromRoute(Name = "partnerName")]` in the route DTO, and `[FromHeader(Name = "X-Partner-Name")]` in the header DTO. The union getter reads `RawPartnerName`. The reason is that the union property already uses the name `PartnerName` (D16), and the route template and the header keep the names of D8 and D9.

### Decision D21: Launch ports of the new sample 🤖
Chose `https://localhost:7077` and `http://localhost:5053` for the new sample, because the other samples use 7075, 7076, 5051, and 5052 in their `launchSettings.json`. `test.http` uses the `https` port.

### Decision D22: Two partner-scoped arguments in one action give 500 🤖
Chose `SingleOrDefault()` in `PartnerNameFilter` to find the `IPartnerRequest` argument. An action with 2 or more `IPartnerRequest` arguments throws `InvalidOperationException`, and the API returns 500, because such an action is a programming error, and no endpoint of the sample has one. Rejected a pick of the first argument because a silent pick can hide the error.
