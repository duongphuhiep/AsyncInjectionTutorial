<!-- Each C, OQ, F, and D ID is unique in this file only. Give each new item a number higher than each ID of its kind in this file. Gaps and any order are OK. Use the IDs only in this file, in tasks-preview.md, and in a reply to the user. In another file, refer to an item by its title, or a short form of its text, with the change name. -->

## Goal
<!-- The outcome(s) this change delivers. Prefer one outcome per change. More than one related outcome is OK: one per bullet, one or two sentences each. The first outcome is the main outcome. Keep each outcome that touches the same code as the main outcome. Otherwise, if an outcome can ship alone, ask the user to make it a separate change. -->
- Each project of the solution targets .NET 11 (`net11.0`), builds with the .NET 11 SDK, and passes its tests.

## Background
<!-- Optional. List scope items and link to source documents that set the context. -->

## Non-Goals
<!-- What this change will not do. One item per line. -->

## Constraints
<!-- Limits on the result that a user or a program sees, or what the change must not add, for example from the user, a ticket, or the platform. One item per line, as "- C<n>: <constraint>". A constraint is not a choice. If the result breaks it, the change is not done. A choice of how to meet the goal is a decision. -->

## Open Questions
<!-- Open points, as "- OQ<n>: <question>". Apply and the tasks preview keep only a point that they cannot decide and cannot find the answer to. Keep a question that the user said to keep open, and end it with "(kept open by the user)". When a question gets an answer, remove it: an answer of the user goes to another section of the plan. An answer that the agent found goes to another section, or only to the summary when the answer is obvious or is a choice that the decision rule does not record. -->

## Facts
<!-- Non-obvious facts found during exploration, grilling, the tasks preview, or apply, as "- F<n>: <fact>", with the source and a source emoji: 👤 the user, 📖 documentation, 🎫 a ticket, 📊 an external report, 🌐 online research or a community, 🔬 a test run or a probe, 🔍 a long analysis of the code. A non-obvious fact needs an answer of the user, a run or a test result, research of remote sources (documentation on the internet, another repo, logs, a remote database), a long analysis of the code, or other work that is worth an agent to find it. A run alone is not enough: if a reader can see the result in the code or in the file list, the fact is obvious. A fact that the user gave (👤) is always non-obvious. Do not record a guess. Do not record an obvious fact or a well-known fact: write such a fact in the "because" part of the 🤖 decision that it justifies. Do not record numbers or statistics that soon go out of date. A number as a reference or an example is OK. -->
- F1: 🔬 Before this change, this machine has the .NET SDKs 9.0.310 and 10.0.102, and no .NET 11 SDK. Source: `dotnet --list-sdks`. The user then installed the SDK 11.0.100 with the runtimes 11.0.0. Source: `dotnet --list-sdks` and `dotnet --list-runtimes` after the install.
- F2: 📖 .NET 11.0.0 (STS) was released on 2026-11-10, with support until 2028-11-14. Support for .NET 8 ended on 2026-11-10. Source: https://dotnetcli.blob.core.windows.net/dotnet/release-metadata/releases-index.json.
- F3: 🔍 Before this change, the 4 projects of `AsyncInjectionTutorial.sln` target `net8.0`, and the committed `global.json` pins the SDK 8.0.303. Source: the `csproj` files, and `git show HEAD:global.json`.
- F4: 👤 This tutorial is an experimental playground to discover new things. Source: the user.
- F5: 🔬 A copy of the repo with each `net8.0` changed to `net11.0`, and `Microsoft.AspNetCore.OpenApi` 11.0.0, builds with 0 warnings and 0 errors, and the 2 `SmallExamples` tests pass. The first parallel `dotnet build` failed once with `MSB4018 ... Common.deps.json because it is being used by another process`. The next parallel build and a `-m:1` build passed. Source: trial builds in a temporary copy.
- F6: 🔬 With `AddOpenApi()` and `MapOpenApi()`, `/openapi/v1.json` of `SampleApi.AsyncInjection` has no paths. The cause is the controller: a POCO class with no `[ApiController]` and no `[ApiExplorerSettings]`. The result is the same with legacy `UseMvc()` and with `MapControllers()`. With `[ApiExplorerSettings(IgnoreApi = false)]` or `[ApiController]` on the controller, the document lists `/payment/{partnerName}/{paymentId}`, also with `UseMvc()`. Source: `dotnet run` of the temporary copy, and `curl /openapi/v1.json`.
- F7: 🌐 Latest stable NuGet versions on 2026-11-27: `xunit.v3` 4.0.3, `xunit.runner.visualstudio` 4.0.1, `Microsoft.NET.Test.Sdk` 18.12.0, `coverlet.collector` 10.1.1, `Microsoft.AspNetCore.OpenApi` 11.0.0, `Microsoft.Extensions.DependencyInjection` 11.0.0, `Microsoft.AspNetCore.Mvc.Testing` 11.0.0, `Scalar.AspNetCore` 3.3.0. Source: `https://api.nuget.org/v3-flatcontainer/<id>/index.json`.
- F8: 📖 `Microsoft.AspNetCore.OpenApi` is the first-party package for OpenAPI documents, and ships no UI. The .NET 11 docs show two UIs: Swagger UI through `Swashbuckle.AspNetCore.SwaggerUi`, and Scalar through `Scalar.AspNetCore` with `MapScalarApiReference()` and `launchUrl` `scalar`. The docs recommend neither UI. Source: https://learn.microsoft.com/aspnet/core/fundamentals/openapi/overview?view=aspnetcore-11.0 and https://learn.microsoft.com/aspnet/core/fundamentals/openapi/using-openapi-documents?view=aspnetcore-11.0.
- F9: 📖 C# 15 is the default language version for `net11.0`. Its features: collection expression arguments `[with(...), ...]`, union types (`union`), closed hierarchies (`closed`), extension indexers, labeled `break` and `continue`, non-virtual static interface members on older runtimes, and memory safety (preview only). Source: https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15.

