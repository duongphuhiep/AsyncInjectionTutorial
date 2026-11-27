# Delete global.json, with no SDK pin

Status: Accepted
Change: upgrade-codebase-to-dotnet-11

## Context

- 🔍 Before this change, the committed `global.json` pinned the SDK 8.0.303, and the 4 projects targeted `net8.0`. Source: the `csproj` files, and `git show HEAD:global.json`.
- The user chose to delete `global.json` when the code base moved to .NET 11, and rejected a pin to a .NET 11 SDK.

## Decision

The repo has no `global.json`. The newest installed SDK builds the solution.

## Consequences

- The MTP mode of `dotnet test` needs a `test` section in `global.json`, or the `DOTNET_TEST_RUNNER` environment variable. With no `global.json`, the test projects must work in the VSTest mode of `dotnet test`. See the ADR "xunit.v3.mtp-off for xUnit v3".
