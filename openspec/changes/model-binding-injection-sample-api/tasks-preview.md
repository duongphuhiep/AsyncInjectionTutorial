<!-- Generated. Edit plan.md, not this file. -->
<!-- plan-sha256: 2ed30fc08a0af96989db6e104b25f2ac098e44133b804b302379761708a4296a -->

## 1. Web project with the generic partner filter

- 1.1 Create the `SampleApi.ModelBindingInjection` web project (C1, D14, D15), and add the project to `AsyncInjectionTutorial.sln`.
  - Copy the `csproj` shape of `SampleApi.AsyncInjection`: `net8.0`, a reference to `Common`, `<Using Include="Common" />`, Swagger.
  - `Program.cs`: keep `ValidateScopes` and `ValidateOnBuild`. Use `AddControllers(o => o.Filters.Add<PartnerNameFilter>())` and `MapControllers()`. End with `public partial class Program;` so that the tests can use `WebApplicationFactory<Program>`.
  - Add `Properties/launchSettings.json` with ports that the other two samples do not use.
  - Verify: `dotnet build` of the solution passes. `dotnet run` of the project starts with no DI validation error.
  - Files: `SampleApi.ModelBindingInjection/SampleApi.ModelBindingInjection.csproj`, `SampleApi.ModelBindingInjection/Program.cs`, `SampleApi.ModelBindingInjection/Properties/launchSettings.json`, `AsyncInjectionTutorial.sln`
- 1.2 Add the clean `CurrentPartnerProvider`, the DI registrations, and `PaymentService` (C3, C5, C6, D3, D4).
  - The provider stores the `Task`, not the value. The provider has no `SemaphoreSlim`:
    ```csharp
    private string? _partnerName;
    private Task<PartnerContext>? _partnerContextTask;

    public void ProvidePartnerName(string partnerName)
    {
        if (_partnerName is not null) throw new InvalidOperationException("Partner name is already provided");
        _partnerName = partnerName;
    }

    public Task<PartnerContext> GetPartnerContextAsync() => _partnerName is null
        ? throw new InvalidOperationException("No partner name is provided")
        : _partnerContextTask ??= _partnerContextService.GetPartnerContextAsync(_partnerName);
    ```
  - DI has no `Lazy<Task<PartnerContext>>` registration. Only the black-box repository is deferred:
    ```csharp
    .AddScoped(sp => new Lazy<Task<IPaymentRepository>>(async () =>
    {
        var partnerContext = await sp.GetRequiredService<ICurrentPartnerProvider>().GetPartnerContextAsync();
        return new PaymentRepository(partnerContext.DatabaseLocation);
    }))
    ```
  - `PaymentService` is the same as in `SampleApi.AsyncInjection`: it awaits `Lazy<Task<IPaymentRepository>>` and returns `Amount + 1`.
  - Verify: `dotnet build` passes. `Common/PaymentRepository.cs` and `SampleApi.ManualInjection/` have no change (C3, C4).
  - Files: `SampleApi.ModelBindingInjection/CurrentPartnerProvider.cs`, `SampleApi.ModelBindingInjection/DependencyInjection.cs`, `SampleApi.ModelBindingInjection/PaymentService.cs`
- 1.3 Add `IPartnerRequest` and the global `PartnerNameFilter` (D1, D2, D11).
  - `IPartnerRequest` has one member: `string? PartnerName { get; }`.
  - The filter finds the one action argument that implements `IPartnerRequest`. If no argument implements it, the filter does nothing. If `PartnerName` is null or empty, the filter sets a 400 `BadRequestObjectResult` with the text `partnerName is missing or ambiguous`. Otherwise, the filter calls `ProvidePartnerName`.
  - Verify: `dotnet build` passes. The tests of group 2 cover the behavior.
  - Files: `SampleApi.ModelBindingInjection/IPartnerRequest.cs`, `SampleApi.ModelBindingInjection/PartnerNameFilter.cs`

## 2. The 3 endpoints and their tests (depends on 1)

- 2.1 Create the `SampleApi.ModelBindingInjection.Tests` project (D5, D13, D14), and add the project to the solution.
  - `net8.0`, with the xUnit package versions of `SmallExamples`, plus `Microsoft.AspNetCore.Mvc.Testing` 8.0.x, and a reference to the web project.
  - The tests use one `WebApplicationFactory<Program>` through `IClassFixture`.
  - Verify: `DOTNET_ROLL_FORWARD=Major dotnet test SampleApi.ModelBindingInjection.Tests` runs (F2). On a machine with a .NET 8 runtime, plain `dotnet test` runs.
  - Files: `SampleApi.ModelBindingInjection.Tests/SampleApi.ModelBindingInjection.Tests.csproj`, `AsyncInjectionTutorial.sln`
