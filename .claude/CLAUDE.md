# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

This repo is a tutorial. `README.md` and `SampleApi.AsyncInjection/README.md` are the source of truth for the `Lazy<Task<T>>` pattern.

- `PaymentRepository` is deliberately a "black-boxed third-party" type that takes a `databaseLocation` string. Do not refactor it to take `Lazy<Task<PartnerContext>>`: the demo depends on that constraint.
- `SampleApi.ManualInjection` is the intentional "before" version. Do not apply the pattern to it.
- `SmallExamples` holds the xUnit tests that are the runnable demos that the root README links to.
- `SampleApi.ModelBindingInjection.Tests` holds the tests of `SampleApi.ModelBindingInjection`.
