# Where the C# 15 features go

Status: Accepted
Change: upgrade-codebase-to-dotnet-11

## Context

- 📖 C# 15 features: collection expression arguments, union types, closed hierarchies, extension indexers, labeled `break` and `continue`, non-virtual static interface members on older runtimes, and memory safety (preview only). Source: https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15.
- Before this change, no existing code had a natural place for these features.

## Decision

- A union type `PartnerNameResult(Found, Missing, Ambiguous)` goes in the `PartnerNameFilter` of `SampleApi.ModelBindingInjection`. The change `model-binding-injection-sample-api` adds that project.
- `SmallExamples/CSharp15Demo.cs` has one test for each other C# 15 feature: collection expression arguments, a closed hierarchy, an extension indexer, labeled `break` and `continue`, and a non-virtual static interface member.

## Consequences

- The union type demo exists only after the change `model-binding-injection-sample-api` is applied.
- Memory safety is not in the demo. See the ADR "Leave memory safety out of the C# 15 demo".