- F10: 🔬 With the .NET 11 SDK, `dotnet test` of a project with `xunit.v3` 4.0.3 fails with "Testing with VSTest target is no longer supported by Microsoft.Testing.Platform on .NET 10 SDK and later. If you use dotnet test, you should opt-in to the new dotnet test experience." `xunit.v3` 4.0.3 depends on `xunit.v3.mtp-v2`. `<TestingPlatformDotnetTestSupport>false</TestingPlatformDotnetTestSupport>` does not remove the error. `xunit.v3.mtp-off` 4.0.3 with `xunit.runner.visualstudio` 4.0.1 passes. The MTP mode of `dotnet test` needs `"test": { "runner": "Microsoft.Testing.Platform" }` in `global.json`, or the `DOTNET_TEST_RUNNER` environment variable on .NET 11. Source: `dotnet test SmallExamples`, the nuspec of `xunit.v3` 4.0.3, and https://learn.microsoft.com/dotnet/core/testing/unit-testing-with-dotnet-test.

## Decisions
<!-- Keep only the current decisions, not a history. When you add a decision, check the others. Remove each 🤖 decision that a new decision supersedes. If a new instruction of the user supersedes a decision with no 🤖, remove the old decision. Update each 🤖 decision that a new decision makes stale. Change a decision with no 🤖 only on an answer or an instruction of the user, or to move a choice that you added into its own 🤖 decision. Then remove each fact that justifies no current decision or constraint, except a non-obvious fact. -->
<!-- ### Decision D<n>: <title>, then "Chose X because Y." One decision records one choice. Add "Rejected Z because W." when there was an alternative. An agent ends the heading with 🤖, unless the decision records an answer or an instruction of the user. A decision with no 🤖 belongs to the user. Remove the 🤖 to accept a decision. -->
### Decision D1: Include the projects of `model-binding-injection-sample-api`
Chose to upgrade also the projects that the change `model-binding-injection-sample-api` adds: `SampleApi.ModelBindingInjection` and `SampleApi.ModelBindingInjection.Tests`. Reason not checked.

### Decision D2: Delete `global.json`
Chose to delete `global.json`, with no SDK pin. Rejected a pin to a .NET 11 SDK. Reason not checked.

### Decision D3: Replace Swashbuckle with the OpenAPI library that .NET 11 recommends
Chose to remove Swashbuckle, and to migrate to the OpenAPI library that .NET 11 recommends. Rejected a Swashbuckle version that supports .NET 11. Reason not checked.

### Decision D4: Move to the latest stable xUnit v3
Chose to bump the test projects to the latest xUnit v3 release, on the condition that the release is stable and not a beta. Reason not checked.

### Decision D5: Adopt the new .NET 11 and C# features
Chose to adopt the new .NET 11 and C# features in the code, not only to retarget the projects, because the tutorial is an experimental playground (F4).

### Decision D6: Scalar as the OpenAPI UI 🤖
Chose `Scalar.AspNetCore` with `MapScalarApiReference()` in Development, and `launchUrl` `scalar` in `launchSettings.json`, because D3 removes Swashbuckle, and Scalar is the other UI that the .NET 11 docs show (F8). Rejected `Swashbuckle.AspNetCore.SwaggerUi` because the package is part of Swashbuckle. Rejected no UI because the samples open a browser UI before this change.

### Decision D7: Make the POCO controllers visible to the API explorer 🤖
Chose `[ApiExplorerSettings(IgnoreApi = false)]` on each controller, because the built-in OpenAPI document lists no path without the attribute, and the attribute changes no request behavior (F6). Rejected `[ApiController]` because it adds automatic 400 responses and binding-source inference, and the inference can change how a complex parameter binds. Reason not checked for the inference claim.

### Decision D8: Keep the legacy `UseMvc()` routing in the 2 existing samples 🤖
Chose to keep `AddMvc(opt => opt.EnableEndpointRouting = false)` and `UseMvc()`, because the OpenAPI document works with legacy routing (F6), and the Goal does not need a routing change. Rejected `AddControllers()` and `MapControllers()`.

### Decision D9: The C# 15 features to adopt
Chose a union type `PartnerNameResult(Found, Missing, Ambiguous)` in the `PartnerNameFilter` of `SampleApi.ModelBindingInjection`, and a new `SmallExamples` test file that demonstrates each other C# 15 feature. Reason not checked.

### Decision D10: Apply this change before `model-binding-injection-sample-api`
Chose to apply this change first for the 4 existing projects. Then change D13 and D14 of `model-binding-injection-sample-api` to `net11.0`, `Microsoft.AspNetCore.Mvc.Testing` 11.0.0, and xUnit v3, and apply that change. Rejected to apply `model-binding-injection-sample-api` first on `net8.0`. Reason not checked.

### Decision D11: `xunit.v3.mtp-off` for xUnit v3 🤖
Chose `xunit.v3.mtp-off` 4.0.3 with `xunit.runner.visualstudio` 4.0.1 in `SmallExamples`, because a plain `dotnet test` then runs the tests with no `global.json` (D2) and no environment variable (F10). Rejected `xunit.v3` 4.0.3 with a `test` section in `global.json` because D2 deletes `global.json`. Rejected `xunit.v3` 4.0.3 with `DOTNET_TEST_RUNNER` because each test run would need the variable.

### Decision D12: Leave memory safety out of the C# 15 demo
Chose to leave the memory safety feature out of the C# 15 demo in `SmallExamples`, and not to set `<LangVersion>preview</LangVersion>`. Reason not checked.
