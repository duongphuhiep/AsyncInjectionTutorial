# Adopt the new .NET 11 and C# features

Status: Accepted
Change: upgrade-codebase-to-dotnet-11

## Context

- 👤 This tutorial is an experimental playground to discover new things. Source: the user.
- 📖 C# 15 is the default language version for `net11.0`. Its features: collection expression arguments, union types, closed hierarchies, extension indexers, labeled `break` and `continue`, non-virtual static interface members on older runtimes, and memory safety (preview only). Source: https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15.

## Decision

The change adopts the new .NET 11 and C# features in the code, and does not only retarget the projects.

## Consequences

- See the ADR "Where the C# 15 features go" for the features and their places.
