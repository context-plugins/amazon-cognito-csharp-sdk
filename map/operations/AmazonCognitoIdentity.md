<!-- Generated file — do not edit; regenerated with the SDK. -->

# AmazonCognitoIdentity — operations

Accessor: `client.AmazonCognitoIdentity` · Source: `src/AmazonCognito/Api/AmazonCognitoIdentity.cs` · 23 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateIdentityPool

- **Auth**: `options.Sigv4`
- **Signature**: `CreateIdentityPool(CreateIdentityPoolRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateIdentityPoolError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateIdentityPoolRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentity/CreateIdentityPoolRequest.cs` |
| `XAmzTargetCreateIdentityPool` | `src/AmazonCognito/Models/Enums/XAmzTargetCreateIdentityPool.cs` |
| `CreateIdentityPoolError` | `src/AmazonCognito/Errors/CreateIdentityPoolError.cs` |

### DeleteIdentities

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteIdentities(DeleteIdentitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteIdentitiesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteIdentitiesRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentity/DeleteIdentitiesRequest.cs` |
| `XAmzTargetDeleteIdentities` | `src/AmazonCognito/Models/Enums/XAmzTargetDeleteIdentities.cs` |
| `DeleteIdentitiesError` | `src/AmazonCognito/Errors/DeleteIdentitiesError.cs` |

### DeleteIdentityPool

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteIdentityPool(DeleteIdentityPoolRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteIdentityPoolError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteIdentityPoolRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentity/DeleteIdentityPoolRequest.cs` |
| `XAmzTargetDeleteIdentityPool` | `src/AmazonCognito/Models/Enums/XAmzTargetDeleteIdentityPool.cs` |
| `DeleteIdentityPoolError` | `src/AmazonCognito/Errors/DeleteIdentityPoolError.cs` |

### DescribeIdentity

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeIdentity(DescribeIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeIdentityError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeIdentityRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentity/DescribeIdentityRequest.cs` |
| `XAmzTargetDescribeIdentity` | `src/AmazonCognito/Models/Enums/XAmzTargetDescribeIdentity.cs` |
| `DescribeIdentityError` | `src/AmazonCognito/Errors/DescribeIdentityError.cs` |

### DescribeIdentityPool

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeIdentityPool(DescribeIdentityPoolRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeIdentityPoolError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeIdentityPoolRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentity/DescribeIdentityPoolRequest.cs` |
| `XAmzTargetDescribeIdentityPool` | `src/AmazonCognito/Models/Enums/XAmzTargetDescribeIdentityPool.cs` |
| `DescribeIdentityPoolError` | `src/AmazonCognito/Errors/DescribeIdentityPoolError.cs` |

### GetCredentialsForIdentity

- **Auth**: `options.Sigv4`
- **Signature**: `GetCredentialsForIdentity(GetCredentialsForIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetCredentialsForIdentityError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCredentialsForIdentityRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentity/GetCredentialsForIdentityRequest.cs` |
| `XAmzTargetGetCredentialsForIdentity` | `src/AmazonCognito/Models/Enums/XAmzTargetGetCredentialsForIdentity.cs` |
| `GetCredentialsForIdentityError` | `src/AmazonCognito/Errors/GetCredentialsForIdentityError.cs` |

### GetId

- **Auth**: `options.Sigv4`
- **Signature**: `GetId(GetIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetIdError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIdRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentity/GetIdRequest.cs` |
| `XAmzTargetGetId` | `src/AmazonCognito/Models/Enums/XAmzTargetGetId.cs` |
| `GetIdError` | `src/AmazonCognito/Errors/GetIdError.cs` |

### GetIdentityPoolRoles

- **Auth**: `options.Sigv4`
- **Signature**: `GetIdentityPoolRoles(GetIdentityPoolRolesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetIdentityPoolRolesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIdentityPoolRolesRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentity/GetIdentityPoolRolesRequest.cs` |
| `XAmzTargetGetIdentityPoolRoles` | `src/AmazonCognito/Models/Enums/XAmzTargetGetIdentityPoolRoles.cs` |
| `GetIdentityPoolRolesError` | `src/AmazonCognito/Errors/GetIdentityPoolRolesError.cs` |

### GetOpenIdToken

- **Auth**: `options.Sigv4`
- **Signature**: `GetOpenIdToken(GetOpenIdTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetOpenIdTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOpenIdTokenRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentity/GetOpenIdTokenRequest.cs` |
| `XAmzTargetGetOpenIdToken` | `src/AmazonCognito/Models/Enums/XAmzTargetGetOpenIdToken.cs` |
| `GetOpenIdTokenError` | `src/AmazonCognito/Errors/GetOpenIdTokenError.cs` |

### GetOpenIdTokenForDeveloperIdentity

- **Auth**: `options.Sigv4`
- **Signature**: `GetOpenIdTokenForDeveloperIdentity(GetOpenIdTokenForDeveloperIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetOpenIdTokenForDeveloperIdentityError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOpenIdTokenForDeveloperIdentityRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentity/GetOpenIdTokenForDeveloperIdentityRequest.cs` |
| `XAmzTargetGetOpenIdTokenForDeveloperIdentity` | `src/AmazonCognito/Models/Enums/XAmzTargetGetOpenIdTokenForDeveloperIdentity.cs` |
| `GetOpenIdTokenForDeveloperIdentityError` | `src/AmazonCognito/Errors/GetOpenIdTokenForDeveloperIdentityError.cs` |

### GetPrincipalTagAttributeMap

- **Auth**: `options.Sigv4`
- **Signature**: `GetPrincipalTagAttributeMap(GetPrincipalTagAttributeMapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetPrincipalTagAttributeMapError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPrincipalTagAttributeMapRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentity/GetPrincipalTagAttributeMapRequest.cs` |
| `XAmzTargetGetPrincipalTagAttributeMap` | `src/AmazonCognito/Models/Enums/XAmzTargetGetPrincipalTagAttributeMap.cs` |
| `GetPrincipalTagAttributeMapError` | `src/AmazonCognito/Errors/GetPrincipalTagAttributeMapError.cs` |

### ListIdentities

- **Auth**: `options.Sigv4`
- **Signature**: `ListIdentities(ListIdentitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListIdentitiesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIdentitiesRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentity/ListIdentitiesRequest.cs` |
| `XAmzTargetListIdentities` | `src/AmazonCognito/Models/Enums/XAmzTargetListIdentities.cs` |
| `ListIdentitiesError` | `src/AmazonCognito/Errors/ListIdentitiesError.cs` |

### ListIdentityPools

- **Auth**: `options.Sigv4`
- **Signature**: `ListIdentityPools(ListIdentityPoolsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListIdentityPoolsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIdentityPoolsRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentity/ListIdentityPoolsRequest.cs` |
| `XAmzTargetListIdentityPools` | `src/AmazonCognito/Models/Enums/XAmzTargetListIdentityPools.cs` |
| `ListIdentityPoolsError` | `src/AmazonCognito/Errors/ListIdentityPoolsError.cs` |

### ListTagsForResource

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4CognitoIdp`
- **Signature**: `ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentity/ListTagsForResourceOperationRequest.cs` |
| `XAmzTargetListTagsForResource` | `src/AmazonCognito/Models/Enums/XAmzTargetListTagsForResource.cs` |
| `ListTagsForResourceError` | `src/AmazonCognito/Errors/ListTagsForResourceError.cs` |

### LookupDeveloperIdentity

- **Auth**: `options.Sigv4`
- **Signature**: `LookupDeveloperIdentity(LookupDeveloperIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<LookupDeveloperIdentityError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `LookupDeveloperIdentityRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentity/LookupDeveloperIdentityRequest.cs` |
| `XAmzTarget` | `src/AmazonCognito/Models/Enums/XAmzTarget.cs` |
| `LookupDeveloperIdentityError` | `src/AmazonCognito/Errors/LookupDeveloperIdentityError.cs` |

### MergeDeveloperIdentities

- **Auth**: `options.Sigv4`
- **Signature**: `MergeDeveloperIdentities(MergeDeveloperIdentitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<MergeDeveloperIdentitiesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MergeDeveloperIdentitiesRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentity/MergeDeveloperIdentitiesRequest.cs` |
| `XAmzTargetMergeDeveloperIdentities` | `src/AmazonCognito/Models/Enums/XAmzTargetMergeDeveloperIdentities.cs` |
| `MergeDeveloperIdentitiesError` | `src/AmazonCognito/Errors/MergeDeveloperIdentitiesError.cs` |

### SetIdentityPoolRoles

- **Auth**: `options.Sigv4`
- **Signature**: `SetIdentityPoolRoles(SetIdentityPoolRolesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SetIdentityPoolRolesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetIdentityPoolRolesRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentity/SetIdentityPoolRolesRequest.cs` |
| `XAmzTargetSetIdentityPoolRoles` | `src/AmazonCognito/Models/Enums/XAmzTargetSetIdentityPoolRoles.cs` |
| `SetIdentityPoolRolesError` | `src/AmazonCognito/Errors/SetIdentityPoolRolesError.cs` |

### SetPrincipalTagAttributeMap

- **Auth**: `options.Sigv4`
- **Signature**: `SetPrincipalTagAttributeMap(SetPrincipalTagAttributeMapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SetPrincipalTagAttributeMapError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetPrincipalTagAttributeMapRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentity/SetPrincipalTagAttributeMapRequest.cs` |
| `XAmzTargetSetPrincipalTagAttributeMap` | `src/AmazonCognito/Models/Enums/XAmzTargetSetPrincipalTagAttributeMap.cs` |
| `SetPrincipalTagAttributeMapError` | `src/AmazonCognito/Errors/SetPrincipalTagAttributeMapError.cs` |

### TagResource

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4CognitoIdp`
- **Signature**: `TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentity/TagResourceOperationRequest.cs` |
| `XAmzTargetTagResource` | `src/AmazonCognito/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResourceError` | `src/AmazonCognito/Errors/TagResourceError.cs` |

### UnlinkDeveloperIdentity

- **Auth**: `options.Sigv4`
- **Signature**: `UnlinkDeveloperIdentity(UnlinkDeveloperIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UnlinkDeveloperIdentityError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UnlinkDeveloperIdentityRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentity/UnlinkDeveloperIdentityRequest.cs` |
| `XAmzTargetUnlinkDeveloperIdentity` | `src/AmazonCognito/Models/Enums/XAmzTargetUnlinkDeveloperIdentity.cs` |
| `UnlinkDeveloperIdentityError` | `src/AmazonCognito/Errors/UnlinkDeveloperIdentityError.cs` |

### UnlinkIdentity

- **Auth**: `options.Sigv4`
- **Signature**: `UnlinkIdentity(UnlinkIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UnlinkIdentityError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UnlinkIdentityRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentity/UnlinkIdentityRequest.cs` |
| `XAmzTargetUnlinkIdentity` | `src/AmazonCognito/Models/Enums/XAmzTargetUnlinkIdentity.cs` |
| `UnlinkIdentityError` | `src/AmazonCognito/Errors/UnlinkIdentityError.cs` |

### UntagResource

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4CognitoIdp`
- **Signature**: `UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentity/UntagResourceOperationRequest.cs` |
| `XAmzTargetUntagResource` | `src/AmazonCognito/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResourceError` | `src/AmazonCognito/Errors/UntagResourceError.cs` |

### UpdateIdentityPool

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateIdentityPool(UpdateIdentityPoolRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateIdentityPoolError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateIdentityPoolRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentity/UpdateIdentityPoolRequest.cs` |
| `XAmzTargetUpdateIdentityPool` | `src/AmazonCognito/Models/Enums/XAmzTargetUpdateIdentityPool.cs` |
| `UpdateIdentityPoolError` | `src/AmazonCognito/Errors/UpdateIdentityPoolError.cs` |

