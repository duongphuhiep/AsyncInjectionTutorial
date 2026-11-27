<!-- Generated. Edit plan.md, not this file. -->
<!-- plan-sha256: a6cf9379a351180319ca48dcd712faebb376be2742404d3f2bf336c91fafbd97 -->

## 1. Retarget the 4 existing projects

- 1.1 Change `net8.0` to `net11.0` in `Common`, `SampleApi.AsyncInjection`, `SampleApi.ManualInjection`, and `SmallExamples`. Delete `global.json` (D2).
  - Verify: `dotnet build -m:1` passes with 0 warnings. `dotnet --version` in the repo prints `11.0.100` or later, with no `global.json`. F5 shows a transient `MSB4018` lock race on `Common.deps.json` in a parallel build. If the race occurs, run the build again before you look for a code cause.
  - Files: `Common/Common.csproj`, `SampleApi.AsyncInjection/SampleApi.AsyncInjection.csproj`, `SampleApi.ManualInjection/SampleApi.ManualInjection.csproj`, `SmallExamples/SmallExamples.csproj`, `global.json` (delete)

## 2. Replace Swashbuckle with the built-in OpenAPI and Scalar (depends on 1)

- 2.1 In both sample APIs, remove `Swashbuckle.AspNetCore`, and use `Microsoft.AspNetCore.OpenApi` 11.0.0 plus `Scalar.AspNetCore` (D3, D6, D7, D8).
  - `Program.cs` pseudo-diff, for each sample:
    ```diff
    -builder.Services.AddEndpointsApiExplorer();
    -builder.Services.AddSwaggerGen();
    +builder.Services.AddOpenApi();
     builder.Services.AddMvc(opt => opt.EnableEndpointRouting = false);
     ...
     if (app.Environment.IsDevelopment())
     {
    -    app.UseSwagger();
    -    app.UseSwaggerUI();
    +    app.MapOpenApi();
    +    app.MapScalarApiReference();
     }
    ```
  - Add `[ApiExplorerSettings(IgnoreApi = false)]` to each `PaymentController` (F6, D7).
  - Change `launchUrl` from `swagger` to `scalar` in each profile of both `launchSettings.json` files.
  - Verify: for each sample, `dotnet run` in Development serves `/openapi/v1.json` with the path `/payment/{partnerName}/{paymentId}`. `/scalar` returns 200. `GET /payment/helloexo/1` returns `{"id":1,"amount":501}`.
  - Files: `SampleApi.AsyncInjection/SampleApi.AsyncInjection.csproj`, `SampleApi.AsyncInjection/Program.cs`, `SampleApi.AsyncInjection/Controller/PaymentController.cs`, `SampleApi.AsyncInjection/Properties/launchSettings.json`, and the same 4 files in `SampleApi.ManualInjection/`

## 3. Move `SmallExamples` to xUnit v3 (depends on 1)

- 3.1 Replace `xunit` 2.9.0 with `xunit.v3` 4.0.3. Bump `xunit.runner.visualstudio` to 4.0.1, `Microsoft.NET.Test.Sdk` to 18.12.0, `coverlet.collector` to 10.1.1, and `Microsoft.Extensions.DependencyInjection` to 11.0.0 (D4, F7).
  - An xUnit v3 test project is an executable: add `<OutputType>Exe</OutputType>`. Fix each API change of v3 in the 2 test files, if the compiler reports one.
  - Verify: `dotnet test SmallExamples` passes 2 of 2 tests with no `DOTNET_ROLL_FORWARD`.
  - Files: `SmallExamples/SmallExamples.csproj`, `SmallExamples/*.cs` (only if v3 needs a change)

## 4. Adopt C# 15 features (depends on 1 and 3)

- 4.1 Add `SmallExamples/CSharp15Demo.cs`, with one xUnit v3 test for each C# 15 feature, except the union type: collection expression arguments, a closed hierarchy, an extension indexer, and labeled `break` and `continue` (D5, D9, F9). The union type goes to `PartnerNameFilter` through task 5.1.
  - Verify: `dotnet test SmallExamples` passes all tests. `LangVersion` is not set, so C# 15 is the default (F9).
  - Files: `SmallExamples/CSharp15Demo.cs`

## 5. Hand over to `model-binding-injection-sample-api` (depends on 1 to 4)

- 5.1 Update `openspec/changes/model-binding-injection-sample-api/plan.md`, so that its 2 new projects start on .NET 11 (D1, D10). The 2 projects do not exist yet, so this change upgrades no code there.
  - D14: change to `net11.0`, and remove the `DOTNET_ROLL_FORWARD=Major` workaround. Remove the 🤖, because the user chose the change in D10.
  - D13: change to `Microsoft.AspNetCore.Mvc.Testing` 11.0.0 and xUnit v3 (`xunit.v3` 4.0.3). Remove the 🤖.
  - Add a decision with no 🤖 for the union type `PartnerNameResult(Found, Missing, Ambiguous)` in `PartnerNameFilter` (D9).
  - Add a decision with no 🤖 for the built-in OpenAPI with Scalar and `[ApiExplorerSettings(IgnoreApi = false)]`, as in the other samples (D3, D6, D7).
  - Remove F2 of that plan, the fact about the missing .NET 8 runtime, if no decision of that plan still needs F2.
  - Verify: the plan names `net11.0`, `Microsoft.AspNetCore.Mvc.Testing` 11.0.0, xUnit v3, the union type, and Scalar. The plan has no `net8.0` and no `DOTNET_ROLL_FORWARD`. Run `openspec-lite-tasks-preview` for that change after the edit, because its preview is stale.
  - Files: `openspec/changes/model-binding-injection-sample-api/plan.md`

## 6. Docs and final check (depends on 2 to 4)

- 6.1 Update `.claude/CLAUDE.md` and the READMEs where they name Swagger, `net8.0`, or xUnit v2. Before this change, no README names Swagger or .NET 8.
  - Verify: `git grep -niE "swagger|net8\.0|xunit\" Version=\"2"` returns no match outside `openspec/`. `dotnet build -m:1` and `dotnet test` of the solution pass.
  - Files: `README.md`, `SampleApi.*/README.md`, `.claude/CLAUDE.md` (only where needed)
