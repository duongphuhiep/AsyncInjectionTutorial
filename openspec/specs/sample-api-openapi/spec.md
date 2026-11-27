# sample-api-openapi Specification

## Purpose
Defines how each sample API of the tutorial describes its HTTP endpoints, and how a developer browses that description during development.

## Requirements

### Requirement: OpenAPI document in Development
In the Development environment, each sample API SHALL serve an OpenAPI document at `/openapi/v1.json`. The document SHALL list each payment endpoint of the sample API. Outside the Development environment, the sample API SHALL NOT serve the document.

#### Scenario: Document lists the payment endpoint
- **WHEN** a client sends `GET /openapi/v1.json` to a sample API that runs in the Development environment
- **THEN** the response is an OpenAPI document whose paths include `/payment/{partnerName}/{paymentId}`

#### Scenario: No document in Production
- **WHEN** a client sends `GET /openapi/v1.json` to a sample API that runs in the Production environment
- **THEN** the sample API does not return the OpenAPI document

### Requirement: Interactive API reference in Development
In the Development environment, each sample API SHALL serve an interactive API reference UI at `/scalar`. The launch profiles of each sample API SHALL open `/scalar` in the browser.

#### Scenario: Open the API reference
- **WHEN** a developer opens `/scalar` on a sample API that runs in the Development environment
- **THEN** the sample API redirects to `/scalar/`, and `/scalar/` returns 200 with the API reference UI
