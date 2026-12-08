<!-- Generated file — do not edit; regenerated with the SDK. -->

# Term — operations

Accessor: `client.Term` · Source: `src/AmazonCognito/Api/Term.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTerms

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateTerms(CreateTermsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateTermsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTermsOperationRequest` | `src/AmazonCognito/Requests/Term/CreateTermsOperationRequest.cs` |
| `XAmzTargetAmazonCognitoIdentityProviderTermApi` | `src/AmazonCognito/Models/Enums/XAmzTargetAmazonCognitoIdentityProviderTermApi.cs` |
| `CreateTermsError` | `src/AmazonCognito/Errors/CreateTermsError.cs` |

### DeleteTerms

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTerms(DeleteTermsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteTermsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTermsOperationRequest` | `src/AmazonCognito/Requests/Term/DeleteTermsOperationRequest.cs` |
| `XAmzTargetDeleteTerms` | `src/AmazonCognito/Models/Enums/XAmzTargetDeleteTerms.cs` |
| `DeleteTermsError` | `src/AmazonCognito/Errors/DeleteTermsError.cs` |

### DescribeTerms

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTerms(DescribeTermsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeTermsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeTermsOperationRequest` | `src/AmazonCognito/Requests/Term/DescribeTermsOperationRequest.cs` |
| `XAmzTargetDescribeTerms` | `src/AmazonCognito/Models/Enums/XAmzTargetDescribeTerms.cs` |
| `DescribeTermsError` | `src/AmazonCognito/Errors/DescribeTermsError.cs` |

### DescribeTermsByClient

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeTermsByClient(DescribeTermsByClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeTermsByClientError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeTermsByClientOperationRequest` | `src/AmazonCognito/Requests/Term/DescribeTermsByClientOperationRequest.cs` |
| `XAmzTargetDescribeTermsByClient` | `src/AmazonCognito/Models/Enums/XAmzTargetDescribeTermsByClient.cs` |
| `DescribeTermsByClientError` | `src/AmazonCognito/Errors/DescribeTermsByClientError.cs` |

### ListTerms

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTerms(ListTermsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTermsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTermsOperationRequest` | `src/AmazonCognito/Requests/Term/ListTermsOperationRequest.cs` |
| `XAmzTargetListTerms` | `src/AmazonCognito/Models/Enums/XAmzTargetListTerms.cs` |
| `ListTermsError` | `src/AmazonCognito/Errors/ListTermsError.cs` |

### UpdateTerms

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateTerms(UpdateTermsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateTermsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateTermsOperationRequest` | `src/AmazonCognito/Requests/Term/UpdateTermsOperationRequest.cs` |
| `XAmzTargetUpdateTerms` | `src/AmazonCognito/Models/Enums/XAmzTargetUpdateTerms.cs` |
| `UpdateTermsError` | `src/AmazonCognito/Errors/UpdateTermsError.cs` |

