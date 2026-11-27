# Spec Delta

## MODIFIED Requirements

### Requirement: OpenAPI document in Development
In the Development environment, each sample API SHALL serve an OpenAPI document at `/openapi/v1.json`. The document SHALL list each payment endpoint of the sample API. The document SHALL show only the parameters and the body fields that a client sends. Outside the Development environment, the sample API SHALL NOT serve the document.

#### Scenario: Document lists the payment endpoint
- **WHEN** a client sends `GET /openapi/v1.json` to the SampleApi.AsyncInjection or SampleApi.ManualInjection sample that runs in the Development environment
- **THEN** the response is an OpenAPI document whose paths include `/payment/{partnerName}/{paymentId}`

#### Scenario: Document lists the endpoints of the model binding sample
- **WHEN** a client sends `GET /openapi/v1.json` to the SampleApi.ModelBindingInjection sample that runs in the Development environment
- **THEN** the paths include `/route/payment/{partnerName}/{paymentId}`, `/header/payment/{paymentId}`, and `/body/payments`
- **AND** the document has no `PartnerName.Value` parameter, and the body schema of `/body/payments` has no `partnerName` field

#### Scenario: No document in Production
- **WHEN** a client sends `GET /openapi/v1.json` to a sample API that runs in the Production environment
- **THEN** the sample API does not return the OpenAPI document
