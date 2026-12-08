<!-- Generated file — do not edit; regenerated with the SDK. -->

# UserPoolClientSecret — operations

Accessor: `client.UserPoolClientSecret` · Source: `src/AmazonCognito/Api/UserPoolClientSecret.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddUserPoolClientSecret

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AddUserPoolClientSecret(AddUserPoolClientSecretOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AddUserPoolClientSecretError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddUserPoolClientSecretOperationRequest` | `src/AmazonCognito/Requests/UserPoolClientSecret/AddUserPoolClientSecretOperationRequest.cs` |
| `XAmzTargetAmazonCognitoIdentityProviderUserPoolClientSecretApi` | `src/AmazonCognito/Models/Enums/XAmzTargetAmazonCognitoIdentityProviderUserPoolClientSecretApi.cs` |
| `AddUserPoolClientSecretError` | `src/AmazonCognito/Errors/AddUserPoolClientSecretError.cs` |

### DeleteUserPoolClientSecret

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteUserPoolClientSecret(DeleteUserPoolClientSecretOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteUserPoolClientSecretError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteUserPoolClientSecretOperationRequest` | `src/AmazonCognito/Requests/UserPoolClientSecret/DeleteUserPoolClientSecretOperationRequest.cs` |
| `XAmzTargetDeleteUserPoolClientSecret` | `src/AmazonCognito/Models/Enums/XAmzTargetDeleteUserPoolClientSecret.cs` |
| `DeleteUserPoolClientSecretError` | `src/AmazonCognito/Errors/DeleteUserPoolClientSecretError.cs` |

### ListUserPoolClientSecrets

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListUserPoolClientSecrets(ListUserPoolClientSecretsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListUserPoolClientSecretsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListUserPoolClientSecretsOperationRequest` | `src/AmazonCognito/Requests/UserPoolClientSecret/ListUserPoolClientSecretsOperationRequest.cs` |
| `XAmzTargetListUserPoolClientSecrets` | `src/AmazonCognito/Models/Enums/XAmzTargetListUserPoolClientSecrets.cs` |
| `ListUserPoolClientSecretsError` | `src/AmazonCognito/Errors/ListUserPoolClientSecretsError.cs` |

