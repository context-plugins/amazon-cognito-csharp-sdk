<!-- Generated file — do not edit; regenerated with the SDK. -->

# UserPoolReplica — operations

Accessor: `client.UserPoolReplica` · Source: `src/AmazonCognito/Api/UserPoolReplica.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateUserPoolReplica

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateUserPoolReplica(CreateUserPoolReplicaOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateUserPoolReplicaError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateUserPoolReplicaOperationRequest` | `src/AmazonCognito/Requests/UserPoolReplica/CreateUserPoolReplicaOperationRequest.cs` |
| `XAmzTargetAmazonCognitoIdentityProviderUserPoolReplicaApi` | `src/AmazonCognito/Models/Enums/XAmzTargetAmazonCognitoIdentityProviderUserPoolReplicaApi.cs` |
| `CreateUserPoolReplicaError` | `src/AmazonCognito/Errors/CreateUserPoolReplicaError.cs` |

### DeleteUserPoolReplica

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteUserPoolReplica(DeleteUserPoolReplicaOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteUserPoolReplicaError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteUserPoolReplicaOperationRequest` | `src/AmazonCognito/Requests/UserPoolReplica/DeleteUserPoolReplicaOperationRequest.cs` |
| `XAmzTargetDeleteUserPoolReplica` | `src/AmazonCognito/Models/Enums/XAmzTargetDeleteUserPoolReplica.cs` |
| `DeleteUserPoolReplicaError` | `src/AmazonCognito/Errors/DeleteUserPoolReplicaError.cs` |

### ListUserPoolReplicas

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListUserPoolReplicas(ListUserPoolReplicasOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListUserPoolReplicasError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListUserPoolReplicasOperationRequest` | `src/AmazonCognito/Requests/UserPoolReplica/ListUserPoolReplicasOperationRequest.cs` |
| `XAmzTargetListUserPoolReplicas` | `src/AmazonCognito/Models/Enums/XAmzTargetListUserPoolReplicas.cs` |
| `ListUserPoolReplicasError` | `src/AmazonCognito/Errors/ListUserPoolReplicasError.cs` |

### UpdateUserPoolReplica

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateUserPoolReplica(UpdateUserPoolReplicaOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateUserPoolReplicaError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateUserPoolReplicaOperationRequest` | `src/AmazonCognito/Requests/UserPoolReplica/UpdateUserPoolReplicaOperationRequest.cs` |
| `XAmzTargetUpdateUserPoolReplica` | `src/AmazonCognito/Models/Enums/XAmzTargetUpdateUserPoolReplica.cs` |
| `UpdateUserPoolReplicaError` | `src/AmazonCognito/Errors/UpdateUserPoolReplicaError.cs` |

