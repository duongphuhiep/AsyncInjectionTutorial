# xunit.v3.mtp-off for xUnit v3

Status: Accepted
Change: upgrade-codebase-to-dotnet-11

## Context

- The user chose to bump the test projects to the latest xUnit v3 release, on the condition that the release is stable and not a beta.
- 🌐 On 2026-11-27, the latest stable versions were `xunit.v3` 4.0.3 and `xunit.runner.visualstudio` 4.0.1. Source: `https://api.nuget.org/v3-flatcontainer/<id>/index.json`.
- 🔬 With the .NET 11 SDK, `dotnet test` of a project with `xunit.v3` 4.0.3 fails with "Testing with VSTest target is no longer supported by Microsoft.Testing.Platform on .NET 10 SDK and later." `xunit.v3` 4.0.3 depends on `xunit.v3.mtp-v2`. `<TestingPlatformDotnetTestSupport>false</TestingPlatformDotnetTestSupport>` does not remove the error. `xunit.v3.mtp-off` 4.0.3 with `xunit.runner.visualstudio` 4.0.1 passes. The MTP mode of `dotnet test` needs `"test": { "runner": "Microsoft.Testing.Platform" }` in `global.json`, or the `DOTNET_TEST_RUNNER` environment variable on .NET 11. Source: `dotnet test SmallExamples`, the nuspec of `xunit.v3` 4.0.3, and https://learn.microsoft.com/dotnet/core/testing/unit-testing-with-dotnet-test.
- The repo has no `global.json` (see the ADR "Delete global.json, with no SDK pin").

## Decision

`SmallExamples` uses `xunit.v3.mtp-off` 4.0.3 with `xunit.runner.visualstudio` 4.0.1, and `<OutputType>Exe</OutputType>`. A plain `dotnet test` runs the tests in the VSTest mode.

Rejected `xunit.v3` 4.0.3 with a `test` section in `global.json`, because the repo deletes `global.json`. Rejected `xunit.v3` 4.0.3 with `DOTNET_TEST_RUNNER`, because each test run would need the variable.

## Consequences

- A new xUnit v3 test project in the repo needs `xunit.v3.mtp-off`, or a plain `dotnet test` fails.
- A move to the MTP mode of `dotnet test` needs a `global.json` with a `test` section, or the environment variable.
