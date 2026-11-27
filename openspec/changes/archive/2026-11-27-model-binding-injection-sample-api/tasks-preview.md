<!-- Generated. Edit plan.md, not this file. -->
<!-- plan-sha256: 2ed30fc08a0af96989db6e104b25f2ac098e44133b804b302379761708a4296a -->

## 1. Web project with the generic partner filter

- 1.1 Create the `SampleApi.ModelBindingInjection` web project (C1, D14, D15, D17, D21), and add the project to `AsyncInjectionTutorial.slnx`.
  - Copy the `csproj` of `SampleApi.AsyncInjection`: `net11.0`, `Microsoft.AspNetCore.OpenApi` 11.0.0, `Scalar.AspNetCore` 3.3.0, a reference to `Common`, and `<Using Include="Common" />`.
  - `Program.cs`: keep `ValidateScopes` and `ValidateOnBuild`. Use `AddOpenApi()`, and `AddControllers(o => o.Filters.Add<PartnerNameFilter>())`. In Development, call `MapOpenApi()` and `MapScalarApiReference()`. Then call `MapControllers()`. End with `public partial class Program;`, so that the tests can use `WebApplicationFactory<Program>`.
  - `Properties/launchSettings.json`: `https://localhost:7077` and `http://localhost:5053`, and `launchUrl` `scalar` in each profile (D21).
  - Verify: `dotnet build -m:1` passes with 0 warnings. `dotnet run` of the project starts with no DI validation error.
  - Files: `SampleApi.ModelBindingInjection/SampleApi.ModelBindingInjection.csproj`, `SampleApi.ModelBindingInjection/Program.cs`, `SampleApi.ModelBindingInjection/Properties/launchSettings.json`, `AsyncInjectionTutorial.slnx`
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
- 1.3 Add the union type, `IPartnerRequest`, and the global `PartnerNameFilter` (D1, D2, D11, D16, D19).
  - The union and the interface:
    ```csharp
    public record Found(string Name);
    public record Missing;
    public record Ambiguous(string[] Names);
    public union PartnerNameResult(Found, Missing, Ambiguous);

    public interface IPartnerRequest { PartnerNameResult PartnerName { get; } }
    ```
  - The filter finds the one action argument that implements `IPartnerRequest`. If no argument implements it, the filter does nothing. Otherwise, the filter switches over the 3 cases, with no default arm:
    - `Found`: call `ProvidePartnerName(found.Name)`.
    - `Missing`: set a 400 `BadRequestObjectResult` with the text `partnerName is missing`.
    - `Ambiguous`: set a 400 `BadRequestObjectResult` with the text `partnerName is ambiguous`.
  - Verify: `dotnet build` passes. The tests of group 2 cover the behavior.
  - Files: `SampleApi.ModelBindingInjection/PartnerNameResult.cs`, `SampleApi.ModelBindingInjection/IPartnerRequest.cs`, `SampleApi.ModelBindingInjection/PartnerNameFilter.cs`

## 2. The 3 endpoints and their tests (depends on 1)

- 2.1 Create the `SampleApi.ModelBindingInjection.Tests` project (D5, D13, D14), and add the project to `AsyncInjectionTutorial.slnx`.
  - Copy the `csproj` of `SmallExamples`: `net11.0`, `<OutputType>Exe</OutputType>`, `xunit.v3.mtp-off` 4.0.3, `xunit.runner.visualstudio` 4.0.1, `Microsoft.NET.Test.Sdk` 18.12.0, and `coverlet.collector` 10.1.1. Add `Microsoft.AspNetCore.Mvc.Testing` 11.0.0, and a reference to the web project.
  - The tests use one `WebApplicationFactory<Program>` through `IClassFixture`.
  - Add one test: `GET /openapi/v1.json` returns 200 and lists the 3 endpoints of group 2. The document has no `PartnerName.Value` parameter, and no `partnerName` property in the body schema (D17, D19, F4).
  - Verify: a plain `dotnet test` at the repo root runs the new tests and the tests of `SmallExamples`.
  - Files: `SampleApi.ModelBindingInjection.Tests/SampleApi.ModelBindingInjection.Tests.csproj`, `SampleApi.ModelBindingInjection.Tests/OpenApiTests.cs`, `AsyncInjectionTutorial.slnx`
