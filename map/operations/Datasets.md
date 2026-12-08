<!-- Generated file — do not edit; regenerated with the SDK. -->

# Datasets — operations

Accessor: `client.Datasets` · Source: `src/AmazonCognito/Api/Datasets.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteDataset

- **Server group**: `DefaultAmazonCognitoIdentityProviderDatasetsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDataset(DeleteDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdentityPoolId`, `IdentityId`, `DatasetName`
- **Returns**: `DeleteDatasetResponse`
- **Error**: `ApiException<DeleteDatasetError>` — **Case A (typed)**
- **Error accessors**: `TryGetCognitoSyncInvalidParameterException([NotNullWhen(true)] out CognitoSyncInvalidParameterException? value)` [400] · `TryGetCognitoSyncNotAuthorizedException([NotNullWhen(true)] out CognitoSyncNotAuthorizedException? value)` [403] · `TryGetCognitoSyncResourceNotFoundException([NotNullWhen(true)] out CognitoSyncResourceNotFoundException? value)` [404] · `TryGetCognitoSyncResourceConflictException([NotNullWhen(true)] out CognitoSyncResourceConflictException? value)` [409] · `TryGetCognitoSyncTooManyRequestsException([NotNullWhen(true)] out CognitoSyncTooManyRequestsException? value)` [429] · `TryGetCognitoSyncInternalErrorException([NotNullWhen(true)] out CognitoSyncInternalErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDatasetRequest` | `src/AmazonCognito/Requests/Datasets/DeleteDatasetRequest.cs` |
| `DeleteDatasetResponse` | `src/AmazonCognito/Models/DeleteDatasetResponse.cs` |
| `DeleteDatasetError` | `src/AmazonCognito/Errors/DeleteDatasetError.cs` |
| `CognitoSyncInvalidParameterException` | `src/AmazonCognito/Models/CognitoSyncInvalidParameterException.cs` |
| `CognitoSyncNotAuthorizedException` | `src/AmazonCognito/Models/CognitoSyncNotAuthorizedException.cs` |
| `CognitoSyncResourceNotFoundException` | `src/AmazonCognito/Models/CognitoSyncResourceNotFoundException.cs` |
| `CognitoSyncResourceConflictException` | `src/AmazonCognito/Models/CognitoSyncResourceConflictException.cs` |
| `CognitoSyncTooManyRequestsException` | `src/AmazonCognito/Models/CognitoSyncTooManyRequestsException.cs` |
| `CognitoSyncInternalErrorException` | `src/AmazonCognito/Models/CognitoSyncInternalErrorException.cs` |

### DescribeDataset

- **Server group**: `DefaultAmazonCognitoIdentityProviderDatasetsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDataset(DescribeDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdentityPoolId`, `IdentityId`, `DatasetName`
- **Returns**: `DescribeDatasetResponse`
- **Error**: `ApiException<DescribeDatasetError>` — **Case A (typed)**
- **Error accessors**: `TryGetCognitoSyncInvalidParameterException([NotNullWhen(true)] out CognitoSyncInvalidParameterException? value)` [400] · `TryGetCognitoSyncNotAuthorizedException([NotNullWhen(true)] out CognitoSyncNotAuthorizedException? value)` [403] · `TryGetCognitoSyncResourceNotFoundException([NotNullWhen(true)] out CognitoSyncResourceNotFoundException? value)` [404] · `TryGetCognitoSyncTooManyRequestsException([NotNullWhen(true)] out CognitoSyncTooManyRequestsException? value)` [429] · `TryGetCognitoSyncInternalErrorException([NotNullWhen(true)] out CognitoSyncInternalErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDatasetRequest` | `src/AmazonCognito/Requests/Datasets/DescribeDatasetRequest.cs` |
| `DescribeDatasetResponse` | `src/AmazonCognito/Models/DescribeDatasetResponse.cs` |
| `DescribeDatasetError` | `src/AmazonCognito/Errors/DescribeDatasetError.cs` |
| `CognitoSyncInvalidParameterException` | `src/AmazonCognito/Models/CognitoSyncInvalidParameterException.cs` |
| `CognitoSyncNotAuthorizedException` | `src/AmazonCognito/Models/CognitoSyncNotAuthorizedException.cs` |
| `CognitoSyncResourceNotFoundException` | `src/AmazonCognito/Models/CognitoSyncResourceNotFoundException.cs` |
| `CognitoSyncTooManyRequestsException` | `src/AmazonCognito/Models/CognitoSyncTooManyRequestsException.cs` |
| `CognitoSyncInternalErrorException` | `src/AmazonCognito/Models/CognitoSyncInternalErrorException.cs` |

### ListDatasets

- **Server group**: `DefaultAmazonCognitoIdentityProviderDatasetsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListDatasets(ListDatasetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdentityPoolId`, `IdentityId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListDatasetsResponse`
- **Error**: `ApiException<ListDatasetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetCognitoSyncInvalidParameterException([NotNullWhen(true)] out CognitoSyncInvalidParameterException? value)` [400] · `TryGetCognitoSyncNotAuthorizedException([NotNullWhen(true)] out CognitoSyncNotAuthorizedException? value)` [403] · `TryGetCognitoSyncTooManyRequestsException([NotNullWhen(true)] out CognitoSyncTooManyRequestsException? value)` [429] · `TryGetCognitoSyncInternalErrorException([NotNullWhen(true)] out CognitoSyncInternalErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDatasetsRequest` | `src/AmazonCognito/Requests/Datasets/ListDatasetsRequest.cs` |
| `ListDatasetsResponse` | `src/AmazonCognito/Models/ListDatasetsResponse.cs` |
| `ListDatasetsError` | `src/AmazonCognito/Errors/ListDatasetsError.cs` |
| `CognitoSyncInvalidParameterException` | `src/AmazonCognito/Models/CognitoSyncInvalidParameterException.cs` |
| `CognitoSyncNotAuthorizedException` | `src/AmazonCognito/Models/CognitoSyncNotAuthorizedException.cs` |
| `CognitoSyncTooManyRequestsException` | `src/AmazonCognito/Models/CognitoSyncTooManyRequestsException.cs` |
| `CognitoSyncInternalErrorException` | `src/AmazonCognito/Models/CognitoSyncInternalErrorException.cs` |

### UpdateRecords

- **Server group**: `DefaultAmazonCognitoIdentityProviderDatasetsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRecords(UpdateRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdentityPoolId`, `IdentityId`, `DatasetName`
- **Returns**: `UpdateRecordsResponse`
- **Error**: `ApiException<UpdateRecordsError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidLambdaFunctionOutputException([NotNullWhen(true)] out InvalidLambdaFunctionOutputException? value)` [400] · `TryGetCognitoSyncNotAuthorizedException([NotNullWhen(true)] out CognitoSyncNotAuthorizedException? value)` [403] · `TryGetCognitoSyncResourceNotFoundException([NotNullWhen(true)] out CognitoSyncResourceNotFoundException? value)` [404] · `TryGetCognitoSyncResourceConflictException([NotNullWhen(true)] out CognitoSyncResourceConflictException? value)` [409] · `TryGetLambdaThrottledException([NotNullWhen(true)] out LambdaThrottledException? value)` [429] · `TryGetCognitoSyncInternalErrorException([NotNullWhen(true)] out CognitoSyncInternalErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRecordsRequest` | `src/AmazonCognito/Requests/Datasets/UpdateRecordsRequest.cs` |
| `IdentitypoolsIdentitiesDatasetsDatasetNameRequest` | `src/AmazonCognito/Models/IdentitypoolsIdentitiesDatasetsDatasetNameRequest.cs` |
| `UpdateRecordsResponse` | `src/AmazonCognito/Models/UpdateRecordsResponse.cs` |
| `UpdateRecordsError` | `src/AmazonCognito/Errors/UpdateRecordsError.cs` |
| `InvalidLambdaFunctionOutputException` | `src/AmazonCognito/Models/InvalidLambdaFunctionOutputException.cs` |
| `CognitoSyncNotAuthorizedException` | `src/AmazonCognito/Models/CognitoSyncNotAuthorizedException.cs` |
| `CognitoSyncResourceNotFoundException` | `src/AmazonCognito/Models/CognitoSyncResourceNotFoundException.cs` |
| `CognitoSyncResourceConflictException` | `src/AmazonCognito/Models/CognitoSyncResourceConflictException.cs` |
| `LambdaThrottledException` | `src/AmazonCognito/Models/LambdaThrottledException.cs` |
| `CognitoSyncInternalErrorException` | `src/AmazonCognito/Models/CognitoSyncInternalErrorException.cs` |

