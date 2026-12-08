<!-- Generated file — do not edit; regenerated with the SDK. -->

# ManagedLoginBranding — operations

Accessor: `client.ManagedLoginBranding` · Source: `src/AmazonCognito/Api/ManagedLoginBranding.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateManagedLoginBranding

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateManagedLoginBranding(CreateManagedLoginBrandingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateManagedLoginBrandingError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateManagedLoginBrandingOperationRequest` | `src/AmazonCognito/Requests/ManagedLoginBranding/CreateManagedLoginBrandingOperationRequest.cs` |
| `XAmzTargetAmazonCognitoIdentityProviderManagedLoginBrandingApi` | `src/AmazonCognito/Models/Enums/XAmzTargetAmazonCognitoIdentityProviderManagedLoginBrandingApi.cs` |
| `CreateManagedLoginBrandingError` | `src/AmazonCognito/Errors/CreateManagedLoginBrandingError.cs` |

### DeleteManagedLoginBranding

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteManagedLoginBranding(DeleteManagedLoginBrandingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteManagedLoginBrandingError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteManagedLoginBrandingOperationRequest` | `src/AmazonCognito/Requests/ManagedLoginBranding/DeleteManagedLoginBrandingOperationRequest.cs` |
| `XAmzTargetDeleteManagedLoginBranding` | `src/AmazonCognito/Models/Enums/XAmzTargetDeleteManagedLoginBranding.cs` |
| `DeleteManagedLoginBrandingError` | `src/AmazonCognito/Errors/DeleteManagedLoginBrandingError.cs` |

### DescribeManagedLoginBranding

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeManagedLoginBranding(DescribeManagedLoginBrandingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeManagedLoginBrandingError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeManagedLoginBrandingOperationRequest` | `src/AmazonCognito/Requests/ManagedLoginBranding/DescribeManagedLoginBrandingOperationRequest.cs` |
| `XAmzTargetDescribeManagedLoginBranding` | `src/AmazonCognito/Models/Enums/XAmzTargetDescribeManagedLoginBranding.cs` |
| `DescribeManagedLoginBrandingError` | `src/AmazonCognito/Errors/DescribeManagedLoginBrandingError.cs` |

### DescribeManagedLoginBrandingByClient

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeManagedLoginBrandingByClient(DescribeManagedLoginBrandingByClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeManagedLoginBrandingByClientError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeManagedLoginBrandingByClientOperationRequest` | `src/AmazonCognito/Requests/ManagedLoginBranding/DescribeManagedLoginBrandingByClientOperationRequest.cs` |
| `XAmzTargetDescribeManagedLoginBrandingByClient` | `src/AmazonCognito/Models/Enums/XAmzTargetDescribeManagedLoginBrandingByClient.cs` |
| `DescribeManagedLoginBrandingByClientError` | `src/AmazonCognito/Errors/DescribeManagedLoginBrandingByClientError.cs` |

### UpdateManagedLoginBranding

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateManagedLoginBranding(UpdateManagedLoginBrandingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateManagedLoginBrandingError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateManagedLoginBrandingOperationRequest` | `src/AmazonCognito/Requests/ManagedLoginBranding/UpdateManagedLoginBrandingOperationRequest.cs` |
| `XAmzTargetUpdateManagedLoginBranding` | `src/AmazonCognito/Models/Enums/XAmzTargetUpdateManagedLoginBranding.cs` |
| `UpdateManagedLoginBrandingError` | `src/AmazonCognito/Errors/UpdateManagedLoginBrandingError.cs` |

