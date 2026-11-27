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