- 2.2 Add the route endpoint `GET /route/payment/{partnerName}/{paymentId}` with its tests (C2, D8).
  - `RoutePaymentRequest : IPartnerRequest` binds `PartnerName` and `PaymentId` with `[FromRoute]`. The action takes the DTO, and does not call `ProvidePartnerName`.
  - Verify: tests pass for `helloexo/1` (amount 501) and `yesncf/1` (amount 101). The amounts come from `Common/InMemoryDatabase.cs` plus 1.
  - Files: `SampleApi.ModelBindingInjection/Controller/RoutePaymentController.cs`, `SampleApi.ModelBindingInjection/Requests/RoutePaymentRequest.cs`, `SampleApi.ModelBindingInjection.Tests/RouteEndpointTests.cs`
- 2.3 Add the header endpoint `GET /header/payment/{paymentId}` with the `X-Partner-Name` header, and its tests (C2, D9, D11).
  - `HeaderPaymentRequest : IPartnerRequest` binds `PaymentId` with `[FromRoute]` and `PartnerName` with `[FromHeader(Name = "X-Partner-Name")]`.
  - Verify: a test with the header `X-Partner-Name: helloexo` returns amount 501. A test with no header returns 400 with the text `partnerName is missing or ambiguous`.
  - Files: `SampleApi.ModelBindingInjection/Controller/HeaderPaymentController.cs`, `SampleApi.ModelBindingInjection/Requests/HeaderPaymentRequest.cs`, `SampleApi.ModelBindingInjection.Tests/HeaderEndpointTests.cs`
- 2.4 Add the nested-body endpoint `POST /body/payments` with its tests (C2, C7, D10, D11, D12).
  - Body shape:
    ```json
    { "batch": { "items": [
        { "paymentId": 1, "issuer": { "partner": { "name": "helloexo" } } },
        { "paymentId": 2, "issuer": { "partner": { "name": "helloexo" } } }
    ] } }
    ```
  - `BodyPaymentsRequest : IPartnerRequest` is the `[FromBody]` DTO. Its getter reads every `$.batch.items[*].issuer.partner.name`, and returns the name only when all items carry the same non-empty name. In each other case, the getter returns `null`:
    ```csharp
    public string? PartnerName
    {
        get
        {
            var names = Batch?.Items?.Select(i => i.Issuer?.Partner?.Name).Distinct().ToList();
            return names is [var only] && !string.IsNullOrEmpty(only) ? only : null;
        }
    }
    ```
  - The action returns one derived payment for each item, in the order of the items.
  - Verify: tests pass for these 4 cases:
    - two `helloexo` items return `[501, 601]`.
    - two items with different names return 400.
    - an item with no `issuer.partner.name` returns 400.
    - an unknown name returns 500 (D12).
  - Files: `SampleApi.ModelBindingInjection/Controller/BodyPaymentsController.cs`, `SampleApi.ModelBindingInjection/Requests/BodyPaymentsRequest.cs`, `SampleApi.ModelBindingInjection.Tests/BodyEndpointTests.cs`

## 3. Docs and manual requests (depends on 2)

- 3.1 Add `SampleApi.ModelBindingInjection/test.http` with one request for each endpoint, plus one 400 example for the body endpoint (D7).
  - Verify: the `@ApiUrl` port matches the `https` profile of `launchSettings.json`. Each request matches the route, header, and body of group 2.
  - Files: `SampleApi.ModelBindingInjection/test.http`
- 3.2 Add `SampleApi.ModelBindingInjection/README.md`, and a link to it in the root `README.md` (D6).
  - The README explains why a middleware cannot do the extraction, and why MVC creates the controller before the filter runs, so the repository stays deferred. It shows `IPartnerRequest`, the filter, and the 3 DTOs. It links to the tests.
  - The root `README.md` gets one more bullet in "Multi-tenant API example", next to the two existing sample links.
  - Verify: each relative link in both READMEs points to a file that exists.
  - Files: `SampleApi.ModelBindingInjection/README.md`, `README.md`