- 2.2 Add the route endpoint `GET /route/payment/{partnerName}/{paymentId}` with its tests (C2, D8, D20).
  - `RoutePaymentRequest : IPartnerRequest` binds `[FromRoute(Name = "partnerName")] RawPartnerName` and `[FromRoute] PaymentId`. The explicit `IPartnerRequest.PartnerName` returns `Found` or `Missing`. The action takes the DTO, and does not call `ProvidePartnerName`.
  - Each controller has `[ApiExplorerSettings(IgnoreApi = false)]` (D17).
  - Verify: tests pass for `helloexo/1` (amount 501) and `yesncf/1` (amount 101). The amounts come from `Common/InMemoryDatabase.cs` plus 1.
  - Files: `SampleApi.ModelBindingInjection/Controller/RoutePaymentController.cs`, `SampleApi.ModelBindingInjection/Requests/RoutePaymentRequest.cs`, `SampleApi.ModelBindingInjection.Tests/RouteEndpointTests.cs`
- 2.3 Add the header endpoint `GET /header/payment/{paymentId}` with the `X-Partner-Name` header, and its tests (C2, D9, D11, D20).
  - `HeaderPaymentRequest : IPartnerRequest` binds `[FromRoute] PaymentId` and `[FromHeader(Name = "X-Partner-Name")] RawPartnerName`.
  - Verify: a test with the header `X-Partner-Name: helloexo` returns amount 501. A test with no header returns 400 with the text `partnerName is missing`.
  - Files: `SampleApi.ModelBindingInjection/Controller/HeaderPaymentController.cs`, `SampleApi.ModelBindingInjection/Requests/HeaderPaymentRequest.cs`, `SampleApi.ModelBindingInjection.Tests/HeaderEndpointTests.cs`
- 2.4 Add the nested-body endpoint `POST /body/payments` with its tests (C2, C7, D10, D11, D12, D18).
  - Body shape:
    ```json
    { "batch": { "items": [
        { "paymentId": 1, "issuer": { "partner": { "name": "helloexo" } } },
        { "paymentId": 2, "issuer": { "partner": { "name": "helloexo" } } }
    ] } }
    ```
  - `BodyPaymentsRequest : IPartnerRequest` is the `[FromBody]` DTO. The explicit `IPartnerRequest.PartnerName` reads each `$.batch.items[*].issuer.partner.name`:
    ```csharp
    PartnerNameResult IPartnerRequest.PartnerName
    {
        get
        {
            string?[] names = [.. (Batch?.Items ?? []).Select(i => i.Issuer?.Partner?.Name).Distinct()];
            return names switch
            {
                [var only] when !string.IsNullOrEmpty(only) => new Found(only),
                [] or [null] or [""] => new Missing(),
                _ => new Ambiguous([.. names.OfType<string>()]),
            };
        }
    }
    ```
  - No `[JsonIgnore]` on the union property (D18). The explicit implementation already hides the property from the JSON serializer and from the OpenAPI document (F4).
  - The action returns one derived payment for each item, in the order of the items. The response holds no union value (D18).
  - Verify: tests pass for these 4 cases:
    - two `helloexo` items return `[501, 601]`.
    - two items with different names return 400 with the text `partnerName is ambiguous`.
    - an item with no `issuer.partner.name` returns 400 with the text `partnerName is missing`.
    - an unknown name returns 500 (D12).
  - Files: `SampleApi.ModelBindingInjection/Controller/BodyPaymentsController.cs`, `SampleApi.ModelBindingInjection/Requests/BodyPaymentsRequest.cs`, `SampleApi.ModelBindingInjection.Tests/BodyEndpointTests.cs`

## 3. Docs and manual requests (depends on 2)

- 3.1 Add `SampleApi.ModelBindingInjection/test.http` with one request for each endpoint, plus one 400 example for the body endpoint (D7).
  - Verify: `@ApiUrl` is `https://localhost:7077` (D21). Each request matches the route, header, and body of group 2.
  - Files: `SampleApi.ModelBindingInjection/test.http`
- 3.2 Add `SampleApi.ModelBindingInjection/README.md`, and a link to it in the root `README.md` (D6).
  - The README explains why a middleware cannot do the extraction, and why MVC creates the controller before the filter runs, so the repository stays deferred. It shows `IPartnerRequest`, the union type, the filter, and the 3 DTOs, and it explains the explicit interface implementation (F4). It links to the tests.
  - The root `README.md` gets one more bullet in "Multi-tenant API example", next to the two existing sample links.
  - Verify: each relative link in both READMEs points to a file that exists.
  - Files: `SampleApi.ModelBindingInjection/README.md`, `README.md`
