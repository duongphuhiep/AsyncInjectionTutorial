# partner-scoped-payment-api Specification

## Purpose
Defines the HTTP API of the SampleApi.ModelBindingInjection sample: each endpoint finds the partner of the request in another place, and returns the derived payments of that partner.

## Requirements

### Requirement: Partner name in the route
The API SHALL serve `GET /route/payment/{partnerName}/{paymentId}`. The endpoint SHALL return the derived payment of the partner that the route names: the stored amount plus 1.

#### Scenario: Payment of the partner in the route
- **WHEN** a client sends `GET /route/payment/helloexo/1`
- **THEN** the API returns 200 with the payment `{"id":1,"amount":501}`

### Requirement: Partner name in a header
The API SHALL serve `GET /header/payment/{paymentId}`, and SHALL read the partner name from the `X-Partner-Name` header. If the header is absent or empty, the API SHALL return 400 with the text `partnerName is missing`.

#### Scenario: Payment of the partner in the header
- **WHEN** a client sends `GET /header/payment/1` with the header `X-Partner-Name: helloexo`
- **THEN** the API returns 200 with a payment whose amount is 501

#### Scenario: No header
- **WHEN** a client sends `GET /header/payment/1` with no `X-Partner-Name` header
- **THEN** the API returns 400 with the text `partnerName is missing`

### Requirement: Partner name deep in the JSON body
The API SHALL serve `POST /body/payments`, and SHALL read the partner name at the JSON path `$.batch.items[*].issuer.partner.name`. Each item has a `paymentId`. When all items carry the same partner name, the API SHALL return the array of derived payments, in the order of the items.

#### Scenario: Same partner name in each item
- **WHEN** a client posts two items with the payment IDs 1 and 2, and the partner name `helloexo` in each item
- **THEN** the API returns 200 with two payments whose amounts are 501 and 601

### Requirement: Missing or ambiguous partner name in the JSON body
The API SHALL return 400 with the text `partnerName is ambiguous` when the items of the body carry 2 or more different values. An item with no partner name counts as one more value. The API SHALL return 400 with the text `partnerName is missing` when `batch` or `items` is absent, `items` is empty, or no item has a partner name.

#### Scenario: Different partner names
- **WHEN** a client posts one item with the partner name `helloexo`, and one item with the partner name `yesncf`
- **THEN** the API returns 400 with the text `partnerName is ambiguous`

#### Scenario: One item with no partner name
- **WHEN** a client posts one item with the partner name `helloexo`, and one item with no partner name
- **THEN** the API returns 400 with the text `partnerName is ambiguous`

#### Scenario: No partner name
- **WHEN** a client posts one item with no partner name
- **THEN** the API returns 400 with the text `partnerName is missing`

### Requirement: Unknown partner name
For a partner name that the partner context service does not know, the API SHALL return 500, as the other samples of the tutorial do.

#### Scenario: Unknown partner
- **WHEN** a client posts one item with the partner name `unknown-partner`
- **THEN** the API returns 500
