# build-toolchain Specification

## Purpose
Defines the .NET version that the tutorial projects target, and how a developer builds the solution and runs its tests.

## Requirements

### Requirement: Projects target .NET 11
Each project of the solution SHALL target `net11.0`, and SHALL build with the .NET 11 SDK with no warnings and no errors. The reason is that support for .NET 8 ended on 2026-11-10, and .NET 11.0.0 was released on the same day (source: the .NET release metadata, releases-index.json).

#### Scenario: Build with the .NET 11 SDK
- **WHEN** a developer runs `dotnet build` at the repo root with the .NET 11 SDK
- **THEN** each project builds for `net11.0` with 0 warnings and 0 errors

### Requirement: Tests run with a plain dotnet test
A plain `dotnet test` at the repo root SHALL run all tests of the solution. The repo SHALL need no `global.json` and no test runner environment variable for this run.

#### Scenario: Run all tests
- **WHEN** a developer runs `dotnet test` at the repo root, with no `global.json` and no `DOTNET_TEST_RUNNER` variable
- **THEN** all tests of the solution run and pass
