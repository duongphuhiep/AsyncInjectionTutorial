# Leave memory safety out of the C# 15 demo

Status: Accepted
Change: upgrade-codebase-to-dotnet-11

## Context

- 📖 The memory safety feature of C# 15 works only with `<LangVersion>preview</LangVersion>`, and with `AllowUnsafeBlocks` for the unsafe expression. Source: https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15.

## Decision

The C# 15 demo in `SmallExamples` has no memory safety test. `SmallExamples` does not set `<LangVersion>preview</LangVersion>`.

## Consequences

- `SmallExamples` compiles with the default C# 15 language version of `net11.0`.
