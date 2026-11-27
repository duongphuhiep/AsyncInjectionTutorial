# The union type stays inside the server

Status: Accepted
Change: model-binding-injection-sample-api

## Context

- 🔬 With `Microsoft.AspNetCore.OpenApi` 11.0.0 on `net11.0`, a C# 15 union type gets the schema `{"type": "object"}`, with no `oneOf` and no case types. A get-only union property of a `[FromBody]` DTO shows in the request body schema as a normal property, with no `readOnly` flag. With `[JsonIgnore]`, the property is not in the schema. System.Text.Json ignores a value for the get-only property in the request body, with no error. A union in a response serializes as the JSON of the case value only, with no type field. The document generation gives no error in each case. Source: a temporary probe API with `dotnet run` and `curl /openapi/v1.json`, on 2026-11-27.

## Decision

The sample uses `PartnerNameResult` only inside the server. No response holds a union value. The union property has no `[JsonIgnore]`, because the explicit interface implementation already hides the property (see the ADR "Implement IPartnerRequest.PartnerName explicitly").

## Consequences

- A response that returns a union value gives a client no type field and an empty schema.
