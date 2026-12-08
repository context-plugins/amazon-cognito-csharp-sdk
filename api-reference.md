# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonCognitoClient](src/AmazonCognito/AmazonCognitoClient.cs)

## AmazonCognitoIdentity

> Source: [AmazonCognitoIdentity](src/AmazonCognito/Api/AmazonCognitoIdentity.cs)

<details>
<summary><code>Task CreateIdentityPool(CreateIdentityPoolRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new identity pool. The identity pool is a store of user identity information that is specific to your Amazon Web Services account. The keys for SupportedLoginProviders are as follows: Facebook: graph.facebook.com Google: accounts.google.com Sign in With Apple: appleid.apple.com Amazon: www.amazon.com Twitter: api.twitter.com Digits: www.digits.com If you don't provide a value for a parameter, Amazon Cognito sets it to its default value. You must use Amazon Web Services developer credentials to call this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentity.CreateIdentityPool(new CreateIdentityPoolRequest
    {
        XAmzTarget = XAmzTargetCreateIdentityPool.AwsCognitoIdentityServiceCreateIdentityPool,
    });
}
catch (ApiException<CreateIdentityPoolError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateIdentityPoolRequest](src/AmazonCognito/Requests/AmazonCognitoIdentity/CreateIdentityPoolRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[CreateIdentityPoolError](src/AmazonCognito/Errors/CreateIdentityPoolError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteIdentities(DeleteIdentitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes identities from an identity pool. You can specify a list of 1-60 identities that you want to delete. You must use Amazon Web Services developer credentials to call this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentity.DeleteIdentities(new DeleteIdentitiesRequest
    {
        XAmzTarget = XAmzTargetDeleteIdentities.AwsCognitoIdentityServiceDeleteIdentities,
    });
}
catch (ApiException<DeleteIdentitiesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteIdentitiesRequest](src/AmazonCognito/Requests/AmazonCognitoIdentity/DeleteIdentitiesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DeleteIdentitiesError](src/AmazonCognito/Errors/DeleteIdentitiesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteIdentityPool(DeleteIdentityPoolRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an identity pool. Once a pool is deleted, users will not be able to authenticate with the pool. You must use Amazon Web Services developer credentials to call this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentity.DeleteIdentityPool(new DeleteIdentityPoolRequest
    {
        XAmzTarget = XAmzTargetDeleteIdentityPool.AwsCognitoIdentityServiceDeleteIdentityPool,
    });
}
catch (ApiException<DeleteIdentityPoolError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteIdentityPoolRequest](src/AmazonCognito/Requests/AmazonCognitoIdentity/DeleteIdentityPoolRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DeleteIdentityPoolError](src/AmazonCognito/Errors/DeleteIdentityPoolError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeIdentity(DescribeIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns metadata related to the given identity, including when the identity was created and any associated linked logins. You must use Amazon Web Services developer credentials to call this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentity.DescribeIdentity(new DescribeIdentityRequest
    {
        XAmzTarget = XAmzTargetDescribeIdentity.AwsCognitoIdentityServiceDescribeIdentity,
    });
}
catch (ApiException<DescribeIdentityError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeIdentityRequest](src/AmazonCognito/Requests/AmazonCognitoIdentity/DescribeIdentityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DescribeIdentityError](src/AmazonCognito/Errors/DescribeIdentityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeIdentityPool(DescribeIdentityPoolRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets details about a particular identity pool, including the pool name, ID description, creation date, and current number of users. You must use Amazon Web Services developer credentials to call this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentity.DescribeIdentityPool(new DescribeIdentityPoolRequest
    {
        XAmzTarget = XAmzTargetDescribeIdentityPool.AwsCognitoIdentityServiceDescribeIdentityPool,
    });
}
catch (ApiException<DescribeIdentityPoolError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeIdentityPoolRequest](src/AmazonCognito/Requests/AmazonCognitoIdentity/DescribeIdentityPoolRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DescribeIdentityPoolError](src/AmazonCognito/Errors/DescribeIdentityPoolError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetCredentialsForIdentity(GetCredentialsForIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns credentials for the provided identity ID. Any provided logins will be validated against supported login providers. If the token is for cognito-identity.amazonaws.com, it will be passed through to Security Token Service with the appropriate role for the token. This is a public API. You do not need any credentials to call this API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentity.GetCredentialsForIdentity(new GetCredentialsForIdentityRequest
    {
        XAmzTarget = XAmzTargetGetCredentialsForIdentity.AwsCognitoIdentityServiceGetCredentialsForIdentity,
    });
}
catch (ApiException<GetCredentialsForIdentityError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCredentialsForIdentityRequest](src/AmazonCognito/Requests/AmazonCognitoIdentity/GetCredentialsForIdentityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[GetCredentialsForIdentityError](src/AmazonCognito/Errors/GetCredentialsForIdentityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetId(GetIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Generates (or retrieves) IdentityID. Supplying multiple logins will create an implicit linked account. This is a public API. You do not need any credentials to call this API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentity.GetId(new GetIdRequest
    {
        XAmzTarget = XAmzTargetGetId.AwsCognitoIdentityServiceGetId,
    });
}
catch (ApiException<GetIdError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIdRequest](src/AmazonCognito/Requests/AmazonCognitoIdentity/GetIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[GetIdError](src/AmazonCognito/Errors/GetIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetIdentityPoolRoles(GetIdentityPoolRolesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the roles for an identity pool. You must use Amazon Web Services developer credentials to call this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentity.GetIdentityPoolRoles(new GetIdentityPoolRolesRequest
    {
        XAmzTarget = XAmzTargetGetIdentityPoolRoles.AwsCognitoIdentityServiceGetIdentityPoolRoles,
    });
}
catch (ApiException<GetIdentityPoolRolesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIdentityPoolRolesRequest](src/AmazonCognito/Requests/AmazonCognitoIdentity/GetIdentityPoolRolesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[GetIdentityPoolRolesError](src/AmazonCognito/Errors/GetIdentityPoolRolesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetOpenIdToken(GetOpenIdTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets an OpenID token, using a known Cognito ID. This known Cognito ID is returned by GetId. You can optionally add additional logins for the identity. Supplying multiple logins creates an implicit link. The OpenID token is valid for 10 minutes. This is a public API. You do not need any credentials to call this API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentity.GetOpenIdToken(new GetOpenIdTokenRequest
    {
        XAmzTarget = XAmzTargetGetOpenIdToken.AwsCognitoIdentityServiceGetOpenIdToken,
    });
}
catch (ApiException<GetOpenIdTokenError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetOpenIdTokenRequest](src/AmazonCognito/Requests/AmazonCognitoIdentity/GetOpenIdTokenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[GetOpenIdTokenError](src/AmazonCognito/Errors/GetOpenIdTokenError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetOpenIdTokenForDeveloperIdentity(GetOpenIdTokenForDeveloperIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers (or retrieves) a Cognito IdentityId and an OpenID Connect token for a user authenticated by your backend authentication process. Supplying multiple logins will create an implicit linked account. You can only specify one developer provider as part of the Logins map, which is linked to the identity pool. The developer provider is the "domain" by which Cognito will refer to your users. You can use GetOpenIdTokenForDeveloperIdentity to create a new identity and to link new logins (that is, user credentials issued by a public provider or developer provider) to an existing identity. When you want to create a new identity, the IdentityId should be null. When you want to associate a new login with an existing authenticated/unauthenticated identity, you can do so by providing the existing IdentityId. This API will create the identity in the specified IdentityPoolId. You must use Amazon Web Services developer credentials to call this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentity.GetOpenIdTokenForDeveloperIdentity(new GetOpenIdTokenForDeveloperIdentityRequest
    {
        XAmzTarget = XAmzTargetGetOpenIdTokenForDeveloperIdentity.AwsCognitoIdentityServiceGetOpenIdTokenForDeveloperIdentity,
    });
}
catch (ApiException<GetOpenIdTokenForDeveloperIdentityError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetOpenIdTokenForDeveloperIdentityRequest](src/AmazonCognito/Requests/AmazonCognitoIdentity/GetOpenIdTokenForDeveloperIdentityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[GetOpenIdTokenForDeveloperIdentityError](src/AmazonCognito/Errors/GetOpenIdTokenForDeveloperIdentityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetPrincipalTagAttributeMap(GetPrincipalTagAttributeMapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use GetPrincipalTagAttributeMap to list all mappings between PrincipalTags and user attributes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentity.GetPrincipalTagAttributeMap(new GetPrincipalTagAttributeMapRequest
    {
        XAmzTarget = XAmzTargetGetPrincipalTagAttributeMap.AwsCognitoIdentityServiceGetPrincipalTagAttributeMap,
    });
}
catch (ApiException<GetPrincipalTagAttributeMapError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPrincipalTagAttributeMapRequest](src/AmazonCognito/Requests/AmazonCognitoIdentity/GetPrincipalTagAttributeMapRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[GetPrincipalTagAttributeMapError](src/AmazonCognito/Errors/GetPrincipalTagAttributeMapError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListIdentities(ListIdentitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the identities in an identity pool. You must use Amazon Web Services developer credentials to call this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentity.ListIdentities(new ListIdentitiesRequest
    {
        XAmzTarget = XAmzTargetListIdentities.AwsCognitoIdentityServiceListIdentities,
    });
}
catch (ApiException<ListIdentitiesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIdentitiesRequest](src/AmazonCognito/Requests/AmazonCognitoIdentity/ListIdentitiesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ListIdentitiesError](src/AmazonCognito/Errors/ListIdentitiesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListIdentityPools(ListIdentityPoolsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all of the Cognito identity pools registered for your account. You must use Amazon Web Services developer credentials to call this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentity.ListIdentityPools(new ListIdentityPoolsRequest
    {
        XAmzTarget = XAmzTargetListIdentityPools.AwsCognitoIdentityServiceListIdentityPools,
    });
}
catch (ApiException<ListIdentityPoolsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIdentityPoolsRequest](src/AmazonCognito/Requests/AmazonCognitoIdentity/ListIdentityPoolsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ListIdentityPoolsError](src/AmazonCognito/Errors/ListIdentityPoolsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags that are assigned to an Amazon Cognito user pool. For more information, see Tagging resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentity.ListTagsForResource(new ListTagsForResourceOperationRequest
    {
        XAmzTarget = XAmzTargetListTagsForResource.AwsCognitoIdentityProviderServiceListTagsForResource,
    });
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentity/ListTagsForResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonCognito/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task LookupDeveloperIdentity(LookupDeveloperIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the IdentityID associated with a DeveloperUserIdentifier or the list of DeveloperUserIdentifier values associated with an IdentityId for an existing identity. Either IdentityID or DeveloperUserIdentifier must not be null. If you supply only one of these values, the other value will be searched in the database and returned as a part of the response. If you supply both, DeveloperUserIdentifier will be matched against IdentityID. If the values are verified against the database, the response returns both values and is the same as the request. Otherwise, a ResourceConflictException is thrown. LookupDeveloperIdentity is intended for low-throughput control plane operations: for example, to enable customer service to locate an identity ID by username. If you are using it for higher-volume operations such as user authentication, your requests are likely to be throttled. GetOpenIdTokenForDeveloperIdentity is a better option for higher-volume operations for user authentication. You must use Amazon Web Services developer credentials to call this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentity.LookupDeveloperIdentity(new LookupDeveloperIdentityRequest
    {
        XAmzTarget = XAmzTarget.AwsCognitoIdentityServiceLookupDeveloperIdentity,
    });
}
catch (ApiException<LookupDeveloperIdentityError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[LookupDeveloperIdentityRequest](src/AmazonCognito/Requests/AmazonCognitoIdentity/LookupDeveloperIdentityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[LookupDeveloperIdentityError](src/AmazonCognito/Errors/LookupDeveloperIdentityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task MergeDeveloperIdentities(MergeDeveloperIdentitiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Merges two users having different IdentityIds, existing in the same identity pool, and identified by the same developer provider. You can use this action to request that discrete users be merged and identified as a single user in the Cognito environment. Cognito associates the given source user (SourceUserIdentifier) with the IdentityId of the DestinationUserIdentifier. Only developer-authenticated users can be merged. If the users to be merged are associated with the same public provider, but as two different users, an exception will be thrown. The number of linked logins is limited to 20. So, the number of linked logins for the source user, SourceUserIdentifier, and the destination user, DestinationUserIdentifier, together should not be larger than 20. Otherwise, an exception will be thrown. You must use Amazon Web Services developer credentials to call this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentity.MergeDeveloperIdentities(new MergeDeveloperIdentitiesRequest
    {
        XAmzTarget = XAmzTargetMergeDeveloperIdentities.AwsCognitoIdentityServiceMergeDeveloperIdentities,
    });
}
catch (ApiException<MergeDeveloperIdentitiesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MergeDeveloperIdentitiesRequest](src/AmazonCognito/Requests/AmazonCognitoIdentity/MergeDeveloperIdentitiesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[MergeDeveloperIdentitiesError](src/AmazonCognito/Errors/MergeDeveloperIdentitiesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetIdentityPoolRoles(SetIdentityPoolRolesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the roles for an identity pool. These roles are used when making calls to GetCredentialsForIdentity action. You must use Amazon Web Services developer credentials to call this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentity.SetIdentityPoolRoles(new SetIdentityPoolRolesRequest
    {
        XAmzTarget = XAmzTargetSetIdentityPoolRoles.AwsCognitoIdentityServiceSetIdentityPoolRoles,
    });
}
catch (ApiException<SetIdentityPoolRolesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetIdentityPoolRolesRequest](src/AmazonCognito/Requests/AmazonCognitoIdentity/SetIdentityPoolRolesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[SetIdentityPoolRolesError](src/AmazonCognito/Errors/SetIdentityPoolRolesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetPrincipalTagAttributeMap(SetPrincipalTagAttributeMapRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

You can use this operation to use default (username and clientID) attribute or custom attribute mappings.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentity.SetPrincipalTagAttributeMap(new SetPrincipalTagAttributeMapRequest
    {
        XAmzTarget = XAmzTargetSetPrincipalTagAttributeMap.AwsCognitoIdentityServiceSetPrincipalTagAttributeMap,
    });
}
catch (ApiException<SetPrincipalTagAttributeMapError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetPrincipalTagAttributeMapRequest](src/AmazonCognito/Requests/AmazonCognitoIdentity/SetPrincipalTagAttributeMapRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[SetPrincipalTagAttributeMapError](src/AmazonCognito/Errors/SetPrincipalTagAttributeMapError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Assigns a set of tags to an Amazon Cognito user pool. A tag is a label that you can use to categorize and manage user pools in different ways, such as by purpose, owner, environment, or other criteria. Each tag consists of a key and value, both of which you define. A key is a general category for more specific values. For example, if you have two versions of a user pool, one for testing and another for production, you might assign an Environment tag key to both user pools. The value of this key might be Test for one user pool, and Production for the other. Tags are useful for cost tracking and access control. You can activate your tags so that they appear on the Billing and Cost Management console, where you can track the costs associated with your user pools. In an Identity and Access Management policy, you can constrain permissions for user pools based on specific tags or tag values. You can use this action up to 5 times per second, per account. A user pool can have as many as 50 tags.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentity.TagResource(new TagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetTagResource.AwsCognitoIdentityProviderServiceTagResource,
    });
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentity/TagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonCognito/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UnlinkDeveloperIdentity(UnlinkDeveloperIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Unlinks a DeveloperUserIdentifier from an existing identity. Unlinked developer users will be considered new identities next time they are seen. If, for a given Cognito identity, you remove all federated identities as well as the developer user identifier, the Cognito identity becomes inaccessible. You must use Amazon Web Services developer credentials to call this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentity.UnlinkDeveloperIdentity(new UnlinkDeveloperIdentityRequest
    {
        XAmzTarget = XAmzTargetUnlinkDeveloperIdentity.AwsCognitoIdentityServiceUnlinkDeveloperIdentity,
    });
}
catch (ApiException<UnlinkDeveloperIdentityError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UnlinkDeveloperIdentityRequest](src/AmazonCognito/Requests/AmazonCognitoIdentity/UnlinkDeveloperIdentityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[UnlinkDeveloperIdentityError](src/AmazonCognito/Errors/UnlinkDeveloperIdentityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UnlinkIdentity(UnlinkIdentityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Unlinks a federated identity from an existing account. Unlinked logins will be considered new identities next time they are seen. Removing the last linked login will make this identity inaccessible. This is a public API. You do not need any credentials to call this API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentity.UnlinkIdentity(new UnlinkIdentityRequest
    {
        XAmzTarget = XAmzTargetUnlinkIdentity.AwsCognitoIdentityServiceUnlinkIdentity,
    });
}
catch (ApiException<UnlinkIdentityError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UnlinkIdentityRequest](src/AmazonCognito/Requests/AmazonCognitoIdentity/UnlinkIdentityRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[UnlinkIdentityError](src/AmazonCognito/Errors/UnlinkIdentityError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given tag IDs that you previously assigned to a user pool, removes them.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentity.UntagResource(new UntagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetUntagResource.AwsCognitoIdentityProviderServiceUntagResource,
    });
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentity/UntagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonCognito/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateIdentityPool(UpdateIdentityPoolRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configuration of an identity pool. If you don't provide a value for a parameter, Amazon Cognito sets it to its default value. You must use Amazon Web Services developer credentials to call this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentity.UpdateIdentityPool(new UpdateIdentityPoolRequest
    {
        XAmzTarget = XAmzTargetUpdateIdentityPool.AwsCognitoIdentityServiceUpdateIdentityPool,
    });
}
catch (ApiException<UpdateIdentityPoolError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateIdentityPoolRequest](src/AmazonCognito/Requests/AmazonCognitoIdentity/UpdateIdentityPoolRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[UpdateIdentityPoolError](src/AmazonCognito/Errors/UpdateIdentityPoolError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AmazonCognitoIdentityProvider

> Source: [AmazonCognitoIdentityProvider](src/AmazonCognito/Api/AmazonCognitoIdentityProvider.cs)

<details>
<summary><code>Task AddCustomAttributes(AddCustomAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds additional user attributes to the user pool schema. Custom attributes can be mutable or immutable and have a custom: or dev: prefix. For more information, see Custom attributes. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.AddCustomAttributes(new AddCustomAttributesOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCognitoIdentityProviderAmazonCognitoIdentityProviderApi.AwsCognitoIdentityProviderServiceAddCustomAttributes,
    });
}
catch (ApiException<AddCustomAttributesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddCustomAttributesOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AddCustomAttributesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AddCustomAttributesError](src/AmazonCognito/Errors/AddCustomAttributesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminAddUserToGroup(AdminAddUserToGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a user to a group. A user who is in a group can present a preferred-role claim to an identity pool, and populates a cognito:groups claim to their access and identity tokens. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.AdminAddUserToGroup(new AdminAddUserToGroupOperationRequest
    {
        XAmzTarget = XAmzTargetAdminAddUserToGroup.AwsCognitoIdentityProviderServiceAdminAddUserToGroup,
    });
}
catch (ApiException<AdminAddUserToGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminAddUserToGroupOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminAddUserToGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminAddUserToGroupError](src/AmazonCognito/Errors/AdminAddUserToGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminConfirmSignUp(AdminConfirmSignUpOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Confirms user sign-up as an administrator. This request sets a user account active in a user pool that requires confirmation of new user accounts before they can sign in. You can configure your user pool to not send confirmation codes to new users and instead confirm them with this API operation on the back end. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints To configure your user pool to require administrative confirmation of users, set AllowAdminCreateUserOnly to true in a CreateUserPool or UpdateUserPool request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.AdminConfirmSignUp(new AdminConfirmSignUpOperationRequest
    {
        XAmzTarget = XAmzTargetAdminConfirmSignUp.AwsCognitoIdentityProviderServiceAdminConfirmSignUp,
    });
}
catch (ApiException<AdminConfirmSignUpError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminConfirmSignUpOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminConfirmSignUpOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminConfirmSignUpError](src/AmazonCognito/Errors/AdminConfirmSignUpError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminCreateUser(AdminCreateUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new user in the specified user pool. If MessageAction isn't set, the default is to send a welcome message via email or phone (SMS). This message is based on a template that you configured in your call to create or update a user pool. This template includes your custom sign-up instructions and placeholders for user name and temporary password. Alternatively, you can call AdminCreateUser with SUPPRESS for the MessageAction parameter, and Amazon Cognito won't send any email. In either case, if the user has a password, they will be in the FORCE_CHANGE_PASSWORD state until they sign in and set their password. Your invitation message template must have the {####} password placeholder if your users have passwords. If your template doesn't have this placeholder, Amazon Cognito doesn't deliver the invitation message. In this case, you must update your message template and resend the password with a new AdminCreateUser request with a MessageAction value of RESEND. This action might generate an SMS text message. Starting June 1, 2021, US telecom carriers require you to register an origination phone number before you can send SMS messages to US phone numbers. If you use SMS text mess

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.AdminCreateUser(new AdminCreateUserOperationRequest
    {
        XAmzTarget = XAmzTargetAdminCreateUser.AwsCognitoIdentityProviderServiceAdminCreateUser,
    });
}
catch (ApiException<AdminCreateUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminCreateUserOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminCreateUserOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminCreateUserError](src/AmazonCognito/Errors/AdminCreateUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminDeleteUser(AdminDeleteUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a user profile in your user pool. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.AdminDeleteUser(new AdminDeleteUserOperationRequest
    {
        XAmzTarget = XAmzTargetAdminDeleteUser.AwsCognitoIdentityProviderServiceAdminDeleteUser,
    });
}
catch (ApiException<AdminDeleteUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminDeleteUserOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminDeleteUserOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminDeleteUserError](src/AmazonCognito/Errors/AdminDeleteUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminDeleteUserAttributes(AdminDeleteUserAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes attribute values from a user. This operation doesn't affect tokens for existing user sessions. The next ID token that the user receives will no longer have the deleted attributes. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.AdminDeleteUserAttributes(new AdminDeleteUserAttributesOperationRequest
    {
        XAmzTarget = XAmzTargetAdminDeleteUserAttributes.AwsCognitoIdentityProviderServiceAdminDeleteUserAttributes,
    });
}
catch (ApiException<AdminDeleteUserAttributesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminDeleteUserAttributesOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminDeleteUserAttributesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminDeleteUserAttributesError](src/AmazonCognito/Errors/AdminDeleteUserAttributesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminDisableProviderForUser(AdminDisableProviderForUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Prevents the user from signing in with the specified external (SAML or social) identity provider (IdP). If the user that you want to deactivate is a Amazon Cognito user pools native username + password user, they can't use their password to sign in. If the user to deactivate is a linked external IdP user, any link between that user and an existing user is removed. When the external user signs in again, and the user is no longer attached to the previously linked DestinationUser, the user must create a new user account. The value of ProviderName must match the name of a user pool IdP. To deactivate a local user, set ProviderName to Cognito and the ProviderAttributeName to Cognito_Subject. The ProviderAttributeValue must be user's local username. The ProviderAttributeName must always be Cognito_Subject for social IdPs. The ProviderAttributeValue must always be the exact subject that was used when the user was originally linked as a source user. For de-linking a SAML identity, there are two scenarios. If the linked identity has not yet been used to sign in, the ProviderAttributeName and ProviderAttributeValue must be the same values that were used for the SourceUser when the identities

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.AdminDisableProviderForUser(
        new AdminDisableProviderForUserOperationRequest
        {
            XAmzTarget = XAmzTargetAdminDisableProviderForUser.AwsCognitoIdentityProviderServiceAdminDisableProviderForUser,
        });
}
catch (ApiException<AdminDisableProviderForUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminDisableProviderForUserOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminDisableProviderForUserOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminDisableProviderForUserError](src/AmazonCognito/Errors/AdminDisableProviderForUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminDisableUser(AdminDisableUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deactivates a user profile and revokes all access tokens for the user. A deactivated user can't sign in, but still appears in the responses to ListUsers API requests. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.AdminDisableUser(new AdminDisableUserOperationRequest
    {
        XAmzTarget = XAmzTargetAdminDisableUser.AwsCognitoIdentityProviderServiceAdminDisableUser,
    });
}
catch (ApiException<AdminDisableUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminDisableUserOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminDisableUserOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminDisableUserError](src/AmazonCognito/Errors/AdminDisableUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminEnableUser(AdminEnableUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Activates sign-in for a user profile that previously had sign-in access disabled. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.AdminEnableUser(new AdminEnableUserOperationRequest
    {
        XAmzTarget = XAmzTargetAdminEnableUser.AwsCognitoIdentityProviderServiceAdminEnableUser,
    });
}
catch (ApiException<AdminEnableUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminEnableUserOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminEnableUserOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminEnableUserError](src/AmazonCognito/Errors/AdminEnableUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminForgetDevice(AdminForgetDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Forgets, or deletes, a remembered device from a user's profile. After you forget the device, the user can no longer complete device authentication with that device and when applicable, must submit MFA codes again. For more information, see Working with devices. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.AdminForgetDevice(new AdminForgetDeviceOperationRequest
    {
        XAmzTarget = XAmzTargetAdminForgetDevice.AwsCognitoIdentityProviderServiceAdminForgetDevice,
    });
}
catch (ApiException<AdminForgetDeviceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminForgetDeviceOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminForgetDeviceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminForgetDeviceError](src/AmazonCognito/Errors/AdminForgetDeviceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminGetDevice(AdminGetDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given the device key, returns details for a user's device. For more information, see Working with devices. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.AdminGetDevice(new AdminGetDeviceOperationRequest
    {
        XAmzTarget = XAmzTargetAdminGetDevice.AwsCognitoIdentityProviderServiceAdminGetDevice,
    });
}
catch (ApiException<AdminGetDeviceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminGetDeviceOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminGetDeviceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminGetDeviceError](src/AmazonCognito/Errors/AdminGetDeviceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminGetUser(AdminGetUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given a username, returns details about a user profile in a user pool. You can specify alias attributes in the Username request parameter. This operation contributes to your monthly active user (MAU) count for the purpose of billing. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.AdminGetUser(new AdminGetUserOperationRequest
    {
        XAmzTarget = XAmzTargetAdminGetUser.AwsCognitoIdentityProviderServiceAdminGetUser,
    });
}
catch (ApiException<AdminGetUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminGetUserOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminGetUserOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminGetUserError](src/AmazonCognito/Errors/AdminGetUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminInitiateAuth(AdminInitiateAuthOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts sign-in for applications with a server-side component, for example a traditional web application. This operation specifies the authentication flow that you'd like to begin. The authentication flow that you specify must be supported in your app client configuration. For more information about authentication flows, see Authentication flows. This action might generate an SMS text message. Starting June 1, 2021, US telecom carriers require you to register an origination phone number before you can send SMS messages to US phone numbers. If you use SMS text messages in Amazon Cognito, you must register a phone number with Amazon Pinpoint. Amazon Cognito uses the registered number automatically. Otherwise, Amazon Cognito users who must receive SMS messages might not be able to sign up, activate their accounts, or sign in. If you have never used SMS text messages with Amazon Cognito or any other Amazon Web Services service, Amazon Simple Notification Service might place your account in the SMS sandbox. In sandbox mode , you can send messages only to verified phone numbers. After you test your app while in the sandbox environment, you can move out of the sandbox and into production.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.AdminInitiateAuth(new AdminInitiateAuthOperationRequest
    {
        XAmzTarget = XAmzTargetAdminInitiateAuth.AwsCognitoIdentityProviderServiceAdminInitiateAuth,
    });
}
catch (ApiException<AdminInitiateAuthError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminInitiateAuthOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminInitiateAuthOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminInitiateAuthError](src/AmazonCognito/Errors/AdminInitiateAuthError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminLinkProviderForUser(AdminLinkProviderForUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Links an existing user account in a user pool, or DestinationUser, to an identity from an external IdP, or SourceUser, based on a specified attribute name and value from the external IdP. This operation connects a local user profile with a user identity who hasn't yet signed in from their third-party IdP. When the user signs in with their IdP, they get access-control configuration from the local user profile. Linked local users can also sign in with SDK-based API operations like InitiateAuth after they sign in at least once through their IdP. For more information, see Linking federated users. The maximum number of federated identities linked to a user is five. Because this API allows a user with an external federated identity to sign in as a local user, it is critical that it only be used with external IdPs and linked attributes that you trust. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools AP

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.AdminLinkProviderForUser(new AdminLinkProviderForUserOperationRequest
    {
        XAmzTarget = XAmzTargetAdminLinkProviderForUser.AwsCognitoIdentityProviderServiceAdminLinkProviderForUser,
    });
}
catch (ApiException<AdminLinkProviderForUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminLinkProviderForUserOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminLinkProviderForUserOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminLinkProviderForUserError](src/AmazonCognito/Errors/AdminLinkProviderForUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminListDevices(AdminListDevicesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists a user's registered devices. Remembered devices are used in authentication services where you offer a "Remember me" option for users who you want to permit to sign in without MFA from a trusted device. Users can bypass MFA while your application performs device SRP authentication on the back end. For more information, see Working with devices. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.AdminListDevices(new AdminListDevicesOperationRequest
    {
        XAmzTarget = XAmzTargetAdminListDevices.AwsCognitoIdentityProviderServiceAdminListDevices,
    });
}
catch (ApiException<AdminListDevicesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminListDevicesOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminListDevicesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminListDevicesError](src/AmazonCognito/Errors/AdminListDevicesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminListGroupsForUser(AdminListGroupsForUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the groups that a user belongs to. User pool groups are identifiers that you can reference from the contents of ID and access tokens, and set preferred IAM roles for identity-pool authentication. For more information, see Adding groups to a user pool. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.AdminListGroupsForUser(new AdminListGroupsForUserOperationRequest
    {
        XAmzTarget = XAmzTargetAdminListGroupsForUser.AwsCognitoIdentityProviderServiceAdminListGroupsForUser,
    });
}
catch (ApiException<AdminListGroupsForUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminListGroupsForUserOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminListGroupsForUserOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminListGroupsForUserError](src/AmazonCognito/Errors/AdminListGroupsForUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminListUserAuthEvents(AdminListUserAuthEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Requests a history of user activity and any risks detected as part of Amazon Cognito threat protection. For more information, see Viewing user event history. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.AdminListUserAuthEvents(new AdminListUserAuthEventsOperationRequest
    {
        XAmzTarget = XAmzTargetAdminListUserAuthEvents.AwsCognitoIdentityProviderServiceAdminListUserAuthEvents,
    });
}
catch (ApiException<AdminListUserAuthEventsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminListUserAuthEventsOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminListUserAuthEventsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminListUserAuthEventsError](src/AmazonCognito/Errors/AdminListUserAuthEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminRemoveUserFromGroup(AdminRemoveUserFromGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given a username and a group name, removes them from the group. User pool groups are identifiers that you can reference from the contents of ID and access tokens, and set preferred IAM roles for identity-pool authentication. For more information, see Adding groups to a user pool. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.AdminRemoveUserFromGroup(new AdminRemoveUserFromGroupOperationRequest
    {
        XAmzTarget = XAmzTargetAdminRemoveUserFromGroup.AwsCognitoIdentityProviderServiceAdminRemoveUserFromGroup,
    });
}
catch (ApiException<AdminRemoveUserFromGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminRemoveUserFromGroupOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminRemoveUserFromGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminRemoveUserFromGroupError](src/AmazonCognito/Errors/AdminRemoveUserFromGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminResetUserPassword(AdminResetUserPasswordOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Begins the password reset process. Sets the requested user’s account into a RESET_REQUIRED status, and sends them a password-reset code. Your user pool also sends the user a notification with a reset code and the information that their password has been reset. At sign-in, your application or the managed login session receives a challenge to complete the reset by confirming the code and setting a new password. To use this API operation, your user pool must have self-service account recovery configured. This action might generate an SMS text message. Starting June 1, 2021, US telecom carriers require you to register an origination phone number before you can send SMS messages to US phone numbers. If you use SMS text messages in Amazon Cognito, you must register a phone number with Amazon Pinpoint. Amazon Cognito uses the registered number automatically. Otherwise, Amazon Cognito users who must receive SMS messages might not be able to sign up, activate their accounts, or sign in. If you have never used SMS text messages with Amazon Cognito or any other Amazon Web Services service, Amazon Simple Notification Service might place your account in the SMS sandbox. In sandbox mode , you ca

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.AdminResetUserPassword(new AdminResetUserPasswordOperationRequest
    {
        XAmzTarget = XAmzTargetAdminResetUserPassword.AwsCognitoIdentityProviderServiceAdminResetUserPassword,
    });
}
catch (ApiException<AdminResetUserPasswordError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminResetUserPasswordOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminResetUserPasswordOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminResetUserPasswordError](src/AmazonCognito/Errors/AdminResetUserPasswordError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminRespondToAuthChallenge(AdminRespondToAuthChallengeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Some API operations in a user pool generate a challenge, like a prompt for an MFA code, for device authentication that bypasses MFA, or for a custom authentication challenge. An AdminRespondToAuthChallenge API request provides the answer to that challenge, like a code or a secure remote password (SRP). The parameters of a response to an authentication challenge vary with the type of challenge. For more information about custom authentication challenges, see Custom authentication challenge Lambda triggers. This action might generate an SMS text message. Starting June 1, 2021, US telecom carriers require you to register an origination phone number before you can send SMS messages to US phone numbers. If you use SMS text messages in Amazon Cognito, you must register a phone number with Amazon Pinpoint. Amazon Cognito uses the registered number automatically. Otherwise, Amazon Cognito users who must receive SMS messages might not be able to sign up, activate their accounts, or sign in. If you have never used SMS text messages with Amazon Cognito or any other Amazon Web Services service, Amazon Simple Notification Service might place your account in the SMS sandbox. In sandbox mode , yo

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.AdminRespondToAuthChallenge(
        new AdminRespondToAuthChallengeOperationRequest
        {
            XAmzTarget = XAmzTargetAdminRespondToAuthChallenge.AwsCognitoIdentityProviderServiceAdminRespondToAuthChallenge,
        });
}
catch (ApiException<AdminRespondToAuthChallengeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminRespondToAuthChallengeOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminRespondToAuthChallengeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminRespondToAuthChallengeError](src/AmazonCognito/Errors/AdminRespondToAuthChallengeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminSetUserMfaPreference(AdminSetUserMfaPreferenceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the user's multi-factor authentication (MFA) preference, including which MFA options are activated, and if any are preferred. Only one factor can be set as preferred. The preferred MFA factor will be used to authenticate a user if multiple factors are activated. If multiple options are activated and no preference is set, a challenge to choose an MFA option will be returned during sign-in. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.AdminSetUserMfaPreference(new AdminSetUserMfaPreferenceOperationRequest
    {
        XAmzTarget = XAmzTargetAdminSetUserMfaPreference.AwsCognitoIdentityProviderServiceAdminSetUserMfaPreference,
    });
}
catch (ApiException<AdminSetUserMfaPreferenceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminSetUserMfaPreferenceOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminSetUserMfaPreferenceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminSetUserMfaPreferenceError](src/AmazonCognito/Errors/AdminSetUserMfaPreferenceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminSetUserPassword(AdminSetUserPasswordOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the specified user's password in a user pool. This operation administratively sets a temporary or permanent password for a user. With this operation, you can bypass self-service password changes and permit immediate sign-in with the password that you set. To do this, set Permanent to true. You can also set a new temporary password in this request, send it to a user, and require them to choose a new password on their next sign-in. To do this, set Permanent to false. If the password is temporary, the user's Status becomes FORCE_CHANGE_PASSWORD. When the user next tries to sign in, the InitiateAuth or AdminInitiateAuth response includes the NEW_PASSWORD_REQUIRED challenge. If the user doesn't sign in before the temporary password expires, they can no longer sign in and you must repeat this operation to set a temporary or permanent password for them. After the user sets a new password, or if you set a permanent password, their status becomes Confirmed. AdminSetUserPassword can set a password for the user profile that Amazon Cognito creates for third-party federated users. When you set a password, the federated user's status changes from EXTERNAL_PROVIDER to CONFIRMED. A user in th

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.AdminSetUserPassword(new AdminSetUserPasswordOperationRequest
    {
        XAmzTarget = XAmzTargetAdminSetUserPassword.AwsCognitoIdentityProviderServiceAdminSetUserPassword,
    });
}
catch (ApiException<AdminSetUserPasswordError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminSetUserPasswordOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminSetUserPasswordOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminSetUserPasswordError](src/AmazonCognito/Errors/AdminSetUserPasswordError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminSetUserSettings(AdminSetUserSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This action is no longer supported. You can use it to configure only SMS MFA. You can't use it to configure time-based one-time password (TOTP) software token MFA. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.AdminSetUserSettings(new AdminSetUserSettingsOperationRequest
    {
        XAmzTarget = XAmzTargetAdminSetUserSettings.AwsCognitoIdentityProviderServiceAdminSetUserSettings,
    });
}
catch (ApiException<AdminSetUserSettingsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminSetUserSettingsOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminSetUserSettingsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminSetUserSettingsError](src/AmazonCognito/Errors/AdminSetUserSettingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminUpdateAuthEventFeedback(AdminUpdateAuthEventFeedbackOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides the feedback for an authentication event generated by threat protection features. Your response indicates that you think that the event either was from a valid user or was an unwanted authentication attempt. This feedback improves the risk evaluation decision for the user pool as part of Amazon Cognito threat protection. To activate this setting, your user pool must be on the Plus tier. To train the threat-protection model to recognize trusted and untrusted sign-in characteristics, configure threat protection in audit-only mode and provide a mechanism for users or administrators to submit feedback. Your feedback can tell Amazon Cognito that a risk rating was assigned at a level you don't agree with. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.AdminUpdateAuthEventFeedback(
        new AdminUpdateAuthEventFeedbackOperationRequest
        {
            XAmzTarget = XAmzTargetAdminUpdateAuthEventFeedback.AwsCognitoIdentityProviderServiceAdminUpdateAuthEventFeedback,
        });
}
catch (ApiException<AdminUpdateAuthEventFeedbackError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminUpdateAuthEventFeedbackOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminUpdateAuthEventFeedbackOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminUpdateAuthEventFeedbackError](src/AmazonCognito/Errors/AdminUpdateAuthEventFeedbackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminUpdateDeviceStatus(AdminUpdateDeviceStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the status of a user's device so that it is marked as remembered or not remembered for the purpose of device authentication. Device authentication is a "remember me" mechanism that silently completes sign-in from trusted devices with a device key instead of a user-provided MFA code. This operation changes the status of a device without deleting it, so you can enable it again later. For more information about device authentication, see Working with devices. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.AdminUpdateDeviceStatus(new AdminUpdateDeviceStatusOperationRequest
    {
        XAmzTarget = XAmzTargetAdminUpdateDeviceStatus.AwsCognitoIdentityProviderServiceAdminUpdateDeviceStatus,
    });
}
catch (ApiException<AdminUpdateDeviceStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminUpdateDeviceStatusOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminUpdateDeviceStatusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminUpdateDeviceStatusError](src/AmazonCognito/Errors/AdminUpdateDeviceStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminUpdateUserAttributes(AdminUpdateUserAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the specified user's attributes. To delete an attribute from your user, submit the attribute in your API request with a blank value. For custom attributes, you must add a custom: prefix to the attribute name, for example custom:department. This operation can set a user's email address or phone number as verified and permit immediate sign-in in user pools that require verification of these attributes. To do this, set the email_verified or phone_number_verified attribute to true. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints This action might generate an SMS text message. Starting June 1, 2021, US telecom carriers require you to register an origination phone number before you can send SMS messages to US phone numbers. If you use SMS text messages in Amazon Cognito, you must register a phone number with Amazon Pinpoint. Amazon Cognito uses the registered numbe

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.AdminUpdateUserAttributes(new AdminUpdateUserAttributesOperationRequest
    {
        XAmzTarget = XAmzTargetAdminUpdateUserAttributes.AwsCognitoIdentityProviderServiceAdminUpdateUserAttributes,
    });
}
catch (ApiException<AdminUpdateUserAttributesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminUpdateUserAttributesOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminUpdateUserAttributesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminUpdateUserAttributesError](src/AmazonCognito/Errors/AdminUpdateUserAttributesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminUserGlobalSignOut(AdminUserGlobalSignOutOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Invalidates the identity, access, and refresh tokens that Amazon Cognito issued to a user. Call this operation with your administrative credentials when your user signs out of your app. This results in the following behavior. Amazon Cognito no longer accepts token-authorized user operations that you authorize with a signed-out user's access tokens. For more information, see Using the Amazon Cognito user pools API and user pool endpoints. Amazon Cognito returns an Access Token has been revoked error when your app attempts to authorize a user pools API request with a revoked access token that contains the scope aws.cognito.signin.user.admin. Amazon Cognito no longer accepts a signed-out user's ID token in a GetId request to an identity pool with ServerSideTokenCheck enabled for its user pool IdP configuration in CognitoIdentityProvider. Amazon Cognito no longer accepts a signed-out user's refresh tokens in refresh requests. Other requests might be valid until your user's token expires. This operation doesn't clear the managed login session cookie. To clear the session for a user who signed in with managed login or the classic hosted UI, direct their browser session to the logout endp

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.AdminUserGlobalSignOut(new AdminUserGlobalSignOutOperationRequest
    {
        XAmzTarget = XAmzTargetAdminUserGlobalSignOut.AwsCognitoIdentityProviderServiceAdminUserGlobalSignOut,
    });
}
catch (ApiException<AdminUserGlobalSignOutError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminUserGlobalSignOutOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminUserGlobalSignOutOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminUserGlobalSignOutError](src/AmazonCognito/Errors/AdminUserGlobalSignOutError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AssociateSoftwareToken(AssociateSoftwareTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Begins setup of time-based one-time password (TOTP) multi-factor authentication (MFA) for a user, with a unique private key that Amazon Cognito generates and returns in the API response. You can authorize an AssociateSoftwareToken request with either the user's access token, or a session string from a challenge response that you received from Amazon Cognito. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints. Authorize this action with a signed-in user's access token. It must include the scope aws.cognito.signin.user.admin.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.AssociateSoftwareToken(new AssociateSoftwareTokenOperationRequest
    {
        XAmzTarget = XAmzTargetAssociateSoftwareToken.AwsCognitoIdentityProviderServiceAssociateSoftwareToken,
    });
}
catch (ApiException<AssociateSoftwareTokenError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AssociateSoftwareTokenOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AssociateSoftwareTokenOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AssociateSoftwareTokenError](src/AmazonCognito/Errors/AssociateSoftwareTokenError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ChangePassword(ChangePasswordOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Changes the password for the currently signed-in user. Authorize this action with a signed-in user's access token. It must include the scope aws.cognito.signin.user.admin. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.ChangePassword(new ChangePasswordOperationRequest
    {
        XAmzTarget = XAmzTargetChangePassword.AwsCognitoIdentityProviderServiceChangePassword,
    });
}
catch (ApiException<ChangePasswordError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ChangePasswordOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ChangePasswordOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ChangePasswordError](src/AmazonCognito/Errors/ChangePasswordError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ConfirmDevice(ConfirmDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Confirms a device that a user wants to remember. A remembered device is a "Remember me on this device" option for user pools that perform authentication with the device key of a trusted device in the back end, instead of a user-provided MFA code. For more information about device authentication, see Working with user devices in your user pool. Authorize this action with a signed-in user's access token. It must include the scope aws.cognito.signin.user.admin. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.ConfirmDevice(new ConfirmDeviceOperationRequest
    {
        XAmzTarget = XAmzTargetConfirmDevice.AwsCognitoIdentityProviderServiceConfirmDevice,
    });
}
catch (ApiException<ConfirmDeviceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConfirmDeviceOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ConfirmDeviceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ConfirmDeviceError](src/AmazonCognito/Errors/ConfirmDeviceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ConfirmForgotPassword(ConfirmForgotPasswordOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This public API operation accepts a confirmation code that Amazon Cognito sent to a user and accepts a new password for that user. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.ConfirmForgotPassword(new ConfirmForgotPasswordOperationRequest
    {
        XAmzTarget = XAmzTargetConfirmForgotPassword.AwsCognitoIdentityProviderServiceConfirmForgotPassword,
    });
}
catch (ApiException<ConfirmForgotPasswordError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConfirmForgotPasswordOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ConfirmForgotPasswordOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ConfirmForgotPasswordError](src/AmazonCognito/Errors/ConfirmForgotPasswordError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ConfirmSignUp(ConfirmSignUpOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Confirms the account of a new user. This public API operation submits a code that Amazon Cognito sent to your user when they signed up in your user pool. After your user enters their code, they confirm ownership of the email address or phone number that they provided, and their user account becomes active. Depending on your user pool configuration, your users will receive their confirmation code in an email or SMS message. Local users who signed up in your user pool are the only type of user who can confirm sign-up with a code. Users who federate through an external identity provider (IdP) have already been confirmed by their IdP. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.ConfirmSignUp(new ConfirmSignUpOperationRequest
    {
        XAmzTarget = XAmzTargetConfirmSignUp.AwsCognitoIdentityProviderServiceConfirmSignUp,
    });
}
catch (ApiException<ConfirmSignUpError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConfirmSignUpOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ConfirmSignUpOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ConfirmSignUpError](src/AmazonCognito/Errors/ConfirmSignUpError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateGroup(CreateGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new group in the specified user pool. For more information about user pool groups, see Adding groups to a user pool. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.CreateGroup(new CreateGroupOperationRequest
    {
        XAmzTarget = XAmzTargetCreateGroup.AwsCognitoIdentityProviderServiceCreateGroup,
    });
}
catch (ApiException<CreateGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGroupOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/CreateGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[CreateGroupError](src/AmazonCognito/Errors/CreateGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateIdentityProvider(CreateIdentityProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a configuration and trust relationship between a third-party identity provider (IdP) and a user pool. Amazon Cognito accepts sign-in with third-party identity providers through managed login and OIDC relying-party libraries. For more information, see Third-party IdP sign-in. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.CreateIdentityProvider(new CreateIdentityProviderOperationRequest
    {
        XAmzTarget = XAmzTargetCreateIdentityProvider.AwsCognitoIdentityProviderServiceCreateIdentityProvider,
    });
}
catch (ApiException<CreateIdentityProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateIdentityProviderOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/CreateIdentityProviderOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[CreateIdentityProviderError](src/AmazonCognito/Errors/CreateIdentityProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateResourceServer(CreateResourceServerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new OAuth2.0 resource server and defines custom scopes within it. Resource servers are associated with custom scopes and machine-to-machine (M2M) authorization. For more information, see Access control with resource servers. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.CreateResourceServer(new CreateResourceServerOperationRequest
    {
        XAmzTarget = XAmzTargetCreateResourceServer.AwsCognitoIdentityProviderServiceCreateResourceServer,
    });
}
catch (ApiException<CreateResourceServerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateResourceServerOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/CreateResourceServerOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[CreateResourceServerError](src/AmazonCognito/Errors/CreateResourceServerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateUserImportJob(CreateUserImportJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a user import job. You can import users into user pools from a comma-separated values (CSV) file without adding Amazon Cognito MAU costs to your Amazon Web Services bill. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.CreateUserImportJob(new CreateUserImportJobOperationRequest
    {
        XAmzTarget = XAmzTargetCreateUserImportJob.AwsCognitoIdentityProviderServiceCreateUserImportJob,
    });
}
catch (ApiException<CreateUserImportJobError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateUserImportJobOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/CreateUserImportJobOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[CreateUserImportJobError](src/AmazonCognito/Errors/CreateUserImportJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateUserPool(CreateUserPoolOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new Amazon Cognito user pool. This operation sets basic and advanced configuration options. If you don't provide a value for an attribute, Amazon Cognito sets it to its default value. This action might generate an SMS text message. Starting June 1, 2021, US telecom carriers require you to register an origination phone number before you can send SMS messages to US phone numbers. If you use SMS text messages in Amazon Cognito, you must register a phone number with Amazon Pinpoint. Amazon Cognito uses the registered number automatically. Otherwise, Amazon Cognito users who must receive SMS messages might not be able to sign up, activate their accounts, or sign in. If you have never used SMS text messages with Amazon Cognito or any other Amazon Web Services service, Amazon Simple Notification Service might place your account in the SMS sandbox. In sandbox mode , you can send messages only to verified phone numbers. After you test your app while in the sandbox environment, you can move out of the sandbox and into production. For more information, see SMS message settings for Amazon Cognito user pools in the Amazon Cognito Developer Guide. Amazon Cognito evaluates Identity and

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.CreateUserPool(new CreateUserPoolOperationRequest
    {
        XAmzTarget = XAmzTargetCreateUserPool.AwsCognitoIdentityProviderServiceCreateUserPool,
    });
}
catch (ApiException<CreateUserPoolError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateUserPoolOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/CreateUserPoolOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[CreateUserPoolError](src/AmazonCognito/Errors/CreateUserPoolError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateUserPoolClient(CreateUserPoolClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an app client in a user pool. This operation sets basic and advanced configuration options. Unlike app clients created in the console, Amazon Cognito doesn't automatically assign a branding style to app clients that you configure with this API operation. Managed login and classic hosted UI pages aren't available for your client until after you apply a branding style. If you don't provide a value for an attribute, Amazon Cognito sets it to its default value. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.CreateUserPoolClient(new CreateUserPoolClientOperationRequest
    {
        XAmzTarget = XAmzTargetCreateUserPoolClient.AwsCognitoIdentityProviderServiceCreateUserPoolClient,
    });
}
catch (ApiException<CreateUserPoolClientError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateUserPoolClientOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/CreateUserPoolClientOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[CreateUserPoolClientError](src/AmazonCognito/Errors/CreateUserPoolClientError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateUserPoolDomain(CreateUserPoolDomainOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A user pool domain hosts managed login, an authorization server and web server for authentication in your application. This operation creates a new user pool prefix domain or custom domain and sets the managed login branding version. Set the branding version to 1 for hosted UI (classic) or 2 for managed login. When you choose a custom domain, you must provide an SSL certificate in the US East (N. Virginia) Amazon Web Services Region in your request. Your prefix domain might take up to one minute to take effect. Your custom domain is online within five minutes, but it can take up to one hour to distribute your SSL certificate. For more information about adding a custom domain to your user pool, see Configuring a user pool domain. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.CreateUserPoolDomain(new CreateUserPoolDomainOperationRequest
    {
        XAmzTarget = XAmzTargetCreateUserPoolDomain.AwsCognitoIdentityProviderServiceCreateUserPoolDomain,
    });
}
catch (ApiException<CreateUserPoolDomainError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateUserPoolDomainOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/CreateUserPoolDomainOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[CreateUserPoolDomainError](src/AmazonCognito/Errors/CreateUserPoolDomainError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteGroup(DeleteGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a group from the specified user pool. When you delete a group, that group no longer contributes to users' cognito:preferred_group or cognito:groups claims, and no longer influence access-control decision that are based on group membership. For more information about user pool groups, see Adding groups to a user pool. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.DeleteGroup(new DeleteGroupOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteGroup.AwsCognitoIdentityProviderServiceDeleteGroup,
    });
}
catch (ApiException<DeleteGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteGroupOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DeleteGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DeleteGroupError](src/AmazonCognito/Errors/DeleteGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteIdentityProvider(DeleteIdentityProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a user pool identity provider (IdP). After you delete an IdP, users can no longer sign in to your user pool through that IdP. For more information about user pool IdPs, see Third-party IdP sign-in. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.DeleteIdentityProvider(new DeleteIdentityProviderOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteIdentityProvider.AwsCognitoIdentityProviderServiceDeleteIdentityProvider,
    });
}
catch (ApiException<DeleteIdentityProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteIdentityProviderOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DeleteIdentityProviderOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DeleteIdentityProviderError](src/AmazonCognito/Errors/DeleteIdentityProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteResourceServer(DeleteResourceServerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a resource server. After you delete a resource server, users can no longer generate access tokens with scopes that are associate with that resource server. Resource servers are associated with custom scopes and machine-to-machine (M2M) authorization. For more information, see Access control with resource servers. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.DeleteResourceServer(new DeleteResourceServerOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteResourceServer.AwsCognitoIdentityProviderServiceDeleteResourceServer,
    });
}
catch (ApiException<DeleteResourceServerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteResourceServerOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DeleteResourceServerOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DeleteResourceServerError](src/AmazonCognito/Errors/DeleteResourceServerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteUser(DeleteUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the profile of the currently signed-in user. A deleted user profile can no longer be used to sign in and can't be restored. Authorize this action with a signed-in user's access token. It must include the scope aws.cognito.signin.user.admin. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.DeleteUser(new DeleteUserOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteUser.AwsCognitoIdentityProviderServiceDeleteUser,
    });
}
catch (ApiException<DeleteUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteUserOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DeleteUserOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DeleteUserError](src/AmazonCognito/Errors/DeleteUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteUserAttributes(DeleteUserAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes attributes from the currently signed-in user. For example, your application can submit a request to this operation when a user wants to remove their birthdate attribute value. Authorize this action with a signed-in user's access token. It must include the scope aws.cognito.signin.user.admin. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.DeleteUserAttributes(new DeleteUserAttributesOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteUserAttributes.AwsCognitoIdentityProviderServiceDeleteUserAttributes,
    });
}
catch (ApiException<DeleteUserAttributesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteUserAttributesOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DeleteUserAttributesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DeleteUserAttributesError](src/AmazonCognito/Errors/DeleteUserAttributesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteUserPool(DeleteUserPoolOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a user pool. After you delete a user pool, users can no longer sign in to any associated applications. When you delete a user pool, it's no longer visible or operational in your Amazon Web Services account. Amazon Cognito retains deleted user pools in an inactive state for 14 days, then begins a cleanup process that fully removes them from Amazon Web Services systems. In case of accidental deletion, contact Amazon Web Services Support within 14 days for restoration assistance. Amazon Cognito begins full deletion of all resources from deleted user pools after 14 days. In the case of large user pools, the cleanup process might take significant additional time before all user data is permanently deleted.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.DeleteUserPool(new DeleteUserPoolOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteUserPool.AwsCognitoIdentityProviderServiceDeleteUserPool,
    });
}
catch (ApiException<DeleteUserPoolError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteUserPoolOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DeleteUserPoolOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DeleteUserPoolError](src/AmazonCognito/Errors/DeleteUserPoolError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteUserPoolClient(DeleteUserPoolClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a user pool app client. After you delete an app client, users can no longer sign in to the associated application.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.DeleteUserPoolClient(new DeleteUserPoolClientOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteUserPoolClient.AwsCognitoIdentityProviderServiceDeleteUserPoolClient,
    });
}
catch (ApiException<DeleteUserPoolClientError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteUserPoolClientOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DeleteUserPoolClientOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DeleteUserPoolClientError](src/AmazonCognito/Errors/DeleteUserPoolClientError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteUserPoolDomain(DeleteUserPoolDomainOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given a user pool ID and domain identifier, deletes a user pool domain. After you delete a user pool domain, your managed login pages and authorization server are no longer available.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.DeleteUserPoolDomain(new DeleteUserPoolDomainOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteUserPoolDomain.AwsCognitoIdentityProviderServiceDeleteUserPoolDomain,
    });
}
catch (ApiException<DeleteUserPoolDomainError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteUserPoolDomainOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DeleteUserPoolDomainOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DeleteUserPoolDomainError](src/AmazonCognito/Errors/DeleteUserPoolDomainError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeIdentityProvider(DescribeIdentityProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given a user pool ID and identity provider (IdP) name, returns details about the IdP.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.DescribeIdentityProvider(new DescribeIdentityProviderOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeIdentityProvider.AwsCognitoIdentityProviderServiceDescribeIdentityProvider,
    });
}
catch (ApiException<DescribeIdentityProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeIdentityProviderOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DescribeIdentityProviderOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DescribeIdentityProviderError](src/AmazonCognito/Errors/DescribeIdentityProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeResourceServer(DescribeResourceServerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a resource server. For more information about resource servers, see Access control with resource servers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.DescribeResourceServer(new DescribeResourceServerOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeResourceServer.AwsCognitoIdentityProviderServiceDescribeResourceServer,
    });
}
catch (ApiException<DescribeResourceServerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeResourceServerOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DescribeResourceServerOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DescribeResourceServerError](src/AmazonCognito/Errors/DescribeResourceServerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeRiskConfiguration(DescribeRiskConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given an app client or user pool ID where threat protection is configured, describes the risk configuration. This operation returns details about adaptive authentication, compromised credentials, and IP-address allow- and denylists. For more information about threat protection, see Threat protection.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.DescribeRiskConfiguration(new DescribeRiskConfigurationOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeRiskConfiguration.AwsCognitoIdentityProviderServiceDescribeRiskConfiguration,
    });
}
catch (ApiException<DescribeRiskConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeRiskConfigurationOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DescribeRiskConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DescribeRiskConfigurationError](src/AmazonCognito/Errors/DescribeRiskConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeUserImportJob(DescribeUserImportJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes a user import job. For more information about user CSV import, see Importing users from a CSV file.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.DescribeUserImportJob(new DescribeUserImportJobOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeUserImportJob.AwsCognitoIdentityProviderServiceDescribeUserImportJob,
    });
}
catch (ApiException<DescribeUserImportJobError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeUserImportJobOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DescribeUserImportJobOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DescribeUserImportJobError](src/AmazonCognito/Errors/DescribeUserImportJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeUserPool(DescribeUserPoolOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given a user pool ID, returns configuration information. This operation is useful when you want to inspect an existing user pool and programmatically replicate the configuration to another user pool. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.DescribeUserPool(new DescribeUserPoolOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeUserPool.AwsCognitoIdentityProviderServiceDescribeUserPool,
    });
}
catch (ApiException<DescribeUserPoolError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeUserPoolOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DescribeUserPoolOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DescribeUserPoolError](src/AmazonCognito/Errors/DescribeUserPoolError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeUserPoolClient(DescribeUserPoolClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given an app client ID, returns configuration information. This operation is useful when you want to inspect an existing app client and programmatically replicate the configuration to another app client. For more information about app clients, see App clients. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.DescribeUserPoolClient(new DescribeUserPoolClientOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeUserPoolClient.AwsCognitoIdentityProviderServiceDescribeUserPoolClient,
    });
}
catch (ApiException<DescribeUserPoolClientError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeUserPoolClientOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DescribeUserPoolClientOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DescribeUserPoolClientError](src/AmazonCognito/Errors/DescribeUserPoolClientError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeUserPoolDomain(DescribeUserPoolDomainOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given a user pool domain name, returns information about the domain configuration. This operation doesn't return results when you query a prefix domain in a secondary Region. Prefix domains are Region-specific and can only be described in the Region where they were created. To describe a prefix domain for a replica user pool, make the request to the primary Region's endpoint. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.DescribeUserPoolDomain(new DescribeUserPoolDomainOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeUserPoolDomain.AwsCognitoIdentityProviderServiceDescribeUserPoolDomain,
    });
}
catch (ApiException<DescribeUserPoolDomainError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeUserPoolDomainOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DescribeUserPoolDomainOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DescribeUserPoolDomainError](src/AmazonCognito/Errors/DescribeUserPoolDomainError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ForgetDevice(ForgetDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given a device key, deletes a remembered device as the currently signed-in user. For more information about device authentication, see Working with user devices in your user pool. Authorize this action with a signed-in user's access token. It must include the scope aws.cognito.signin.user.admin. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.ForgetDevice(new ForgetDeviceOperationRequest
    {
        XAmzTarget = XAmzTargetForgetDevice.AwsCognitoIdentityProviderServiceForgetDevice,
    });
}
catch (ApiException<ForgetDeviceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ForgetDeviceOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ForgetDeviceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ForgetDeviceError](src/AmazonCognito/Errors/ForgetDeviceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ForgotPassword(ForgotPasswordOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends a password-reset confirmation code to the email address or phone number of the requested username. The message delivery method is determined by the user's available attributes and the AccountRecoverySetting configuration of the user pool. For the Username parameter, you can use the username or an email, phone, or preferred username alias. If neither a verified phone number nor a verified email exists, Amazon Cognito responds with an InvalidParameterException error . If your app client has a client secret and you don't provide a SECRET_HASH parameter, this API returns NotAuthorizedException. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints. This action might generate an SMS text message. Starting June 1, 2021, US telecom carriers require you to register an origination phone number before you can send SMS messages to US phone numbers. If you use SMS text message

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.ForgotPassword(new ForgotPasswordOperationRequest
    {
        XAmzTarget = XAmzTargetForgotPassword.AwsCognitoIdentityProviderServiceForgotPassword,
    });
}
catch (ApiException<ForgotPasswordError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ForgotPasswordOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ForgotPasswordOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ForgotPasswordError](src/AmazonCognito/Errors/ForgotPasswordError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetCsvHeader(GetCsvHeaderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given a user pool ID, generates a comma-separated value (CSV) list populated with available user attributes in the user pool. This list is the header for the CSV file that determines the users in a user import job. Save the content of CSVHeader in the response as a .csv file and populate it with the usernames and attributes of users that you want to import. For more information about CSV user import, see Importing users from a CSV file. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.GetCsvHeader(new GetCsvHeaderOperationRequest
    {
        XAmzTarget = XAmzTargetGetCsvHeader.AwsCognitoIdentityProviderServiceGetCsvHeader,
    });
}
catch (ApiException<GetCsvHeaderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCsvHeaderOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/GetCsvHeaderOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[GetCsvHeaderError](src/AmazonCognito/Errors/GetCsvHeaderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetDevice(GetDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given a device key, returns information about a remembered device for the current user. For more information about device authentication, see Working with user devices in your user pool. Authorize this action with a signed-in user's access token. It must include the scope aws.cognito.signin.user.admin. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.GetDevice(new GetDeviceOperationRequest
    {
        XAmzTarget = XAmzTargetGetDevice.AwsCognitoIdentityProviderServiceGetDevice,
    });
}
catch (ApiException<GetDeviceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetDeviceOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/GetDeviceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[GetDeviceError](src/AmazonCognito/Errors/GetDeviceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetGroup(GetGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given a user pool ID and a group name, returns information about the user group. For more information about user pool groups, see Adding groups to a user pool. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.GetGroup(new GetGroupOperationRequest
    {
        XAmzTarget = XAmzTargetGetGroup.AwsCognitoIdentityProviderServiceGetGroup,
    });
}
catch (ApiException<GetGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetGroupOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/GetGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[GetGroupError](src/AmazonCognito/Errors/GetGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetIdentityProviderByIdentifier(GetIdentityProviderByIdentifierOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given the identifier of an identity provider (IdP), for example examplecorp, returns information about the user pool configuration for that IdP. For more information about IdPs, see Third-party IdP sign-in.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.GetIdentityProviderByIdentifier(
        new GetIdentityProviderByIdentifierOperationRequest
        {
            XAmzTarget = XAmzTargetGetIdentityProviderByIdentifier.AwsCognitoIdentityProviderServiceGetIdentityProviderByIdentifier,
        });
}
catch (ApiException<GetIdentityProviderByIdentifierError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIdentityProviderByIdentifierOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/GetIdentityProviderByIdentifierOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[GetIdentityProviderByIdentifierError](src/AmazonCognito/Errors/GetIdentityProviderByIdentifierError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetLogDeliveryConfiguration(GetLogDeliveryConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given a user pool ID, returns the logging configuration. User pools can export message-delivery error and threat-protection activity logs to external Amazon Web Services services. For more information, see Exporting user pool logs. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.GetLogDeliveryConfiguration(
        new GetLogDeliveryConfigurationOperationRequest
        {
            XAmzTarget = XAmzTargetGetLogDeliveryConfiguration.AwsCognitoIdentityProviderServiceGetLogDeliveryConfiguration,
        });
}
catch (ApiException<GetLogDeliveryConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLogDeliveryConfigurationOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/GetLogDeliveryConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[GetLogDeliveryConfigurationError](src/AmazonCognito/Errors/GetLogDeliveryConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetSigningCertificate(GetSigningCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given a user pool ID, returns the signing certificate for SAML 2.0 federation. Issued certificates are valid for 10 years from the date of issue. Amazon Cognito issues and assigns a new signing certificate annually. This renewal process returns a new value in the response to GetSigningCertificate, but doesn't invalidate the original certificate. For more information, see Signing SAML requests. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.GetSigningCertificate(new GetSigningCertificateOperationRequest
    {
        XAmzTarget = XAmzTargetGetSigningCertificate.AwsCognitoIdentityProviderServiceGetSigningCertificate,
    });
}
catch (ApiException<GetSigningCertificateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSigningCertificateOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/GetSigningCertificateOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[GetSigningCertificateError](src/AmazonCognito/Errors/GetSigningCertificateError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetUiCustomization(GetUiCustomizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given a user pool ID or app client, returns information about classic hosted UI branding that you applied, if any. Returns user-pool level branding information if no app client branding is applied, or if you don't specify an app client ID. Returns an empty object if you haven't applied hosted UI branding to either the client or the user pool. For more information, see Hosted UI (classic) branding.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.GetUiCustomization(new GetUiCustomizationOperationRequest
    {
        XAmzTarget = XAmzTargetGetUiCustomization.AwsCognitoIdentityProviderServiceGetUiCustomization,
    });
}
catch (ApiException<GetUiCustomizationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetUiCustomizationOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/GetUiCustomizationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[GetUiCustomizationError](src/AmazonCognito/Errors/GetUiCustomizationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetUser(GetUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets user attributes and and MFA settings for the currently signed-in user. Authorize this action with a signed-in user's access token. It must include the scope aws.cognito.signin.user.admin. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.GetUser(new GetUserOperationRequest
    {
        XAmzTarget = XAmzTargetGetUser.AwsCognitoIdentityProviderServiceGetUser,
    });
}
catch (ApiException<GetUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetUserOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/GetUserOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[GetUserError](src/AmazonCognito/Errors/GetUserError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetUserAttributeVerificationCode(GetUserAttributeVerificationCodeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given an attribute name, sends a user attribute verification code for the specified attribute name to the currently signed-in user. Authorize this action with a signed-in user's access token. It must include the scope aws.cognito.signin.user.admin. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints. This action might generate an SMS text message. Starting June 1, 2021, US telecom carriers require you to register an origination phone number before you can send SMS messages to US phone numbers. If you use SMS text messages in Amazon Cognito, you must register a phone number with Amazon Pinpoint. Amazon Cognito uses the registered number automatically. Otherwise, Amazon Cognito users who must receive SMS messages might not be able to sign up, activate their accounts, or sign in. If you have never used SMS text messages with Amazon Cognito or any other Amazon Web Services

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.GetUserAttributeVerificationCode(
        new GetUserAttributeVerificationCodeOperationRequest
        {
            XAmzTarget = XAmzTargetGetUserAttributeVerificationCode.AwsCognitoIdentityProviderServiceGetUserAttributeVerificationCode,
        });
}
catch (ApiException<GetUserAttributeVerificationCodeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetUserAttributeVerificationCodeOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/GetUserAttributeVerificationCodeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[GetUserAttributeVerificationCodeError](src/AmazonCognito/Errors/GetUserAttributeVerificationCodeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetUserPoolMfaConfig(GetUserPoolMfaConfigOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given a user pool ID, returns configuration for sign-in with WebAuthn authenticators and for multi-factor authentication (MFA). This operation describes the following: The WebAuthn relying party (RP) ID and user-verification settings. The required, optional, or disabled state of MFA for all user pool users. The message templates for email and SMS MFA. The enabled or disabled state of time-based one-time password (TOTP) MFA. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.GetUserPoolMfaConfig(new GetUserPoolMfaConfigOperationRequest
    {
        XAmzTarget = XAmzTargetGetUserPoolMfaConfig.AwsCognitoIdentityProviderServiceGetUserPoolMfaConfig,
    });
}
catch (ApiException<GetUserPoolMfaConfigError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetUserPoolMfaConfigOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/GetUserPoolMfaConfigOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[GetUserPoolMfaConfigError](src/AmazonCognito/Errors/GetUserPoolMfaConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GlobalSignOut(GlobalSignOutOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Invalidates the identity, access, and refresh tokens that Amazon Cognito issued to a user. Call this operation when your user signs out of your app. This results in the following behavior. Amazon Cognito no longer accepts token-authorized user operations that you authorize with a signed-out user's access tokens. For more information, see Using the Amazon Cognito user pools API and user pool endpoints. Amazon Cognito returns an Access Token has been revoked error when your app attempts to authorize a user pools API request with a revoked access token that contains the scope aws.cognito.signin.user.admin. Amazon Cognito no longer accepts a signed-out user's ID token in a GetId request to an identity pool with ServerSideTokenCheck enabled for its user pool IdP configuration in CognitoIdentityProvider. Amazon Cognito no longer accepts a signed-out user's refresh tokens in refresh requests. Other requests might be valid until your user's token expires. This operation doesn't clear the managed login session cookie. To clear the session for a user who signed in with managed login or the classic hosted UI, direct their browser session to the logout endpoint. Authorize this action with a si

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.GlobalSignOut(new GlobalSignOutOperationRequest
    {
        XAmzTarget = XAmzTargetGlobalSignOut.AwsCognitoIdentityProviderServiceGlobalSignOut,
    });
}
catch (ApiException<GlobalSignOutError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GlobalSignOutOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/GlobalSignOutOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[GlobalSignOutError](src/AmazonCognito/Errors/GlobalSignOutError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task InitiateAuth(InitiateAuthOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Declares an authentication flow and initiates sign-in for a user in the Amazon Cognito user directory. Amazon Cognito might respond with an additional challenge or an AuthenticationResult that contains the outcome of a successful authentication. You can't sign in a user with a federated IdP with InitiateAuth. For more information, see Authentication. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints. This action might generate an SMS text message. Starting June 1, 2021, US telecom carriers require you to register an origination phone number before you can send SMS messages to US phone numbers. If you use SMS text messages in Amazon Cognito, you must register a phone number with Amazon Pinpoint. Amazon Cognito uses the registered number automatically. Otherwise, Amazon Cognito users who must receive SMS messages might not be able to sign up, activate their accounts, o

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.InitiateAuth(new InitiateAuthOperationRequest
    {
        XAmzTarget = XAmzTargetInitiateAuth.AwsCognitoIdentityProviderServiceInitiateAuth,
    });
}
catch (ApiException<InitiateAuthError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InitiateAuthOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/InitiateAuthOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[InitiateAuthError](src/AmazonCognito/Errors/InitiateAuthError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListDevices(ListDevicesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the devices that Amazon Cognito has registered to the currently signed-in user. For more information about device authentication, see Working with user devices in your user pool. Authorize this action with a signed-in user's access token. It must include the scope aws.cognito.signin.user.admin. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.ListDevices(new ListDevicesOperationRequest
    {
        XAmzTarget = XAmzTargetListDevices.AwsCognitoIdentityProviderServiceListDevices,
    });
}
catch (ApiException<ListDevicesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDevicesOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ListDevicesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ListDevicesError](src/AmazonCognito/Errors/ListDevicesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListGroups(ListGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given a user pool ID, returns user pool groups and their details. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.ListGroups(new ListGroupsOperationRequest
    {
        XAmzTarget = XAmzTargetListGroups.AwsCognitoIdentityProviderServiceListGroups,
    });
}
catch (ApiException<ListGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListGroupsOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ListGroupsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ListGroupsError](src/AmazonCognito/Errors/ListGroupsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListIdentityProviders(ListIdentityProvidersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given a user pool ID, returns information about configured identity providers (IdPs). For more information about IdPs, see Third-party IdP sign-in. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.ListIdentityProviders(new ListIdentityProvidersOperationRequest
    {
        XAmzTarget = XAmzTargetListIdentityProviders.AwsCognitoIdentityProviderServiceListIdentityProviders,
    });
}
catch (ApiException<ListIdentityProvidersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIdentityProvidersOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ListIdentityProvidersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ListIdentityProvidersError](src/AmazonCognito/Errors/ListIdentityProvidersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListResourceServers(ListResourceServersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given a user pool ID, returns all resource servers and their details. For more information about resource servers, see Access control with resource servers. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.ListResourceServers(new ListResourceServersOperationRequest
    {
        XAmzTarget = XAmzTargetListResourceServers.AwsCognitoIdentityProviderServiceListResourceServers,
    });
}
catch (ApiException<ListResourceServersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListResourceServersOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ListResourceServersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ListResourceServersError](src/AmazonCognito/Errors/ListResourceServersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource2(ListTagsForResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the tags that are assigned to an Amazon Cognito user pool. For more information, see Tagging resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.ListTagsForResource2(new ListTagsForResource2Request
    {
        XAmzTarget = XAmzTargetListTagsForResource.AwsCognitoIdentityProviderServiceListTagsForResource,
    });
}
catch (ApiException<ListTagsForResource2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResource2Request](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ListTagsForResource2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResource2Error](src/AmazonCognito/Errors/ListTagsForResource2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListUserImportJobs(ListUserImportJobsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given a user pool ID, returns user import jobs and their details. Import jobs are retained in user pool configuration so that you can stage, stop, start, review, and delete them. For more information about user import, see Importing users from a CSV file. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.ListUserImportJobs(new ListUserImportJobsOperationRequest
    {
        XAmzTarget = XAmzTargetListUserImportJobs.AwsCognitoIdentityProviderServiceListUserImportJobs,
    });
}
catch (ApiException<ListUserImportJobsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListUserImportJobsOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ListUserImportJobsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ListUserImportJobsError](src/AmazonCognito/Errors/ListUserImportJobsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListUserPoolClients(ListUserPoolClientsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given a user pool ID, lists app clients. App clients are sets of rules for the access that you want a user pool to grant to one application. For more information, see App clients. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.ListUserPoolClients(new ListUserPoolClientsOperationRequest
    {
        XAmzTarget = XAmzTargetListUserPoolClients.AwsCognitoIdentityProviderServiceListUserPoolClients,
    });
}
catch (ApiException<ListUserPoolClientsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListUserPoolClientsOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ListUserPoolClientsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ListUserPoolClientsError](src/AmazonCognito/Errors/ListUserPoolClientsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListUserPools(ListUserPoolsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists user pools and their details in the current Amazon Web Services account. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.ListUserPools(new ListUserPoolsOperationRequest
    {
        XAmzTarget = XAmzTargetListUserPools.AwsCognitoIdentityProviderServiceListUserPools,
    });
}
catch (ApiException<ListUserPoolsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListUserPoolsOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ListUserPoolsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ListUserPoolsError](src/AmazonCognito/Errors/ListUserPoolsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListUsers(ListUsersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given a user pool ID, returns a list of users and their basic details in a user pool. This operation is eventually consistent. You might experience a delay before results are up-to-date. To validate the existence or configuration of an individual user, use AdminGetUser. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.ListUsers(new ListUsersOperationRequest
    {
        XAmzTarget = XAmzTargetListUsers.AwsCognitoIdentityProviderServiceListUsers,
    });
}
catch (ApiException<ListUsersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListUsersOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ListUsersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ListUsersError](src/AmazonCognito/Errors/ListUsersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListUsersInGroup(ListUsersInGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given a user pool ID and a group name, returns a list of users in the group. For more information about user pool groups, see Adding groups to a user pool. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.ListUsersInGroup(new ListUsersInGroupOperationRequest
    {
        XAmzTarget = XAmzTargetListUsersInGroup.AwsCognitoIdentityProviderServiceListUsersInGroup,
    });
}
catch (ApiException<ListUsersInGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListUsersInGroupOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ListUsersInGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ListUsersInGroupError](src/AmazonCognito/Errors/ListUsersInGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ResendConfirmationCode(ResendConfirmationCodeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Resends the code that confirms a new account for a user who has signed up in your user pool. Amazon Cognito sends confirmation codes to the user attribute in the AutoVerifiedAttributes property of your user pool. When you prompt new users for the confirmation code, include a "Resend code" option that generates a call to this API operation. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints. This action might generate an SMS text message. Starting June 1, 2021, US telecom carriers require you to register an origination phone number before you can send SMS messages to US phone numbers. If you use SMS text messages in Amazon Cognito, you must register a phone number with Amazon Pinpoint. Amazon Cognito uses the registered number automatically. Otherwise, Amazon Cognito users who must receive SMS messages might not be able to sign up, activate their accounts, or sign in.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.ResendConfirmationCode(new ResendConfirmationCodeOperationRequest
    {
        XAmzTarget = XAmzTargetResendConfirmationCode.AwsCognitoIdentityProviderServiceResendConfirmationCode,
    });
}
catch (ApiException<ResendConfirmationCodeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResendConfirmationCodeOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ResendConfirmationCodeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ResendConfirmationCodeError](src/AmazonCognito/Errors/ResendConfirmationCodeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RespondToAuthChallenge(RespondToAuthChallengeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Some API operations in a user pool generate a challenge, like a prompt for an MFA code, for device authentication that bypasses MFA, or for a custom authentication challenge. A RespondToAuthChallenge API request provides the answer to that challenge, like a code or a secure remote password (SRP). The parameters of a response to an authentication challenge vary with the type of challenge. For more information about custom authentication challenges, see Custom authentication challenge Lambda triggers. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints. This action might generate an SMS text message. Starting June 1, 2021, US telecom carriers require you to register an origination phone number before you can send SMS messages to US phone numbers. If you use SMS text messages in Amazon Cognito, you must register a phone number with Amazon Pinpoint. Amazon Cognito uses the

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.RespondToAuthChallenge(new RespondToAuthChallengeOperationRequest
    {
        XAmzTarget = XAmzTargetRespondToAuthChallenge.AwsCognitoIdentityProviderServiceRespondToAuthChallenge,
    });
}
catch (ApiException<RespondToAuthChallengeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RespondToAuthChallengeOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/RespondToAuthChallengeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[RespondToAuthChallengeError](src/AmazonCognito/Errors/RespondToAuthChallengeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RevokeToken(RevokeTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Revokes all of the access tokens generated by, and at the same time as, the specified refresh token. After a token is revoked, you can't use the revoked token to access Amazon Cognito user APIs, or to authorize access to your resource server. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.RevokeToken(new RevokeTokenOperationRequest
    {
        XAmzTarget = XAmzTargetRevokeToken.AwsCognitoIdentityProviderServiceRevokeToken,
    });
}
catch (ApiException<RevokeTokenError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RevokeTokenOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/RevokeTokenOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[RevokeTokenError](src/AmazonCognito/Errors/RevokeTokenError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetLogDeliveryConfiguration(SetLogDeliveryConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets up or modifies the logging configuration of a user pool. User pools can export user notification logs and, when threat protection is active, user-activity logs. For more information, see Exporting user pool logs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.SetLogDeliveryConfiguration(
        new SetLogDeliveryConfigurationOperationRequest
        {
            XAmzTarget = XAmzTargetSetLogDeliveryConfiguration.AwsCognitoIdentityProviderServiceSetLogDeliveryConfiguration,
        });
}
catch (ApiException<SetLogDeliveryConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetLogDeliveryConfigurationOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/SetLogDeliveryConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[SetLogDeliveryConfigurationError](src/AmazonCognito/Errors/SetLogDeliveryConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetRiskConfiguration(SetRiskConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Configures threat protection for a user pool or app client. Sets configuration for the following. Responses to risks with adaptive authentication Responses to vulnerable passwords with compromised-credentials detection Notifications to users who have had risky activity detected IP-address denylist and allowlist To set the risk configuration for the user pool to defaults, send this request with only the UserPoolId parameter. To reset the threat protection settings of an app client to be inherited from the user pool, send UserPoolId and ClientId parameters only. To change threat protection to audit-only or off, update the value of UserPoolAddOns in an UpdateUserPool request. To activate this setting, your user pool must be on the Plus tier. In secondary regions for user pools with multi-region replication, only the SourceARN and From attributes of NotifyConfiguration can be modified to configure region-specific SES integration. All other risk configuration settings must match the existing values to maintain consistency across replicas.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.SetRiskConfiguration(new SetRiskConfigurationOperationRequest
    {
        XAmzTarget = XAmzTargetSetRiskConfiguration.AwsCognitoIdentityProviderServiceSetRiskConfiguration,
    });
}
catch (ApiException<SetRiskConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetRiskConfigurationOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/SetRiskConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[SetRiskConfigurationError](src/AmazonCognito/Errors/SetRiskConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetUiCustomization(SetUiCustomizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Configures UI branding settings for domains with the hosted UI (classic) branding version. Your user pool must have a domain. Configure a domain with . Set the default configuration for all clients with a ClientId of ALL. When the ClientId value is an app client ID, the settings you pass in this request apply to that app client and override the default ALL configuration. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.SetUiCustomization(new SetUiCustomizationOperationRequest
    {
        XAmzTarget = XAmzTargetSetUiCustomization.AwsCognitoIdentityProviderServiceSetUiCustomization,
    });
}
catch (ApiException<SetUiCustomizationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetUiCustomizationOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/SetUiCustomizationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[SetUiCustomizationError](src/AmazonCognito/Errors/SetUiCustomizationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetUserMfaPreference(SetUserMfaPreferenceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Set the user's multi-factor authentication (MFA) method preference, including which MFA factors are activated and if any are preferred. Only one factor can be set as preferred. The preferred MFA factor will be used to authenticate a user if multiple factors are activated. If multiple options are activated and no preference is set, a challenge to choose an MFA option will be returned during sign-in. If an MFA type is activated for a user, the user will be prompted for MFA during all sign-in attempts unless device tracking is turned on and the device has been trusted. If you want MFA to be applied selectively based on the assessed risk level of sign-in attempts, deactivate MFA for users and turn on Adaptive Authentication for the user pool. Authorize this action with a signed-in user's access token. It must include the scope aws.cognito.signin.user.admin. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito us

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.SetUserMfaPreference(new SetUserMfaPreferenceOperationRequest
    {
        XAmzTarget = XAmzTargetSetUserMfaPreference.AwsCognitoIdentityProviderServiceSetUserMfaPreference,
    });
}
catch (ApiException<SetUserMfaPreferenceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetUserMfaPreferenceOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/SetUserMfaPreferenceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[SetUserMfaPreferenceError](src/AmazonCognito/Errors/SetUserMfaPreferenceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetUserPoolMfaConfig(SetUserPoolMfaConfigOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets user pool multi-factor authentication (MFA) and passkey configuration. For more information about user pool MFA, see Adding MFA. For more information about WebAuthn passkeys see Authentication flows. This action might generate an SMS text message. Starting June 1, 2021, US telecom carriers require you to register an origination phone number before you can send SMS messages to US phone numbers. If you use SMS text messages in Amazon Cognito, you must register a phone number with Amazon Pinpoint. Amazon Cognito uses the registered number automatically. Otherwise, Amazon Cognito users who must receive SMS messages might not be able to sign up, activate their accounts, or sign in. If you have never used SMS text messages with Amazon Cognito or any other Amazon Web Services service, Amazon Simple Notification Service might place your account in the SMS sandbox. In sandbox mode , you can send messages only to verified phone numbers. After you test your app while in the sandbox environment, you can move out of the sandbox and into production. For more information, see SMS message settings for Amazon Cognito user pools in the Amazon Cognito Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.SetUserPoolMfaConfig(new SetUserPoolMfaConfigOperationRequest
    {
        XAmzTarget = XAmzTargetSetUserPoolMfaConfig.AwsCognitoIdentityProviderServiceSetUserPoolMfaConfig,
    });
}
catch (ApiException<SetUserPoolMfaConfigError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetUserPoolMfaConfigOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/SetUserPoolMfaConfigOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[SetUserPoolMfaConfigError](src/AmazonCognito/Errors/SetUserPoolMfaConfigError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetUserSettings(SetUserSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This action is no longer supported. You can use it to configure only SMS MFA. You can't use it to configure time-based one-time password (TOTP) software token or email MFA. Authorize this action with a signed-in user's access token. It must include the scope aws.cognito.signin.user.admin. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.SetUserSettings(new SetUserSettingsOperationRequest
    {
        XAmzTarget = XAmzTargetSetUserSettings.AwsCognitoIdentityProviderServiceSetUserSettings,
    });
}
catch (ApiException<SetUserSettingsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetUserSettingsOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/SetUserSettingsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[SetUserSettingsError](src/AmazonCognito/Errors/SetUserSettingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SignUp(SignUpOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers a user with an app client and requests a user name, password, and user attributes in the user pool. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints. This action might generate an SMS text message. Starting June 1, 2021, US telecom carriers require you to register an origination phone number before you can send SMS messages to US phone numbers. If you use SMS text messages in Amazon Cognito, you must register a phone number with Amazon Pinpoint. Amazon Cognito uses the registered number automatically. Otherwise, Amazon Cognito users who must receive SMS messages might not be able to sign up, activate their accounts, or sign in. If you have never used SMS text messages with Amazon Cognito or any other Amazon Web Services service, Amazon Simple Notification Service might place your account in the SMS sandbox. In sandbox mode , you can send messages only to v

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.SignUp(new SignUpOperationRequest
    {
        XAmzTarget = XAmzTargetSignUp.AwsCognitoIdentityProviderServiceSignUp,
    });
}
catch (ApiException<SignUpError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SignUpOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/SignUpOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[SignUpError](src/AmazonCognito/Errors/SignUpError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartUserImportJob(StartUserImportJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Instructs your user pool to start importing users from a CSV file that contains their usernames and attributes. For more information about importing users from a CSV file, see Importing users from a CSV file.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.StartUserImportJob(new StartUserImportJobOperationRequest
    {
        XAmzTarget = XAmzTargetStartUserImportJob.AwsCognitoIdentityProviderServiceStartUserImportJob,
    });
}
catch (ApiException<StartUserImportJobError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartUserImportJobOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/StartUserImportJobOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[StartUserImportJobError](src/AmazonCognito/Errors/StartUserImportJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopUserImportJob(StopUserImportJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Instructs your user pool to stop a running job that's importing users from a CSV file that contains their usernames and attributes. For more information about importing users from a CSV file, see Importing users from a CSV file.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.StopUserImportJob(new StopUserImportJobOperationRequest
    {
        XAmzTarget = XAmzTargetStopUserImportJob.AwsCognitoIdentityProviderServiceStopUserImportJob,
    });
}
catch (ApiException<StopUserImportJobError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopUserImportJobOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/StopUserImportJobOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[StopUserImportJobError](src/AmazonCognito/Errors/StopUserImportJobError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource2(TagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Assigns a set of tags to an Amazon Cognito user pool. A tag is a label that you can use to categorize and manage user pools in different ways, such as by purpose, owner, environment, or other criteria. Each tag consists of a key and value, both of which you define. A key is a general category for more specific values. For example, if you have two versions of a user pool, one for testing and another for production, you might assign an Environment tag key to both user pools. The value of this key might be Test for one user pool, and Production for the other. Tags are useful for cost tracking and access control. You can activate your tags so that they appear on the Billing and Cost Management console, where you can track the costs associated with your user pools. In an Identity and Access Management policy, you can constrain permissions for user pools based on specific tags or tag values. You can use this action up to 5 times per second, per account. A user pool can have as many as 50 tags.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.TagResource2(new TagResource2Request
    {
        XAmzTarget = XAmzTargetTagResource.AwsCognitoIdentityProviderServiceTagResource,
    });
}
catch (ApiException<TagResource2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResource2Request](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/TagResource2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[TagResource2Error](src/AmazonCognito/Errors/TagResource2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource2(UntagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given tag IDs that you previously assigned to a user pool, removes them.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.UntagResource2(new UntagResource2Request
    {
        XAmzTarget = XAmzTargetUntagResource.AwsCognitoIdentityProviderServiceUntagResource,
    });
}
catch (ApiException<UntagResource2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResource2Request](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/UntagResource2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[UntagResource2Error](src/AmazonCognito/Errors/UntagResource2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateAuthEventFeedback(UpdateAuthEventFeedbackOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides the feedback for an authentication event generated by threat protection features. The user's response indicates that you think that the event either was from a valid user or was an unwanted authentication attempt. This feedback improves the risk evaluation decision for the user pool as part of Amazon Cognito threat protection. To activate this setting, your user pool must be on the Plus tier. This operation requires a FeedbackToken that Amazon Cognito generates and adds to notification emails when users have potentially suspicious authentication events. Users invoke this operation when they select the link that corresponds to {one-click-link-valid} or {one-click-link-invalid} in your notification template. Because FeedbackToken is a required parameter, you can't make requests to UpdateAuthEventFeedback without the contents of the notification email message. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amaz

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.UpdateAuthEventFeedback(new UpdateAuthEventFeedbackOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateAuthEventFeedback.AwsCognitoIdentityProviderServiceUpdateAuthEventFeedback,
    });
}
catch (ApiException<UpdateAuthEventFeedbackError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAuthEventFeedbackOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/UpdateAuthEventFeedbackOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[UpdateAuthEventFeedbackError](src/AmazonCognito/Errors/UpdateAuthEventFeedbackError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateDeviceStatus(UpdateDeviceStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the status of a the currently signed-in user's device so that it is marked as remembered or not remembered for the purpose of device authentication. Device authentication is a "remember me" mechanism that silently completes sign-in from trusted devices with a device key instead of a user-provided MFA code. This operation changes the status of a device without deleting it, so you can enable it again later. For more information about device authentication, see Working with devices. Authorize this action with a signed-in user's access token. It must include the scope aws.cognito.signin.user.admin. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.UpdateDeviceStatus(new UpdateDeviceStatusOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateDeviceStatus.AwsCognitoIdentityProviderServiceUpdateDeviceStatus,
    });
}
catch (ApiException<UpdateDeviceStatusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDeviceStatusOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/UpdateDeviceStatusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[UpdateDeviceStatusError](src/AmazonCognito/Errors/UpdateDeviceStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateGroup(UpdateGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given the name of a user pool group, updates any of the properties for precedence, IAM role, or description. For more information about user pool groups, see Adding groups to a user pool. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.UpdateGroup(new UpdateGroupOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateGroup.AwsCognitoIdentityProviderServiceUpdateGroup,
    });
}
catch (ApiException<UpdateGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateGroupOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/UpdateGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[UpdateGroupError](src/AmazonCognito/Errors/UpdateGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateIdentityProvider(UpdateIdentityProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the configuration and trust relationship between a third-party identity provider (IdP) and a user pool. Amazon Cognito accepts sign-in with third-party identity providers through managed login and OIDC relying-party libraries. For more information, see Third-party IdP sign-in. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.UpdateIdentityProvider(new UpdateIdentityProviderOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateIdentityProvider.AwsCognitoIdentityProviderServiceUpdateIdentityProvider,
    });
}
catch (ApiException<UpdateIdentityProviderError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateIdentityProviderOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/UpdateIdentityProviderOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[UpdateIdentityProviderError](src/AmazonCognito/Errors/UpdateIdentityProviderError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateResourceServer(UpdateResourceServerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the name and scopes of a resource server. All other fields are read-only. For more information about resource servers, see Access control with resource servers. If you don't provide a value for an attribute, it is set to the default value. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.UpdateResourceServer(new UpdateResourceServerOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateResourceServer.AwsCognitoIdentityProviderServiceUpdateResourceServer,
    });
}
catch (ApiException<UpdateResourceServerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateResourceServerOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/UpdateResourceServerOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[UpdateResourceServerError](src/AmazonCognito/Errors/UpdateResourceServerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateUserAttributes(UpdateUserAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the currently signed-in user's attributes. To delete an attribute from the user, submit the attribute in your API request with a blank value. For custom attributes, you must add a custom: prefix to the attribute name, for example custom:department. Authorize this action with a signed-in user's access token. It must include the scope aws.cognito.signin.user.admin. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints. This action might generate an SMS text message. Starting June 1, 2021, US telecom carriers require you to register an origination phone number before you can send SMS messages to US phone numbers. If you use SMS text messages in Amazon Cognito, you must register a phone number with Amazon Pinpoint. Amazon Cognito uses the registered number automatically. Otherwise, Amazon Cognito users who must receive SMS messages might not be able to sign up, activ

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.UpdateUserAttributes(new UpdateUserAttributesOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateUserAttributes.AwsCognitoIdentityProviderServiceUpdateUserAttributes,
    });
}
catch (ApiException<UpdateUserAttributesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateUserAttributesOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/UpdateUserAttributesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[UpdateUserAttributesError](src/AmazonCognito/Errors/UpdateUserAttributesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateUserPool(UpdateUserPoolOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the configuration of a user pool. To avoid setting parameters to Amazon Cognito defaults, construct this API request to pass the existing configuration of your user pool, modified to include the changes that you want to make. If you don't provide a value for an attribute, Amazon Cognito sets it to its default value. In secondary regions for user pools with multi-region replication, regional configurations for email, SMS, Lambda functions, and tags can be updated. Both global and regional settings must be provided as inputs, with global settings required to match existing values to maintain consistency across replicas. This action might generate an SMS text message. Starting June 1, 2021, US telecom carriers require you to register an origination phone number before you can send SMS messages to US phone numbers. If you use SMS text messages in Amazon Cognito, you must register a phone number with Amazon Pinpoint. Amazon Cognito uses the registered number automatically. Otherwise, Amazon Cognito users who must receive SMS messages might not be able to sign up, activate their accounts, or sign in. If you have never used SMS text messages with Amazon Cognito or any other Amazon

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.UpdateUserPool(new UpdateUserPoolOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateUserPool.AwsCognitoIdentityProviderServiceUpdateUserPool,
    });
}
catch (ApiException<UpdateUserPoolError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateUserPoolOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/UpdateUserPoolOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[UpdateUserPoolError](src/AmazonCognito/Errors/UpdateUserPoolError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateUserPoolClient(UpdateUserPoolClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given a user pool app client ID, updates the configuration. To avoid setting parameters to Amazon Cognito defaults, construct this API request to pass the existing configuration of your app client, modified to include the changes that you want to make. If you don't provide a value for an attribute, Amazon Cognito sets it to its default value. Unlike app clients created in the console, Amazon Cognito doesn't automatically assign a branding style to app clients that you configure with this API operation. Managed login and classic hosted UI pages aren't available for your client until after you apply a branding style. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.UpdateUserPoolClient(new UpdateUserPoolClientOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateUserPoolClient.AwsCognitoIdentityProviderServiceUpdateUserPoolClient,
    });
}
catch (ApiException<UpdateUserPoolClientError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateUserPoolClientOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/UpdateUserPoolClientOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[UpdateUserPoolClientError](src/AmazonCognito/Errors/UpdateUserPoolClientError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateUserPoolDomain(UpdateUserPoolDomainOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A user pool domain hosts managed login, an authorization server and web server for authentication in your application. This operation updates the branding version for user pool domains between 1 for hosted UI (classic) and 2 for managed login. It also updates the SSL certificate for user pool custom domains. Changes to the domain branding version take up to one minute to take effect for a prefix domain and up to five minutes for a custom domain. This operation doesn't change the name of your user pool domain. To change your domain, delete it with DeleteUserPoolDomain and create a new domain with CreateUserPoolDomain. You can pass the ARN of a new Certificate Manager certificate in this request. Typically, ACM certificates automatically renew and you user pool can continue to use the same ARN. But if you generate a new certificate for your custom domain name, replace the original configuration with the new ARN in this request. ACM certificates for custom domains must be in the US East (N. Virginia) Amazon Web Services Region. After you submit your request, Amazon Cognito requires up to 1 hour to distribute your new certificate to your custom domain. For more information about adding

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.UpdateUserPoolDomain(new UpdateUserPoolDomainOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateUserPoolDomain.AwsCognitoIdentityProviderServiceUpdateUserPoolDomain,
    });
}
catch (ApiException<UpdateUserPoolDomainError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateUserPoolDomainOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/UpdateUserPoolDomainOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[UpdateUserPoolDomainError](src/AmazonCognito/Errors/UpdateUserPoolDomainError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task VerifySoftwareToken(VerifySoftwareTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers the current user's time-based one-time password (TOTP) authenticator with a code generated in their authenticator app from a private key that's supplied by your user pool. Marks the user's software token MFA status as "verified" if successful. The request takes an access token or a session string, but not both. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.VerifySoftwareToken(new VerifySoftwareTokenOperationRequest
    {
        XAmzTarget = XAmzTargetVerifySoftwareToken.AwsCognitoIdentityProviderServiceVerifySoftwareToken,
    });
}
catch (ApiException<VerifySoftwareTokenError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[VerifySoftwareTokenOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/VerifySoftwareTokenOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[VerifySoftwareTokenError](src/AmazonCognito/Errors/VerifySoftwareTokenError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task VerifyUserAttribute(VerifyUserAttributeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Submits a verification code for a signed-in user who has added or changed a value of an auto-verified attribute. When successful, the user's attribute becomes verified and the attribute email_verified or phone_number_verified becomes true. If your user pool requires verification before Amazon Cognito updates the attribute value, this operation updates the affected attribute to its pending value. Authorize this action with a signed-in user's access token. It must include the scope aws.cognito.signin.user.admin. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonCognitoIdentityProvider.VerifyUserAttribute(new VerifyUserAttributeOperationRequest
    {
        XAmzTarget = XAmzTargetVerifyUserAttribute.AwsCognitoIdentityProviderServiceVerifyUserAttribute,
    });
}
catch (ApiException<VerifyUserAttributeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[VerifyUserAttributeOperationRequest](src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/VerifyUserAttributeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[VerifyUserAttributeError](src/AmazonCognito/Errors/VerifyUserAttributeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Datasets

> Source: [Datasets](src/AmazonCognito/Api/Datasets.cs)

<details>
<summary><code>Task&lt;DeleteDatasetResponse&gt; DeleteDataset(DeleteDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specific dataset. The dataset will be deleted permanently, and the action can't be undone. Datasets that this dataset was merged with will no longer report the merge. Any subsequent operation on this dataset will result in a ResourceNotFoundException. This API can be called with temporary user credentials provided by Cognito Identity or with developer credentials.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datasets.DeleteDataset(new DeleteDatasetRequest
    {
        IdentityPoolId = "some example string",
        IdentityId = "some example string",
        DatasetName = "some example string",
    });
    // TODO: Handle 'response' of type DeleteDatasetResponse
}
catch (ApiException<DeleteDatasetError> ex)
{
    if (ex.Error.TryGetCognitoSyncInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type CognitoSyncInvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDatasetRequest](src/AmazonCognito/Requests/Datasets/DeleteDatasetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DeleteDatasetResponse](src/AmazonCognito/Models/DeleteDatasetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DeleteDatasetError](src/AmazonCognito/Errors/DeleteDatasetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeDatasetResponse&gt; DescribeDataset(DescribeDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets meta data about a dataset by identity and dataset name. With Amazon Cognito Sync, each identity has access only to its own data. Thus, the credentials used to make this API call need to have access to the identity data. This API can be called with temporary user credentials provided by Cognito Identity or with developer credentials. You should use Cognito Identity credentials to make this API call.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datasets.DescribeDataset(new DescribeDatasetRequest
    {
        IdentityPoolId = "some example string",
        IdentityId = "some example string",
        DatasetName = "some example string",
    });
    // TODO: Handle 'response' of type DescribeDatasetResponse
}
catch (ApiException<DescribeDatasetError> ex)
{
    if (ex.Error.TryGetCognitoSyncInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type CognitoSyncInvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDatasetRequest](src/AmazonCognito/Requests/Datasets/DescribeDatasetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeDatasetResponse](src/AmazonCognito/Models/DescribeDatasetResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DescribeDatasetError](src/AmazonCognito/Errors/DescribeDatasetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListDatasetsResponse&gt; ListDatasets(ListDatasetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists datasets for an identity. With Amazon Cognito Sync, each identity has access only to its own data. Thus, the credentials used to make this API call need to have access to the identity data. ListDatasets can be called with temporary user credentials provided by Cognito Identity or with developer credentials. You should use the Cognito Identity credentials to make this API call. ListDatasets The following examples have been edited for readability. POST / HTTP/1.1 CONTENT-TYPE: application/json X-AMZN-REQUESTID: 15225768-209f-4078-aaed-7494ace9f2db X-AMZ-TARGET: com.amazonaws.cognito.sync.model.AWSCognitoSyncService.ListDatasets HOST: cognito-sync.us-east-1.amazonaws.com:443 X-AMZ-DATE: 20141111T215640Z AUTHORIZATION: AWS4-HMAC-SHA256 Credential=, SignedHeaders=content-type;host;x-amz-date;x-amz-target;x-amzn-requestid, Signature= { "Operation": "com.amazonaws.cognito.sync.model#ListDatasets", "Service": "com.amazonaws.cognito.sync.model#AWSCognitoSyncService", "Input": { "IdentityPoolId": "IDENTITY_POOL_ID", "IdentityId": "IDENTITY_ID", "MaxResults": "3" } } 1.1 200 OK x-amzn-requestid: 15225768-209f-4078-aaed-7494ace9f2db, 15225768-209f-4078-aaed-7494ace9f2db content-type: app

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datasets.ListDatasets(new ListDatasetsRequest
    {
        IdentityPoolId = "some example string",
        IdentityId = "some example string",
    });
    // TODO: Handle 'response' of type ListDatasetsResponse
}
catch (ApiException<ListDatasetsError> ex)
{
    if (ex.Error.TryGetCognitoSyncInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type CognitoSyncInvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDatasetsRequest](src/AmazonCognito/Requests/Datasets/ListDatasetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListDatasetsResponse](src/AmazonCognito/Models/ListDatasetsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ListDatasetsError](src/AmazonCognito/Errors/ListDatasetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateRecordsResponse&gt; UpdateRecords(UpdateRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Posts updates to records and adds and deletes records for a dataset and user. The sync count in the record patch is your last known sync count for that record. The server will reject an UpdateRecords request with a ResourceConflictException if you try to patch a record with a new value but a stale sync count.For example, if the sync count on the server is 5 for a key called highScore and you try and submit a new highScore with sync count of 4, the request will be rejected. To obtain the current sync count for a record, call ListRecords. On a successful update of the record, the response returns the new sync count for that record. You should present that sync count the next time you try to update that same record. When the record does not exist, specify the sync count as 0. This API can be called with temporary user credentials provided by Cognito Identity or with developer credentials.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Datasets.UpdateRecords(new UpdateRecordsRequest
    {
        IdentityPoolId = "some example string",
        IdentityId = "some example string",
        DatasetName = "some example string",
    });
    // TODO: Handle 'response' of type UpdateRecordsResponse
}
catch (ApiException<UpdateRecordsError> ex)
{
    if (ex.Error.TryGetInvalidLambdaFunctionOutputException(out var error))
    {
        // TODO: Handle 'error' of type InvalidLambdaFunctionOutputException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateRecordsRequest](src/AmazonCognito/Requests/Datasets/UpdateRecordsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateRecordsResponse](src/AmazonCognito/Models/UpdateRecordsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[UpdateRecordsError](src/AmazonCognito/Errors/UpdateRecordsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ManagedLoginBranding

> Source: [ManagedLoginBranding](src/AmazonCognito/Api/ManagedLoginBranding.cs)

<details>
<summary><code>Task CreateManagedLoginBranding(CreateManagedLoginBrandingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new set of branding settings for a user pool style and associates it with an app client. This operation is the programmatic option for the creation of a new style in the branding editor. Provides values for UI customization in a Settings JSON object and image files in an Assets array. To send the JSON object Document type parameter in Settings, you might need to update to the most recent version of your Amazon Web Services SDK. To create a new style with default settings, set UseCognitoProvidedValues to true and don't provide values for any other options. This operation has a 2-megabyte request-size limit and include the CSS settings and image assets for your app client. Your branding settings might exceed 2MB in size. Amazon Cognito doesn't require that you pass all parameters in one request and preserves existing style settings that you don't specify. If your request is larger than 2MB, separate it into multiple requests, each with a size smaller than the limit. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ManagedLoginBranding.CreateManagedLoginBranding(new CreateManagedLoginBrandingOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCognitoIdentityProviderManagedLoginBrandingApi.AwsCognitoIdentityProviderServiceCreateManagedLoginBranding,
    });
}
catch (ApiException<CreateManagedLoginBrandingError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateManagedLoginBrandingOperationRequest](src/AmazonCognito/Requests/ManagedLoginBranding/CreateManagedLoginBrandingOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[CreateManagedLoginBrandingError](src/AmazonCognito/Errors/CreateManagedLoginBrandingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteManagedLoginBranding(DeleteManagedLoginBrandingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a managed login branding style. When you delete a style, you delete the branding association for an app client. When an app client doesn't have a style assigned, your managed login pages for that app client are nonfunctional until you create a new style or switch the domain branding version. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ManagedLoginBranding.DeleteManagedLoginBranding(new DeleteManagedLoginBrandingOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteManagedLoginBranding.AwsCognitoIdentityProviderServiceDeleteManagedLoginBranding,
    });
}
catch (ApiException<DeleteManagedLoginBrandingError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteManagedLoginBrandingOperationRequest](src/AmazonCognito/Requests/ManagedLoginBranding/DeleteManagedLoginBrandingOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DeleteManagedLoginBrandingError](src/AmazonCognito/Errors/DeleteManagedLoginBrandingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeManagedLoginBranding(DescribeManagedLoginBrandingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given the ID of a managed login branding style, returns detailed information about the style.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ManagedLoginBranding.DescribeManagedLoginBranding(new DescribeManagedLoginBrandingOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeManagedLoginBranding.AwsCognitoIdentityProviderServiceDescribeManagedLoginBranding,
    });
}
catch (ApiException<DescribeManagedLoginBrandingError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeManagedLoginBrandingOperationRequest](src/AmazonCognito/Requests/ManagedLoginBranding/DescribeManagedLoginBrandingOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DescribeManagedLoginBrandingError](src/AmazonCognito/Errors/DescribeManagedLoginBrandingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeManagedLoginBrandingByClient(DescribeManagedLoginBrandingByClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given the ID of a user pool app client, returns detailed information about the style assigned to the app client.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ManagedLoginBranding.DescribeManagedLoginBrandingByClient(
        new DescribeManagedLoginBrandingByClientOperationRequest
        {
            XAmzTarget = XAmzTargetDescribeManagedLoginBrandingByClient.AwsCognitoIdentityProviderServiceDescribeManagedLoginBrandingByClient,
        });
}
catch (ApiException<DescribeManagedLoginBrandingByClientError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeManagedLoginBrandingByClientOperationRequest](src/AmazonCognito/Requests/ManagedLoginBranding/DescribeManagedLoginBrandingByClientOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DescribeManagedLoginBrandingByClientError](src/AmazonCognito/Errors/DescribeManagedLoginBrandingByClientError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateManagedLoginBranding(UpdateManagedLoginBrandingOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Configures the branding settings for a user pool style. This operation is the programmatic option for the configuration of a style in the branding editor. Provides values for UI customization in a Settings JSON object and image files in an Assets array. This operation has a 2-megabyte request-size limit and include the CSS settings and image assets for your app client. Your branding settings might exceed 2MB in size. Amazon Cognito doesn't require that you pass all parameters in one request and preserves existing style settings that you don't specify. If your request is larger than 2MB, separate it into multiple requests, each with a size smaller than the limit. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ManagedLoginBranding.UpdateManagedLoginBranding(new UpdateManagedLoginBrandingOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateManagedLoginBranding.AwsCognitoIdentityProviderServiceUpdateManagedLoginBranding,
    });
}
catch (ApiException<UpdateManagedLoginBrandingError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateManagedLoginBrandingOperationRequest](src/AmazonCognito/Requests/ManagedLoginBranding/UpdateManagedLoginBrandingOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[UpdateManagedLoginBrandingError](src/AmazonCognito/Errors/UpdateManagedLoginBrandingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonCognito/Api/Operations.cs)

<details>
<summary><code>Task AdminAddUserToGroup2(AdminAddUserToGroup2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a user to a group. A user who is in a group can present a preferred-role claim to an identity pool, and populates a cognito:groups claim to their access and identity tokens. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminAddUserToGroup2(new AdminAddUserToGroup2Request
    {
        XAmzTarget = XAmzTargetAdminAddUserToGroup.AwsCognitoIdentityProviderServiceAdminAddUserToGroup,
    });
}
catch (ApiException<AdminAddUserToGroup2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminAddUserToGroup2Request](src/AmazonCognito/Requests/Operations/AdminAddUserToGroup2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminAddUserToGroup2Error](src/AmazonCognito/Errors/AdminAddUserToGroup2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminConfirmSignUp2(AdminConfirmSignUp2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Confirms user sign-up as an administrator. This request sets a user account active in a user pool that requires confirmation of new user accounts before they can sign in. You can configure your user pool to not send confirmation codes to new users and instead confirm them with this API operation on the back end. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints To configure your user pool to require administrative confirmation of users, set AllowAdminCreateUserOnly to true in a CreateUserPool or UpdateUserPool request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminConfirmSignUp2(new AdminConfirmSignUp2Request
    {
        XAmzTarget = XAmzTargetAdminConfirmSignUp.AwsCognitoIdentityProviderServiceAdminConfirmSignUp,
    });
}
catch (ApiException<AdminConfirmSignUp2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminConfirmSignUp2Request](src/AmazonCognito/Requests/Operations/AdminConfirmSignUp2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminConfirmSignUp2Error](src/AmazonCognito/Errors/AdminConfirmSignUp2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminCreateUser2(AdminCreateUser2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new user in the specified user pool. If MessageAction isn't set, the default is to send a welcome message via email or phone (SMS). This message is based on a template that you configured in your call to create or update a user pool. This template includes your custom sign-up instructions and placeholders for user name and temporary password. Alternatively, you can call AdminCreateUser with SUPPRESS for the MessageAction parameter, and Amazon Cognito won't send any email. In either case, if the user has a password, they will be in the FORCE_CHANGE_PASSWORD state until they sign in and set their password. Your invitation message template must have the {####} password placeholder if your users have passwords. If your template doesn't have this placeholder, Amazon Cognito doesn't deliver the invitation message. In this case, you must update your message template and resend the password with a new AdminCreateUser request with a MessageAction value of RESEND. This action might generate an SMS text message. Starting June 1, 2021, US telecom carriers require you to register an origination phone number before you can send SMS messages to US phone numbers. If you use SMS text mess

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminCreateUser2(new AdminCreateUser2Request
    {
        XAmzTarget = XAmzTargetAdminCreateUser.AwsCognitoIdentityProviderServiceAdminCreateUser,
    });
}
catch (ApiException<AdminCreateUser2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminCreateUser2Request](src/AmazonCognito/Requests/Operations/AdminCreateUser2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminCreateUser2Error](src/AmazonCognito/Errors/AdminCreateUser2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminDeleteSoftwareToken(AdminDeleteSoftwareTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a user's registered time-based one-time password (TOTP) multi-factor authentication (MFA) factor, also known as a software token. After this operation, the user can no longer sign in with TOTP MFA, and can register a new TOTP factor with AssociateSoftwareToken. Use this operation when a user loses access to their TOTP-generating device, for example, a lost or reset phone, and needs to register a new one. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminDeleteSoftwareToken(new AdminDeleteSoftwareTokenOperationRequest
    {
        XAmzTarget = XAmzTargetAdminDeleteSoftwareToken.AwsCognitoIdentityProviderServiceAdminDeleteSoftwareToken,
    });
}
catch (ApiException<AdminDeleteSoftwareTokenError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminDeleteSoftwareTokenOperationRequest](src/AmazonCognito/Requests/Operations/AdminDeleteSoftwareTokenOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminDeleteSoftwareTokenError](src/AmazonCognito/Errors/AdminDeleteSoftwareTokenError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminDeleteUser2(AdminDeleteUser2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a user profile in your user pool. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminDeleteUser2(new AdminDeleteUser2Request
    {
        XAmzTarget = XAmzTargetAdminDeleteUser.AwsCognitoIdentityProviderServiceAdminDeleteUser,
    });
}
catch (ApiException<AdminDeleteUser2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminDeleteUser2Request](src/AmazonCognito/Requests/Operations/AdminDeleteUser2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminDeleteUser2Error](src/AmazonCognito/Errors/AdminDeleteUser2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminDeleteUserAttributes2(AdminDeleteUserAttributes2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes attribute values from a user. This operation doesn't affect tokens for existing user sessions. The next ID token that the user receives will no longer have the deleted attributes. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminDeleteUserAttributes2(new AdminDeleteUserAttributes2Request
    {
        XAmzTarget = XAmzTargetAdminDeleteUserAttributes.AwsCognitoIdentityProviderServiceAdminDeleteUserAttributes,
    });
}
catch (ApiException<AdminDeleteUserAttributes2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminDeleteUserAttributes2Request](src/AmazonCognito/Requests/Operations/AdminDeleteUserAttributes2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminDeleteUserAttributes2Error](src/AmazonCognito/Errors/AdminDeleteUserAttributes2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminDisableProviderForUser2(AdminDisableProviderForUser2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Prevents the user from signing in with the specified external (SAML or social) identity provider (IdP). If the user that you want to deactivate is a Amazon Cognito user pools native username + password user, they can't use their password to sign in. If the user to deactivate is a linked external IdP user, any link between that user and an existing user is removed. When the external user signs in again, and the user is no longer attached to the previously linked DestinationUser, the user must create a new user account. The value of ProviderName must match the name of a user pool IdP. To deactivate a local user, set ProviderName to Cognito and the ProviderAttributeName to Cognito_Subject. The ProviderAttributeValue must be user's local username. The ProviderAttributeName must always be Cognito_Subject for social IdPs. The ProviderAttributeValue must always be the exact subject that was used when the user was originally linked as a source user. For de-linking a SAML identity, there are two scenarios. If the linked identity has not yet been used to sign in, the ProviderAttributeName and ProviderAttributeValue must be the same values that were used for the SourceUser when the identities

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminDisableProviderForUser2(new AdminDisableProviderForUser2Request
    {
        XAmzTarget = XAmzTargetAdminDisableProviderForUser.AwsCognitoIdentityProviderServiceAdminDisableProviderForUser,
    });
}
catch (ApiException<AdminDisableProviderForUser2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminDisableProviderForUser2Request](src/AmazonCognito/Requests/Operations/AdminDisableProviderForUser2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminDisableProviderForUser2Error](src/AmazonCognito/Errors/AdminDisableProviderForUser2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminDisableUser2(AdminDisableUser2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deactivates a user profile and revokes all access tokens for the user. A deactivated user can't sign in, but still appears in the responses to ListUsers API requests. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminDisableUser2(new AdminDisableUser2Request
    {
        XAmzTarget = XAmzTargetAdminDisableUser.AwsCognitoIdentityProviderServiceAdminDisableUser,
    });
}
catch (ApiException<AdminDisableUser2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminDisableUser2Request](src/AmazonCognito/Requests/Operations/AdminDisableUser2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminDisableUser2Error](src/AmazonCognito/Errors/AdminDisableUser2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminEnableUser2(AdminEnableUser2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Activates sign-in for a user profile that previously had sign-in access disabled. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminEnableUser2(new AdminEnableUser2Request
    {
        XAmzTarget = XAmzTargetAdminEnableUser.AwsCognitoIdentityProviderServiceAdminEnableUser,
    });
}
catch (ApiException<AdminEnableUser2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminEnableUser2Request](src/AmazonCognito/Requests/Operations/AdminEnableUser2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminEnableUser2Error](src/AmazonCognito/Errors/AdminEnableUser2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminForgetDevice2(AdminForgetDevice2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Forgets, or deletes, a remembered device from a user's profile. After you forget the device, the user can no longer complete device authentication with that device and when applicable, must submit MFA codes again. For more information, see Working with devices. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminForgetDevice2(new AdminForgetDevice2Request
    {
        XAmzTarget = XAmzTargetAdminForgetDevice.AwsCognitoIdentityProviderServiceAdminForgetDevice,
    });
}
catch (ApiException<AdminForgetDevice2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminForgetDevice2Request](src/AmazonCognito/Requests/Operations/AdminForgetDevice2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminForgetDevice2Error](src/AmazonCognito/Errors/AdminForgetDevice2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminGetDevice2(AdminGetDevice2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given the device key, returns details for a user's device. For more information, see Working with devices. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminGetDevice2(new AdminGetDevice2Request
    {
        XAmzTarget = XAmzTargetAdminGetDevice.AwsCognitoIdentityProviderServiceAdminGetDevice,
    });
}
catch (ApiException<AdminGetDevice2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminGetDevice2Request](src/AmazonCognito/Requests/Operations/AdminGetDevice2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminGetDevice2Error](src/AmazonCognito/Errors/AdminGetDevice2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminGetUser2(AdminGetUser2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given a username, returns details about a user profile in a user pool. You can specify alias attributes in the Username request parameter. This operation contributes to your monthly active user (MAU) count for the purpose of billing. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminGetUser2(new AdminGetUser2Request
    {
        XAmzTarget = XAmzTargetAdminGetUser.AwsCognitoIdentityProviderServiceAdminGetUser,
    });
}
catch (ApiException<AdminGetUser2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminGetUser2Request](src/AmazonCognito/Requests/Operations/AdminGetUser2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminGetUser2Error](src/AmazonCognito/Errors/AdminGetUser2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminGetUserAuthFactors(AdminGetUserAuthFactorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the authentication options for a user in a user pool. Returns the following: The user's multi-factor authentication (MFA) preferences. The user's options for choice-based authentication with the USER_AUTH flow. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminGetUserAuthFactors(new AdminGetUserAuthFactorsOperationRequest
    {
        XAmzTarget = XAmzTargetAdminGetUserAuthFactors.AwsCognitoIdentityProviderServiceAdminGetUserAuthFactors,
    });
}
catch (ApiException<AdminGetUserAuthFactorsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminGetUserAuthFactorsOperationRequest](src/AmazonCognito/Requests/Operations/AdminGetUserAuthFactorsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminGetUserAuthFactorsError](src/AmazonCognito/Errors/AdminGetUserAuthFactorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminInitiateAuth2(AdminInitiateAuth2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts sign-in for applications with a server-side component, for example a traditional web application. This operation specifies the authentication flow that you'd like to begin. The authentication flow that you specify must be supported in your app client configuration. For more information about authentication flows, see Authentication flows. This action might generate an SMS text message. Starting June 1, 2021, US telecom carriers require you to register an origination phone number before you can send SMS messages to US phone numbers. If you use SMS text messages in Amazon Cognito, you must register a phone number with Amazon Pinpoint. Amazon Cognito uses the registered number automatically. Otherwise, Amazon Cognito users who must receive SMS messages might not be able to sign up, activate their accounts, or sign in. If you have never used SMS text messages with Amazon Cognito or any other Amazon Web Services service, Amazon Simple Notification Service might place your account in the SMS sandbox. In sandbox mode , you can send messages only to verified phone numbers. After you test your app while in the sandbox environment, you can move out of the sandbox and into production.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminInitiateAuth2(new AdminInitiateAuth2Request
    {
        XAmzTarget = XAmzTargetAdminInitiateAuth.AwsCognitoIdentityProviderServiceAdminInitiateAuth,
    });
}
catch (ApiException<AdminInitiateAuth2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminInitiateAuth2Request](src/AmazonCognito/Requests/Operations/AdminInitiateAuth2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminInitiateAuth2Error](src/AmazonCognito/Errors/AdminInitiateAuth2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminLinkProviderForUser2(AdminLinkProviderForUser2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Links an existing user account in a user pool, or DestinationUser, to an identity from an external IdP, or SourceUser, based on a specified attribute name and value from the external IdP. This operation connects a local user profile with a user identity who hasn't yet signed in from their third-party IdP. When the user signs in with their IdP, they get access-control configuration from the local user profile. Linked local users can also sign in with SDK-based API operations like InitiateAuth after they sign in at least once through their IdP. For more information, see Linking federated users. The maximum number of federated identities linked to a user is five. Because this API allows a user with an external federated identity to sign in as a local user, it is critical that it only be used with external IdPs and linked attributes that you trust. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools AP

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminLinkProviderForUser2(new AdminLinkProviderForUser2Request
    {
        XAmzTarget = XAmzTargetAdminLinkProviderForUser.AwsCognitoIdentityProviderServiceAdminLinkProviderForUser,
    });
}
catch (ApiException<AdminLinkProviderForUser2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminLinkProviderForUser2Request](src/AmazonCognito/Requests/Operations/AdminLinkProviderForUser2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminLinkProviderForUser2Error](src/AmazonCognito/Errors/AdminLinkProviderForUser2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminListDevices2(AdminListDevices2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists a user's registered devices. Remembered devices are used in authentication services where you offer a "Remember me" option for users who you want to permit to sign in without MFA from a trusted device. Users can bypass MFA while your application performs device SRP authentication on the back end. For more information, see Working with devices. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminListDevices2(new AdminListDevices2Request
    {
        XAmzTarget = XAmzTargetAdminListDevices.AwsCognitoIdentityProviderServiceAdminListDevices,
    });
}
catch (ApiException<AdminListDevices2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminListDevices2Request](src/AmazonCognito/Requests/Operations/AdminListDevices2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminListDevices2Error](src/AmazonCognito/Errors/AdminListDevices2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminListGroupsForUser2(AdminListGroupsForUser2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the groups that a user belongs to. User pool groups are identifiers that you can reference from the contents of ID and access tokens, and set preferred IAM roles for identity-pool authentication. For more information, see Adding groups to a user pool. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminListGroupsForUser2(new AdminListGroupsForUser2Request
    {
        XAmzTarget = XAmzTargetAdminListGroupsForUser.AwsCognitoIdentityProviderServiceAdminListGroupsForUser,
    });
}
catch (ApiException<AdminListGroupsForUser2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminListGroupsForUser2Request](src/AmazonCognito/Requests/Operations/AdminListGroupsForUser2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminListGroupsForUser2Error](src/AmazonCognito/Errors/AdminListGroupsForUser2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminListUserAuthEvents2(AdminListUserAuthEvents2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Requests a history of user activity and any risks detected as part of Amazon Cognito threat protection. For more information, see Viewing user event history. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminListUserAuthEvents2(new AdminListUserAuthEvents2Request
    {
        XAmzTarget = XAmzTargetAdminListUserAuthEvents.AwsCognitoIdentityProviderServiceAdminListUserAuthEvents,
    });
}
catch (ApiException<AdminListUserAuthEvents2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminListUserAuthEvents2Request](src/AmazonCognito/Requests/Operations/AdminListUserAuthEvents2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminListUserAuthEvents2Error](src/AmazonCognito/Errors/AdminListUserAuthEvents2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminListUserSessions(AdminListUserSessionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the active sessions for a specified user as an administrator. The response includes both token sessions and SSO sessions. Only active sessions are returned; revoked and expired sessions aren't included. Amazon Cognito returns all of a user's sessions in a single page of up to 125 sessions. The results are eventually consistent, and new sessions are typically included within a few seconds.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminListUserSessions(new AdminListUserSessionsOperationRequest
    {
        XAmzTarget = XAmzTargetAdminListUserSessions.AwsCognitoIdentityProviderServiceAdminListUserSessions,
    });
}
catch (ApiException<AdminListUserSessionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminListUserSessionsOperationRequest](src/AmazonCognito/Requests/Operations/AdminListUserSessionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminListUserSessionsError](src/AmazonCognito/Errors/AdminListUserSessionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminRemoveUserFromGroup2(AdminRemoveUserFromGroup2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given a username and a group name, removes them from the group. User pool groups are identifiers that you can reference from the contents of ID and access tokens, and set preferred IAM roles for identity-pool authentication. For more information, see Adding groups to a user pool. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminRemoveUserFromGroup2(new AdminRemoveUserFromGroup2Request
    {
        XAmzTarget = XAmzTargetAdminRemoveUserFromGroup.AwsCognitoIdentityProviderServiceAdminRemoveUserFromGroup,
    });
}
catch (ApiException<AdminRemoveUserFromGroup2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminRemoveUserFromGroup2Request](src/AmazonCognito/Requests/Operations/AdminRemoveUserFromGroup2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminRemoveUserFromGroup2Error](src/AmazonCognito/Errors/AdminRemoveUserFromGroup2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminResetUserPassword2(AdminResetUserPassword2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Begins the password reset process. Sets the requested user’s account into a RESET_REQUIRED status, and sends them a password-reset code. Your user pool also sends the user a notification with a reset code and the information that their password has been reset. At sign-in, your application or the managed login session receives a challenge to complete the reset by confirming the code and setting a new password. To use this API operation, your user pool must have self-service account recovery configured. This action might generate an SMS text message. Starting June 1, 2021, US telecom carriers require you to register an origination phone number before you can send SMS messages to US phone numbers. If you use SMS text messages in Amazon Cognito, you must register a phone number with Amazon Pinpoint. Amazon Cognito uses the registered number automatically. Otherwise, Amazon Cognito users who must receive SMS messages might not be able to sign up, activate their accounts, or sign in. If you have never used SMS text messages with Amazon Cognito or any other Amazon Web Services service, Amazon Simple Notification Service might place your account in the SMS sandbox. In sandbox mode , you ca

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminResetUserPassword2(new AdminResetUserPassword2Request
    {
        XAmzTarget = XAmzTargetAdminResetUserPassword.AwsCognitoIdentityProviderServiceAdminResetUserPassword,
    });
}
catch (ApiException<AdminResetUserPassword2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminResetUserPassword2Request](src/AmazonCognito/Requests/Operations/AdminResetUserPassword2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminResetUserPassword2Error](src/AmazonCognito/Errors/AdminResetUserPassword2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminRespondToAuthChallenge2(AdminRespondToAuthChallenge2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Some API operations in a user pool generate a challenge, like a prompt for an MFA code, for device authentication that bypasses MFA, or for a custom authentication challenge. An AdminRespondToAuthChallenge API request provides the answer to that challenge, like a code or a secure remote password (SRP). The parameters of a response to an authentication challenge vary with the type of challenge. For more information about custom authentication challenges, see Custom authentication challenge Lambda triggers. This action might generate an SMS text message. Starting June 1, 2021, US telecom carriers require you to register an origination phone number before you can send SMS messages to US phone numbers. If you use SMS text messages in Amazon Cognito, you must register a phone number with Amazon Pinpoint. Amazon Cognito uses the registered number automatically. Otherwise, Amazon Cognito users who must receive SMS messages might not be able to sign up, activate their accounts, or sign in. If you have never used SMS text messages with Amazon Cognito or any other Amazon Web Services service, Amazon Simple Notification Service might place your account in the SMS sandbox. In sandbox mode , yo

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminRespondToAuthChallenge2(new AdminRespondToAuthChallenge2Request
    {
        XAmzTarget = XAmzTargetAdminRespondToAuthChallenge.AwsCognitoIdentityProviderServiceAdminRespondToAuthChallenge,
    });
}
catch (ApiException<AdminRespondToAuthChallenge2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminRespondToAuthChallenge2Request](src/AmazonCognito/Requests/Operations/AdminRespondToAuthChallenge2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminRespondToAuthChallenge2Error](src/AmazonCognito/Errors/AdminRespondToAuthChallenge2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminRevokeUserSession(AdminRevokeUserSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Revokes a specific user session as an administrator. Amazon Cognito revokes all refresh and access tokens that are associated with the session and deletes the session record. You can revoke either a token session or an SSO session, and you can optionally cascade the revocation to linked sessions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminRevokeUserSession(new AdminRevokeUserSessionOperationRequest
    {
        XAmzTarget = XAmzTargetAdminRevokeUserSession.AwsCognitoIdentityProviderServiceAdminRevokeUserSession,
    });
}
catch (ApiException<AdminRevokeUserSessionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminRevokeUserSessionOperationRequest](src/AmazonCognito/Requests/Operations/AdminRevokeUserSessionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminRevokeUserSessionError](src/AmazonCognito/Errors/AdminRevokeUserSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminSetUserMfaPreference2(AdminSetUserMfaPreference2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the user's multi-factor authentication (MFA) preference, including which MFA options are activated, and if any are preferred. Only one factor can be set as preferred. The preferred MFA factor will be used to authenticate a user if multiple factors are activated. If multiple options are activated and no preference is set, a challenge to choose an MFA option will be returned during sign-in. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminSetUserMfaPreference2(new AdminSetUserMfaPreference2Request
    {
        XAmzTarget = XAmzTargetAdminSetUserMfaPreference.AwsCognitoIdentityProviderServiceAdminSetUserMfaPreference,
    });
}
catch (ApiException<AdminSetUserMfaPreference2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminSetUserMfaPreference2Request](src/AmazonCognito/Requests/Operations/AdminSetUserMfaPreference2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminSetUserMfaPreference2Error](src/AmazonCognito/Errors/AdminSetUserMfaPreference2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminSetUserPassword2(AdminSetUserPassword2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the specified user's password in a user pool. This operation administratively sets a temporary or permanent password for a user. With this operation, you can bypass self-service password changes and permit immediate sign-in with the password that you set. To do this, set Permanent to true. You can also set a new temporary password in this request, send it to a user, and require them to choose a new password on their next sign-in. To do this, set Permanent to false. If the password is temporary, the user's Status becomes FORCE_CHANGE_PASSWORD. When the user next tries to sign in, the InitiateAuth or AdminInitiateAuth response includes the NEW_PASSWORD_REQUIRED challenge. If the user doesn't sign in before the temporary password expires, they can no longer sign in and you must repeat this operation to set a temporary or permanent password for them. After the user sets a new password, or if you set a permanent password, their status becomes Confirmed. AdminSetUserPassword can set a password for the user profile that Amazon Cognito creates for third-party federated users. When you set a password, the federated user's status changes from EXTERNAL_PROVIDER to CONFIRMED. A user in th

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminSetUserPassword2(new AdminSetUserPassword2Request
    {
        XAmzTarget = XAmzTargetAdminSetUserPassword.AwsCognitoIdentityProviderServiceAdminSetUserPassword,
    });
}
catch (ApiException<AdminSetUserPassword2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminSetUserPassword2Request](src/AmazonCognito/Requests/Operations/AdminSetUserPassword2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminSetUserPassword2Error](src/AmazonCognito/Errors/AdminSetUserPassword2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminSetUserSettings2(AdminSetUserSettings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This action is no longer supported. You can use it to configure only SMS MFA. You can't use it to configure time-based one-time password (TOTP) software token MFA. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminSetUserSettings2(new AdminSetUserSettings2Request
    {
        XAmzTarget = XAmzTargetAdminSetUserSettings.AwsCognitoIdentityProviderServiceAdminSetUserSettings,
    });
}
catch (ApiException<AdminSetUserSettings2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminSetUserSettings2Request](src/AmazonCognito/Requests/Operations/AdminSetUserSettings2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminSetUserSettings2Error](src/AmazonCognito/Errors/AdminSetUserSettings2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminUpdateAuthEventFeedback2(AdminUpdateAuthEventFeedback2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides the feedback for an authentication event generated by threat protection features. Your response indicates that you think that the event either was from a valid user or was an unwanted authentication attempt. This feedback improves the risk evaluation decision for the user pool as part of Amazon Cognito threat protection. To activate this setting, your user pool must be on the Plus tier. To train the threat-protection model to recognize trusted and untrusted sign-in characteristics, configure threat protection in audit-only mode and provide a mechanism for users or administrators to submit feedback. Your feedback can tell Amazon Cognito that a risk rating was assigned at a level you don't agree with. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminUpdateAuthEventFeedback2(new AdminUpdateAuthEventFeedback2Request
    {
        XAmzTarget = XAmzTargetAdminUpdateAuthEventFeedback.AwsCognitoIdentityProviderServiceAdminUpdateAuthEventFeedback,
    });
}
catch (ApiException<AdminUpdateAuthEventFeedback2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminUpdateAuthEventFeedback2Request](src/AmazonCognito/Requests/Operations/AdminUpdateAuthEventFeedback2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminUpdateAuthEventFeedback2Error](src/AmazonCognito/Errors/AdminUpdateAuthEventFeedback2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminUpdateDeviceStatus2(AdminUpdateDeviceStatus2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the status of a user's device so that it is marked as remembered or not remembered for the purpose of device authentication. Device authentication is a "remember me" mechanism that silently completes sign-in from trusted devices with a device key instead of a user-provided MFA code. This operation changes the status of a device without deleting it, so you can enable it again later. For more information about device authentication, see Working with devices. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminUpdateDeviceStatus2(new AdminUpdateDeviceStatus2Request
    {
        XAmzTarget = XAmzTargetAdminUpdateDeviceStatus.AwsCognitoIdentityProviderServiceAdminUpdateDeviceStatus,
    });
}
catch (ApiException<AdminUpdateDeviceStatus2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminUpdateDeviceStatus2Request](src/AmazonCognito/Requests/Operations/AdminUpdateDeviceStatus2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminUpdateDeviceStatus2Error](src/AmazonCognito/Errors/AdminUpdateDeviceStatus2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminUpdateUserAttributes2(AdminUpdateUserAttributes2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the specified user's attributes. To delete an attribute from your user, submit the attribute in your API request with a blank value. For custom attributes, you must add a custom: prefix to the attribute name, for example custom:department. This operation can set a user's email address or phone number as verified and permit immediate sign-in in user pools that require verification of these attributes. To do this, set the email_verified or phone_number_verified attribute to true. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints This action might generate an SMS text message. Starting June 1, 2021, US telecom carriers require you to register an origination phone number before you can send SMS messages to US phone numbers. If you use SMS text messages in Amazon Cognito, you must register a phone number with Amazon Pinpoint. Amazon Cognito uses the registered numbe

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminUpdateUserAttributes2(new AdminUpdateUserAttributes2Request
    {
        XAmzTarget = XAmzTargetAdminUpdateUserAttributes.AwsCognitoIdentityProviderServiceAdminUpdateUserAttributes,
    });
}
catch (ApiException<AdminUpdateUserAttributes2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminUpdateUserAttributes2Request](src/AmazonCognito/Requests/Operations/AdminUpdateUserAttributes2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminUpdateUserAttributes2Error](src/AmazonCognito/Errors/AdminUpdateUserAttributes2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdminUserGlobalSignOut2(AdminUserGlobalSignOut2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Invalidates the identity, access, and refresh tokens that Amazon Cognito issued to a user. Call this operation with your administrative credentials when your user signs out of your app. This results in the following behavior. Amazon Cognito no longer accepts token-authorized user operations that you authorize with a signed-out user's access tokens. For more information, see Using the Amazon Cognito user pools API and user pool endpoints. Amazon Cognito returns an Access Token has been revoked error when your app attempts to authorize a user pools API request with a revoked access token that contains the scope aws.cognito.signin.user.admin. Amazon Cognito no longer accepts a signed-out user's ID token in a GetId request to an identity pool with ServerSideTokenCheck enabled for its user pool IdP configuration in CognitoIdentityProvider. Amazon Cognito no longer accepts a signed-out user's refresh tokens in refresh requests. Other requests might be valid until your user's token expires. This operation doesn't clear the managed login session cookie. To clear the session for a user who signed in with managed login or the classic hosted UI, direct their browser session to the logout endp

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdminUserGlobalSignOut2(new AdminUserGlobalSignOut2Request
    {
        XAmzTarget = XAmzTargetAdminUserGlobalSignOut.AwsCognitoIdentityProviderServiceAdminUserGlobalSignOut,
    });
}
catch (ApiException<AdminUserGlobalSignOut2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdminUserGlobalSignOut2Request](src/AmazonCognito/Requests/Operations/AdminUserGlobalSignOut2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AdminUserGlobalSignOut2Error](src/AmazonCognito/Errors/AdminUserGlobalSignOut2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;BulkPublishResponse&gt; BulkPublish(BulkPublishRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Initiates a bulk publish of all existing datasets for an Identity Pool to the configured stream. Customers are limited to one successful bulk publish per 24 hours. Bulk publish is an asynchronous request, customers can see the status of the request via the GetBulkPublishDetails operation.This API can only be called with developer credentials. You cannot call this API with the temporary user credentials provided by Cognito Identity.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.BulkPublish(new BulkPublishRequest
    {
        IdentityPoolId = "some example string",
    });
    // TODO: Handle 'response' of type BulkPublishResponse
}
catch (ApiException<BulkPublishError> ex)
{
    if (ex.Error.TryGetAlreadyStreamedException(out var error))
    {
        // TODO: Handle 'error' of type AlreadyStreamedException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BulkPublishRequest](src/AmazonCognito/Requests/Operations/BulkPublishRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[BulkPublishResponse](src/AmazonCognito/Models/BulkPublishResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[BulkPublishError](src/AmazonCognito/Errors/BulkPublishError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ChangePassword2(ChangePassword2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Changes the password for the currently signed-in user. Authorize this action with a signed-in user's access token. It must include the scope aws.cognito.signin.user.admin. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ChangePassword2(new ChangePassword2Request
    {
        XAmzTarget = XAmzTargetChangePassword.AwsCognitoIdentityProviderServiceChangePassword,
    });
}
catch (ApiException<ChangePassword2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ChangePassword2Request](src/AmazonCognito/Requests/Operations/ChangePassword2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ChangePassword2Error](src/AmazonCognito/Errors/ChangePassword2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CompleteWebAuthnRegistration(CompleteWebAuthnRegistrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Completes registration of a passkey authenticator for the currently signed-in user. Authorize this action with a signed-in user's access token. It must include the scope aws.cognito.signin.user.admin.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.CompleteWebAuthnRegistration(new CompleteWebAuthnRegistrationOperationRequest
    {
        XAmzTarget = XAmzTargetCompleteWebAuthnRegistration.AwsCognitoIdentityProviderServiceCompleteWebAuthnRegistration,
    });
}
catch (ApiException<CompleteWebAuthnRegistrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompleteWebAuthnRegistrationOperationRequest](src/AmazonCognito/Requests/Operations/CompleteWebAuthnRegistrationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[CompleteWebAuthnRegistrationError](src/AmazonCognito/Errors/CompleteWebAuthnRegistrationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ConfirmDevice2(ConfirmDevice2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Confirms a device that a user wants to remember. A remembered device is a "Remember me on this device" option for user pools that perform authentication with the device key of a trusted device in the back end, instead of a user-provided MFA code. For more information about device authentication, see Working with user devices in your user pool. Authorize this action with a signed-in user's access token. It must include the scope aws.cognito.signin.user.admin. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ConfirmDevice2(new ConfirmDevice2Request
    {
        XAmzTarget = XAmzTargetConfirmDevice.AwsCognitoIdentityProviderServiceConfirmDevice,
    });
}
catch (ApiException<ConfirmDevice2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConfirmDevice2Request](src/AmazonCognito/Requests/Operations/ConfirmDevice2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ConfirmDevice2Error](src/AmazonCognito/Errors/ConfirmDevice2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ConfirmForgotPassword2(ConfirmForgotPassword2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This public API operation accepts a confirmation code that Amazon Cognito sent to a user and accepts a new password for that user. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ConfirmForgotPassword2(new ConfirmForgotPassword2Request
    {
        XAmzTarget = XAmzTargetConfirmForgotPassword.AwsCognitoIdentityProviderServiceConfirmForgotPassword,
    });
}
catch (ApiException<ConfirmForgotPassword2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConfirmForgotPassword2Request](src/AmazonCognito/Requests/Operations/ConfirmForgotPassword2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ConfirmForgotPassword2Error](src/AmazonCognito/Errors/ConfirmForgotPassword2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ConfirmSignUp2(ConfirmSignUp2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Confirms the account of a new user. This public API operation submits a code that Amazon Cognito sent to your user when they signed up in your user pool. After your user enters their code, they confirm ownership of the email address or phone number that they provided, and their user account becomes active. Depending on your user pool configuration, your users will receive their confirmation code in an email or SMS message. Local users who signed up in your user pool are the only type of user who can confirm sign-up with a code. Users who federate through an external identity provider (IdP) have already been confirmed by their IdP. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ConfirmSignUp2(new ConfirmSignUp2Request
    {
        XAmzTarget = XAmzTargetConfirmSignUp.AwsCognitoIdentityProviderServiceConfirmSignUp,
    });
}
catch (ApiException<ConfirmSignUp2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConfirmSignUp2Request](src/AmazonCognito/Requests/Operations/ConfirmSignUp2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ConfirmSignUp2Error](src/AmazonCognito/Errors/ConfirmSignUp2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteWebAuthnCredential(DeleteWebAuthnCredentialOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a registered passkey, or WebAuthn, authenticator for the currently signed-in user. Authorize this action with a signed-in user's access token. It must include the scope aws.cognito.signin.user.admin. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DeleteWebAuthnCredential(new DeleteWebAuthnCredentialOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteWebAuthnCredential.AwsCognitoIdentityProviderServiceDeleteWebAuthnCredential,
    });
}
catch (ApiException<DeleteWebAuthnCredentialError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteWebAuthnCredentialOperationRequest](src/AmazonCognito/Requests/Operations/DeleteWebAuthnCredentialOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DeleteWebAuthnCredentialError](src/AmazonCognito/Errors/DeleteWebAuthnCredentialError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeIdentityPoolUsageResponse&gt; DescribeIdentityPoolUsage(DescribeIdentityPoolUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets usage details (for example, data storage) about a particular identity pool. This API can only be called with developer credentials. You cannot call this API with the temporary user credentials provided by Cognito Identity. DescribeIdentityPoolUsage The following examples have been edited for readability. POST / HTTP/1.1 CONTENT-TYPE: application/json X-AMZN-REQUESTID: 8dc0e749-c8cd-48bd-8520-da6be00d528b X-AMZ-TARGET: com.amazonaws.cognito.sync.model.AWSCognitoSyncService.DescribeIdentityPoolUsage HOST: cognito-sync.us-east-1.amazonaws.com:443 X-AMZ-DATE: 20141111T205737Z AUTHORIZATION: AWS4-HMAC-SHA256 Credential=, SignedHeaders=content-type;host;x-amz-date;x-amz-target;x-amzn-requestid, Signature= { "Operation": "com.amazonaws.cognito.sync.model#DescribeIdentityPoolUsage", "Service": "com.amazonaws.cognito.sync.model#AWSCognitoSyncService", "Input": { "IdentityPoolId": "IDENTITY_POOL_ID" } } 1.1 200 OK x-amzn-requestid: 8dc0e749-c8cd-48bd-8520-da6be00d528b content-type: application/json content-length: 271 date: Tue, 11 Nov 2014 20:57:37 GMT { "Output": { "__type": "com.amazonaws.cognito.sync.model#DescribeIdentityPoolUsageResponse", "IdentityPoolUsage": { "DataStorage": 0,

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DescribeIdentityPoolUsage(new DescribeIdentityPoolUsageRequest
    {
        IdentityPoolId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeIdentityPoolUsageResponse
}
catch (ApiException<DescribeIdentityPoolUsageError> ex)
{
    if (ex.Error.TryGetCognitoSyncInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type CognitoSyncInvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeIdentityPoolUsageRequest](src/AmazonCognito/Requests/Operations/DescribeIdentityPoolUsageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeIdentityPoolUsageResponse](src/AmazonCognito/Models/DescribeIdentityPoolUsageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DescribeIdentityPoolUsageError](src/AmazonCognito/Errors/DescribeIdentityPoolUsageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeIdentityUsageResponse&gt; DescribeIdentityUsage(DescribeIdentityUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets usage information for an identity, including number of datasets and data usage. This API can be called with temporary user credentials provided by Cognito Identity or with developer credentials. DescribeIdentityUsage The following examples have been edited for readability. POST / HTTP/1.1 CONTENT-TYPE: application/json X-AMZN-REQUESTID: 33f9b4e4-a177-4aad-a3bb-6edb7980b283 X-AMZ-TARGET: com.amazonaws.cognito.sync.model.AWSCognitoSyncService.DescribeIdentityUsage HOST: cognito-sync.us-east-1.amazonaws.com:443 X-AMZ-DATE: 20141111T215129Z AUTHORIZATION: AWS4-HMAC-SHA256 Credential=, SignedHeaders=content-type;host;x-amz-date;x-amz-target;x-amzn-requestid, Signature= { "Operation": "com.amazonaws.cognito.sync.model#DescribeIdentityUsage", "Service": "com.amazonaws.cognito.sync.model#AWSCognitoSyncService", "Input": { "IdentityPoolId": "IDENTITY_POOL_ID", "IdentityId": "IDENTITY_ID" } } 1.1 200 OK x-amzn-requestid: 33f9b4e4-a177-4aad-a3bb-6edb7980b283 content-type: application/json content-length: 318 date: Tue, 11 Nov 2014 21:51:29 GMT { "Output": { "__type": "com.amazonaws.cognito.sync.model#DescribeIdentityUsageResponse", "IdentityUsage": { "DataStorage": 16, "DatasetCount": 1,

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.DescribeIdentityUsage(new DescribeIdentityUsageRequest
    {
        IdentityPoolId = "some example string",
        IdentityId = "some example string",
    });
    // TODO: Handle 'response' of type DescribeIdentityUsageResponse
}
catch (ApiException<DescribeIdentityUsageError> ex)
{
    if (ex.Error.TryGetCognitoSyncInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type CognitoSyncInvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeIdentityUsageRequest](src/AmazonCognito/Requests/Operations/DescribeIdentityUsageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeIdentityUsageResponse](src/AmazonCognito/Models/DescribeIdentityUsageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DescribeIdentityUsageError](src/AmazonCognito/Errors/DescribeIdentityUsageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ForgetDevice2(ForgetDevice2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given a device key, deletes a remembered device as the currently signed-in user. For more information about device authentication, see Working with user devices in your user pool. Authorize this action with a signed-in user's access token. It must include the scope aws.cognito.signin.user.admin. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ForgetDevice2(new ForgetDevice2Request
    {
        XAmzTarget = XAmzTargetForgetDevice.AwsCognitoIdentityProviderServiceForgetDevice,
    });
}
catch (ApiException<ForgetDevice2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ForgetDevice2Request](src/AmazonCognito/Requests/Operations/ForgetDevice2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ForgetDevice2Error](src/AmazonCognito/Errors/ForgetDevice2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ForgotPassword2(ForgotPassword2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends a password-reset confirmation code to the email address or phone number of the requested username. The message delivery method is determined by the user's available attributes and the AccountRecoverySetting configuration of the user pool. For the Username parameter, you can use the username or an email, phone, or preferred username alias. If neither a verified phone number nor a verified email exists, Amazon Cognito responds with an InvalidParameterException error . If your app client has a client secret and you don't provide a SECRET_HASH parameter, this API returns NotAuthorizedException. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints. This action might generate an SMS text message. Starting June 1, 2021, US telecom carriers require you to register an origination phone number before you can send SMS messages to US phone numbers. If you use SMS text message

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ForgotPassword2(new ForgotPassword2Request
    {
        XAmzTarget = XAmzTargetForgotPassword.AwsCognitoIdentityProviderServiceForgotPassword,
    });
}
catch (ApiException<ForgotPassword2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ForgotPassword2Request](src/AmazonCognito/Requests/Operations/ForgotPassword2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ForgotPassword2Error](src/AmazonCognito/Errors/ForgotPassword2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetBulkPublishDetailsResponse&gt; GetBulkPublishDetails(GetBulkPublishDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the status of the last BulkPublish operation for an identity pool.This API can only be called with developer credentials. You cannot call this API with the temporary user credentials provided by Cognito Identity.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetBulkPublishDetails(new GetBulkPublishDetailsRequest
    {
        IdentityPoolId = "some example string",
    });
    // TODO: Handle 'response' of type GetBulkPublishDetailsResponse
}
catch (ApiException<GetBulkPublishDetailsError> ex)
{
    if (ex.Error.TryGetCognitoSyncInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type CognitoSyncInvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetBulkPublishDetailsRequest](src/AmazonCognito/Requests/Operations/GetBulkPublishDetailsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetBulkPublishDetailsResponse](src/AmazonCognito/Models/GetBulkPublishDetailsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[GetBulkPublishDetailsError](src/AmazonCognito/Errors/GetBulkPublishDetailsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetClientToken(GetClientTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Issues an access token for machine-to-machine (M2M) authorization. Your app client provides its client ID and secret, and receives an access token that authorizes requests to your resource servers. To use this operation, you must configure the app client with a client secret and enable the ALLOW_CLIENT_TOKEN_AUTH authentication flow. The ALLOW_CLIENT_TOKEN_AUTH flow is mutually exclusive with user authentication flows. It must be the only authentication flow that you configure for the app client. For more information, see Scopes, M2M, and resource servers. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetClientToken(new GetClientTokenOperationRequest
    {
        XAmzTarget = XAmzTargetGetClientToken.AwsCognitoIdentityProviderServiceGetClientToken,
    });
}
catch (ApiException<GetClientTokenError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetClientTokenOperationRequest](src/AmazonCognito/Requests/Operations/GetClientTokenOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[GetClientTokenError](src/AmazonCognito/Errors/GetClientTokenError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetCognitoEventsResponse&gt; GetCognitoEvents(GetCognitoEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the events and the corresponding Lambda functions associated with an identity pool.This API can only be called with developer credentials. You cannot call this API with the temporary user credentials provided by Cognito Identity.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetCognitoEvents(new GetCognitoEventsRequest
    {
        IdentityPoolId = "some example string",
    });
    // TODO: Handle 'response' of type GetCognitoEventsResponse
}
catch (ApiException<GetCognitoEventsError> ex)
{
    if (ex.Error.TryGetCognitoSyncInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type CognitoSyncInvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCognitoEventsRequest](src/AmazonCognito/Requests/Operations/GetCognitoEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetCognitoEventsResponse](src/AmazonCognito/Models/GetCognitoEventsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[GetCognitoEventsError](src/AmazonCognito/Errors/GetCognitoEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;GetIdentityPoolConfigurationResponse&gt; GetIdentityPoolConfiguration(GetIdentityPoolConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the configuration settings of an identity pool.This API can only be called with developer credentials. You cannot call this API with the temporary user credentials provided by Cognito Identity. GetIdentityPoolConfiguration The following examples have been edited for readability. POST / HTTP/1.1 CONTENT-TYPE: application/json X-AMZN-REQUESTID: b1cfdd4b-f620-4fe4-be0f-02024a1d33da X-AMZ-TARGET: com.amazonaws.cognito.sync.model.AWSCognitoSyncService.GetIdentityPoolConfiguration HOST: cognito-sync.us-east-1.amazonaws.com X-AMZ-DATE: 20141004T195722Z AUTHORIZATION: AWS4-HMAC-SHA256 Credential=, SignedHeaders=content-type;content-length;host;x-amz-date;x-amz-target, Signature= { "Operation": "com.amazonaws.cognito.sync.model#GetIdentityPoolConfiguration", "Service": "com.amazonaws.cognito.sync.model#AWSCognitoSyncService", "Input": { "IdentityPoolId": "ID_POOL_ID" } } 1.1 200 OK x-amzn-requestid: b1cfdd4b-f620-4fe4-be0f-02024a1d33da date: Sat, 04 Oct 2014 19:57:22 GMT content-type: application/json content-length: 332 { "Output": { "__type": "com.amazonaws.cognito.sync.model#GetIdentityPoolConfigurationResponse", "IdentityPoolId": "ID_POOL_ID", "PushSync": { "ApplicationArns": ["PLA

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.GetIdentityPoolConfiguration(new GetIdentityPoolConfigurationRequest
    {
        IdentityPoolId = "some example string",
    });
    // TODO: Handle 'response' of type GetIdentityPoolConfigurationResponse
}
catch (ApiException<GetIdentityPoolConfigurationError> ex)
{
    if (ex.Error.TryGetCognitoSyncInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type CognitoSyncInvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetIdentityPoolConfigurationRequest](src/AmazonCognito/Requests/Operations/GetIdentityPoolConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[GetIdentityPoolConfigurationResponse](src/AmazonCognito/Models/GetIdentityPoolConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[GetIdentityPoolConfigurationError](src/AmazonCognito/Errors/GetIdentityPoolConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetProvisionedLimit(GetProvisionedLimitOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the current provisioned limit for a specific API category. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetProvisionedLimit(new GetProvisionedLimitOperationRequest
    {
        XAmzTarget = XAmzTargetGetProvisionedLimit.AwsCognitoIdentityProviderServiceGetProvisionedLimit,
    });
}
catch (ApiException<GetProvisionedLimitError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetProvisionedLimitOperationRequest](src/AmazonCognito/Requests/Operations/GetProvisionedLimitOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[GetProvisionedLimitError](src/AmazonCognito/Errors/GetProvisionedLimitError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetTokensFromRefreshToken(GetTokensFromRefreshTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Given a refresh token, issues new ID, access, and optionally refresh tokens for the user who owns the submitted token. This operation issues a new refresh token and invalidates the original refresh token after an optional grace period when refresh token rotation is enabled. If refresh token rotation is disabled, issues new ID and access tokens only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetTokensFromRefreshToken(new GetTokensFromRefreshTokenOperationRequest
    {
        XAmzTarget = XAmzTargetGetTokensFromRefreshToken.AwsCognitoIdentityProviderServiceGetTokensFromRefreshToken,
    });
}
catch (ApiException<GetTokensFromRefreshTokenError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTokensFromRefreshTokenOperationRequest](src/AmazonCognito/Requests/Operations/GetTokensFromRefreshTokenOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[GetTokensFromRefreshTokenError](src/AmazonCognito/Errors/GetTokensFromRefreshTokenError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetUserAuthFactors(GetUserAuthFactorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the authentication options for the currently signed-in user. Returns the following: The user's multi-factor authentication (MFA) preferences. The user's options for choice-based authentication with the USER_AUTH flow. Authorize this action with a signed-in user's access token. It must include the scope aws.cognito.signin.user.admin. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetUserAuthFactors(new GetUserAuthFactorsOperationRequest
    {
        XAmzTarget = XAmzTargetGetUserAuthFactors.AwsCognitoIdentityProviderServiceGetUserAuthFactors,
    });
}
catch (ApiException<GetUserAuthFactorsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetUserAuthFactorsOperationRequest](src/AmazonCognito/Requests/Operations/GetUserAuthFactorsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[GetUserAuthFactorsError](src/AmazonCognito/Errors/GetUserAuthFactorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetUserPoolClientSessionConfiguration(GetUserPoolClientSessionConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the session configuration for a user pool app client. If you have never called SetUserPoolClientSessionConfiguration for the app client, this operation returns the default SSO session maximum validity of 60 minutes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetUserPoolClientSessionConfiguration(
        new GetUserPoolClientSessionConfigurationOperationRequest
        {
            XAmzTarget = XAmzTargetGetUserPoolClientSessionConfiguration.AwsCognitoIdentityProviderServiceGetUserPoolClientSessionConfiguration,
        });
}
catch (ApiException<GetUserPoolClientSessionConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetUserPoolClientSessionConfigurationOperationRequest](src/AmazonCognito/Requests/Operations/GetUserPoolClientSessionConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[GetUserPoolClientSessionConfigurationError](src/AmazonCognito/Errors/GetUserPoolClientSessionConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetUserPoolSessionConfiguration(GetUserPoolSessionConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the session tracking configuration for a user pool, including whether session tracking is enabled and the pool-wide maximum number of active token sessions for each user. If you have never called SetUserPoolSessionConfiguration for the user pool, this operation returns the default values: UserSessionTracking as DISABLED and a MaxPerUser value of 20.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetUserPoolSessionConfiguration(new GetUserPoolSessionConfigurationOperationRequest
    {
        XAmzTarget = XAmzTargetGetUserPoolSessionConfiguration.AwsCognitoIdentityProviderServiceGetUserPoolSessionConfiguration,
    });
}
catch (ApiException<GetUserPoolSessionConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetUserPoolSessionConfigurationOperationRequest](src/AmazonCognito/Requests/Operations/GetUserPoolSessionConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[GetUserPoolSessionConfigurationError](src/AmazonCognito/Errors/GetUserPoolSessionConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GlobalSignOut2(GlobalSignOut2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Invalidates the identity, access, and refresh tokens that Amazon Cognito issued to a user. Call this operation when your user signs out of your app. This results in the following behavior. Amazon Cognito no longer accepts token-authorized user operations that you authorize with a signed-out user's access tokens. For more information, see Using the Amazon Cognito user pools API and user pool endpoints. Amazon Cognito returns an Access Token has been revoked error when your app attempts to authorize a user pools API request with a revoked access token that contains the scope aws.cognito.signin.user.admin. Amazon Cognito no longer accepts a signed-out user's ID token in a GetId request to an identity pool with ServerSideTokenCheck enabled for its user pool IdP configuration in CognitoIdentityProvider. Amazon Cognito no longer accepts a signed-out user's refresh tokens in refresh requests. Other requests might be valid until your user's token expires. This operation doesn't clear the managed login session cookie. To clear the session for a user who signed in with managed login or the classic hosted UI, direct their browser session to the logout endpoint. Authorize this action with a si

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GlobalSignOut2(new GlobalSignOut2Request
    {
        XAmzTarget = XAmzTargetGlobalSignOut.AwsCognitoIdentityProviderServiceGlobalSignOut,
    });
}
catch (ApiException<GlobalSignOut2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GlobalSignOut2Request](src/AmazonCognito/Requests/Operations/GlobalSignOut2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[GlobalSignOut2Error](src/AmazonCognito/Errors/GlobalSignOut2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task InitiateAuth2(InitiateAuth2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Declares an authentication flow and initiates sign-in for a user in the Amazon Cognito user directory. Amazon Cognito might respond with an additional challenge or an AuthenticationResult that contains the outcome of a successful authentication. You can't sign in a user with a federated IdP with InitiateAuth. For more information, see Authentication. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints. This action might generate an SMS text message. Starting June 1, 2021, US telecom carriers require you to register an origination phone number before you can send SMS messages to US phone numbers. If you use SMS text messages in Amazon Cognito, you must register a phone number with Amazon Pinpoint. Amazon Cognito uses the registered number automatically. Otherwise, Amazon Cognito users who must receive SMS messages might not be able to sign up, activate their accounts, o

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.InitiateAuth2(new InitiateAuth2Request
    {
        XAmzTarget = XAmzTargetInitiateAuth.AwsCognitoIdentityProviderServiceInitiateAuth,
    });
}
catch (ApiException<InitiateAuth2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InitiateAuth2Request](src/AmazonCognito/Requests/Operations/InitiateAuth2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[InitiateAuth2Error](src/AmazonCognito/Errors/InitiateAuth2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListIdentityPoolUsageResponse&gt; ListIdentityPoolUsage(ListIdentityPoolUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a list of identity pools registered with Cognito. ListIdentityPoolUsage can only be called with developer credentials. You cannot make this API call with the temporary user credentials provided by Cognito Identity. ListIdentityPoolUsage The following examples have been edited for readability. POST / HTTP/1.1 CONTENT-TYPE: application/json X-AMZN-REQUESTID: 9be7c425-ef05-48c0-aef3-9f0ff2fe17d3 X-AMZ-TARGET: com.amazonaws.cognito.sync.model.AWSCognitoSyncService.ListIdentityPoolUsage HOST: cognito-sync.us-east-1.amazonaws.com:443 X-AMZ-DATE: 20141111T211414Z AUTHORIZATION: AWS4-HMAC-SHA256 Credential=, SignedHeaders=content-type;host;x-amz-date;x-amz-target;x-amzn-requestid, Signature= { "Operation": "com.amazonaws.cognito.sync.model#ListIdentityPoolUsage", "Service": "com.amazonaws.cognito.sync.model#AWSCognitoSyncService", "Input": { "MaxResults": "2" } } 1.1 200 OK x-amzn-requestid: 9be7c425-ef05-48c0-aef3-9f0ff2fe17d3 content-type: application/json content-length: 519 date: Tue, 11 Nov 2014 21:14:14 GMT { "Output": { "__type": "com.amazonaws.cognito.sync.model#ListIdentityPoolUsageResponse", "Count": 2, "IdentityPoolUsages": [ { "DataStorage": 0, "IdentityPoolId": "IDENTITY_

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListIdentityPoolUsage(new ListIdentityPoolUsageRequest());
    // TODO: Handle 'response' of type ListIdentityPoolUsageResponse
}
catch (ApiException<ListIdentityPoolUsageError> ex)
{
    if (ex.Error.TryGetCognitoSyncInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type CognitoSyncInvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListIdentityPoolUsageRequest](src/AmazonCognito/Requests/Operations/ListIdentityPoolUsageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListIdentityPoolUsageResponse](src/AmazonCognito/Models/ListIdentityPoolUsageResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ListIdentityPoolUsageError](src/AmazonCognito/Errors/ListIdentityPoolUsageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListRecordsResponse&gt; ListRecords(ListRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets paginated records, optionally changed after a particular sync count for a dataset and identity. With Amazon Cognito Sync, each identity has access only to its own data. Thus, the credentials used to make this API call need to have access to the identity data. ListRecords can be called with temporary user credentials provided by Cognito Identity or with developer credentials. You should use Cognito Identity credentials to make this API call. ListRecords The following examples have been edited for readability. POST / HTTP/1.1 CONTENT-TYPE: application/json X-AMZN-REQUESTID: b3d2e31e-d6b7-4612-8e84-c9ba288dab5d X-AMZ-TARGET: com.amazonaws.cognito.sync.model.AWSCognitoSyncService.ListRecords HOST: cognito-sync.us-east-1.amazonaws.com:443 X-AMZ-DATE: 20141111T183230Z AUTHORIZATION: AWS4-HMAC-SHA256 Credential=, SignedHeaders=content-type;host;x-amz-date;x-amz-target;x-amzn-requestid, Signature= { "Operation": "com.amazonaws.cognito.sync.model#ListRecords", "Service": "com.amazonaws.cognito.sync.model#AWSCognitoSyncService", "Input": { "IdentityPoolId": "IDENTITY_POOL_ID", "IdentityId": "IDENTITY_ID", "DatasetName": "newDataSet" } } 1.1 200 OK x-amzn-requestid: b3d2e31e-d6b7-4612-8e

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.ListRecords(new ListRecordsRequest
    {
        IdentityPoolId = "some example string",
        IdentityId = "some example string",
        DatasetName = "some example string",
    });
    // TODO: Handle 'response' of type ListRecordsResponse
}
catch (ApiException<ListRecordsError> ex)
{
    if (ex.Error.TryGetCognitoSyncInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type CognitoSyncInvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRecordsRequest](src/AmazonCognito/Requests/Operations/ListRecordsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListRecordsResponse](src/AmazonCognito/Models/ListRecordsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ListRecordsError](src/AmazonCognito/Errors/ListRecordsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListUserSessions(ListUserSessionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the active sessions for the currently signed-in user. Amazon Cognito authorizes this operation with the user's access token and returns all of the user's active sessions across every app client in the user pool, including both token sessions and SSO sessions. The IsCurrentSession field identifies the session that the calling access token belongs to. The results are eventually consistent, and new sessions are typically included within a few seconds.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListUserSessions(new ListUserSessionsOperationRequest
    {
        XAmzTarget = XAmzTargetListUserSessions.AwsCognitoIdentityProviderServiceListUserSessions,
    });
}
catch (ApiException<ListUserSessionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListUserSessionsOperationRequest](src/AmazonCognito/Requests/Operations/ListUserSessionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ListUserSessionsError](src/AmazonCognito/Errors/ListUserSessionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListWebAuthnCredentials(ListWebAuthnCredentialsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Generates a list of the currently signed-in user's registered passkey, or WebAuthn, credentials. Authorize this action with a signed-in user's access token. It must include the scope aws.cognito.signin.user.admin. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListWebAuthnCredentials(new ListWebAuthnCredentialsOperationRequest
    {
        XAmzTarget = XAmzTargetListWebAuthnCredentials.AwsCognitoIdentityProviderServiceListWebAuthnCredentials,
    });
}
catch (ApiException<ListWebAuthnCredentialsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWebAuthnCredentialsOperationRequest](src/AmazonCognito/Requests/Operations/ListWebAuthnCredentialsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ListWebAuthnCredentialsError](src/AmazonCognito/Errors/ListWebAuthnCredentialsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task LookupDeveloperIdentity2(LookupDeveloperIdentity2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the IdentityID associated with a DeveloperUserIdentifier or the list of DeveloperUserIdentifier values associated with an IdentityId for an existing identity. Either IdentityID or DeveloperUserIdentifier must not be null. If you supply only one of these values, the other value will be searched in the database and returned as a part of the response. If you supply both, DeveloperUserIdentifier will be matched against IdentityID. If the values are verified against the database, the response returns both values and is the same as the request. Otherwise, a ResourceConflictException is thrown. LookupDeveloperIdentity is intended for low-throughput control plane operations: for example, to enable customer service to locate an identity ID by username. If you are using it for higher-volume operations such as user authentication, your requests are likely to be throttled. GetOpenIdTokenForDeveloperIdentity is a better option for higher-volume operations for user authentication. You must use Amazon Web Services developer credentials to call this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.LookupDeveloperIdentity2(new LookupDeveloperIdentity2Request
    {
        XAmzTarget = XAmzTargetLookupDeveloperIdentity.AwsCognitoIdentityServiceLookupDeveloperIdentity,
    });
}
catch (ApiException<LookupDeveloperIdentity2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[LookupDeveloperIdentity2Request](src/AmazonCognito/Requests/Operations/LookupDeveloperIdentity2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[LookupDeveloperIdentity2Error](src/AmazonCognito/Errors/LookupDeveloperIdentity2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task MergeDeveloperIdentities2(MergeDeveloperIdentities2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Merges two users having different IdentityIds, existing in the same identity pool, and identified by the same developer provider. You can use this action to request that discrete users be merged and identified as a single user in the Cognito environment. Cognito associates the given source user (SourceUserIdentifier) with the IdentityId of the DestinationUserIdentifier. Only developer-authenticated users can be merged. If the users to be merged are associated with the same public provider, but as two different users, an exception will be thrown. The number of linked logins is limited to 20. So, the number of linked logins for the source user, SourceUserIdentifier, and the destination user, DestinationUserIdentifier, together should not be larger than 20. Otherwise, an exception will be thrown. You must use Amazon Web Services developer credentials to call this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.MergeDeveloperIdentities2(new MergeDeveloperIdentities2Request
    {
        XAmzTarget = XAmzTargetMergeDeveloperIdentities.AwsCognitoIdentityServiceMergeDeveloperIdentities,
    });
}
catch (ApiException<MergeDeveloperIdentities2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MergeDeveloperIdentities2Request](src/AmazonCognito/Requests/Operations/MergeDeveloperIdentities2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[MergeDeveloperIdentities2Error](src/AmazonCognito/Errors/MergeDeveloperIdentities2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RegisterDeviceResponse&gt; RegisterDevice(RegisterDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers a device to receive push sync notifications.This API can only be called with temporary credentials provided by Cognito Identity. You cannot call this API with developer credentials. RegisterDevice The following examples have been edited for readability. POST / HTTP/1.1 CONTENT-TYPE: application/json X-AMZN-REQUESTID: 368f9200-3eca-449e-93b3-7b9c08d8e185 X-AMZ-TARGET: com.amazonaws.cognito.sync.model.AWSCognitoSyncService.RegisterDevice HOST: cognito-sync.us-east-1.amazonaws.com X-AMZ-DATE: 20141004T194643Z X-AMZ-SECURITY-TOKEN: AUTHORIZATION: AWS4-HMAC-SHA256 Credential=, SignedHeaders=content-type;content-length;host;x-amz-date;x-amz-target, Signature= { "Operation": "com.amazonaws.cognito.sync.model#RegisterDevice", "Service": "com.amazonaws.cognito.sync.model#AWSCognitoSyncService", "Input": { "IdentityPoolId": "ID_POOL_ID", "IdentityId": "IDENTITY_ID", "Platform": "GCM", "Token": "PUSH_TOKEN" } } 1.1 200 OK x-amzn-requestid: 368f9200-3eca-449e-93b3-7b9c08d8e185 date: Sat, 04 Oct 2014 19:46:44 GMT content-type: application/json content-length: 145 { "Output": { "__type": "com.amazonaws.cognito.sync.model#RegisterDeviceResponse", "DeviceId": "5cd28fbe-dd83-47ab-9f83-190

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.RegisterDevice(new RegisterDeviceRequest
    {
        IdentityPoolId = "some example string",
        IdentityId = "some example string",
    });
    // TODO: Handle 'response' of type RegisterDeviceResponse
}
catch (ApiException<RegisterDeviceError> ex)
{
    if (ex.Error.TryGetInvalidConfigurationException(out var error))
    {
        // TODO: Handle 'error' of type InvalidConfigurationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterDeviceRequest](src/AmazonCognito/Requests/Operations/RegisterDeviceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RegisterDeviceResponse](src/AmazonCognito/Models/RegisterDeviceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[RegisterDeviceError](src/AmazonCognito/Errors/RegisterDeviceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ResendConfirmationCode2(ResendConfirmationCode2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Resends the code that confirms a new account for a user who has signed up in your user pool. Amazon Cognito sends confirmation codes to the user attribute in the AutoVerifiedAttributes property of your user pool. When you prompt new users for the confirmation code, include a "Resend code" option that generates a call to this API operation. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints. This action might generate an SMS text message. Starting June 1, 2021, US telecom carriers require you to register an origination phone number before you can send SMS messages to US phone numbers. If you use SMS text messages in Amazon Cognito, you must register a phone number with Amazon Pinpoint. Amazon Cognito uses the registered number automatically. Otherwise, Amazon Cognito users who must receive SMS messages might not be able to sign up, activate their accounts, or sign in.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ResendConfirmationCode2(new ResendConfirmationCode2Request
    {
        XAmzTarget = XAmzTargetResendConfirmationCode.AwsCognitoIdentityProviderServiceResendConfirmationCode,
    });
}
catch (ApiException<ResendConfirmationCode2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResendConfirmationCode2Request](src/AmazonCognito/Requests/Operations/ResendConfirmationCode2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ResendConfirmationCode2Error](src/AmazonCognito/Errors/ResendConfirmationCode2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RespondToAuthChallenge2(RespondToAuthChallenge2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Some API operations in a user pool generate a challenge, like a prompt for an MFA code, for device authentication that bypasses MFA, or for a custom authentication challenge. A RespondToAuthChallenge API request provides the answer to that challenge, like a code or a secure remote password (SRP). The parameters of a response to an authentication challenge vary with the type of challenge. For more information about custom authentication challenges, see Custom authentication challenge Lambda triggers. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints. This action might generate an SMS text message. Starting June 1, 2021, US telecom carriers require you to register an origination phone number before you can send SMS messages to US phone numbers. If you use SMS text messages in Amazon Cognito, you must register a phone number with Amazon Pinpoint. Amazon Cognito uses the

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RespondToAuthChallenge2(new RespondToAuthChallenge2Request
    {
        XAmzTarget = XAmzTargetRespondToAuthChallenge.AwsCognitoIdentityProviderServiceRespondToAuthChallenge,
    });
}
catch (ApiException<RespondToAuthChallenge2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RespondToAuthChallenge2Request](src/AmazonCognito/Requests/Operations/RespondToAuthChallenge2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[RespondToAuthChallenge2Error](src/AmazonCognito/Errors/RespondToAuthChallenge2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RevokeUserSession(RevokeUserSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Revokes a specific session for the currently signed-in user. Amazon Cognito authorizes this operation with the user's access token, revokes all refresh and access tokens that are associated with the session, and deletes the session record. You can't revoke the session that the calling access token belongs to.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RevokeUserSession(new RevokeUserSessionOperationRequest
    {
        XAmzTarget = XAmzTargetRevokeUserSession.AwsCognitoIdentityProviderServiceRevokeUserSession,
    });
}
catch (ApiException<RevokeUserSessionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RevokeUserSessionOperationRequest](src/AmazonCognito/Requests/Operations/RevokeUserSessionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[RevokeUserSessionError](src/AmazonCognito/Errors/RevokeUserSessionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; SetCognitoEvents(SetCognitoEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the AWS Lambda function for a given event type for an identity pool. This request only updates the key/value pair specified. Other key/values pairs are not updated. To remove a key value pair, pass a empty value for the particular key.This API can only be called with developer credentials. You cannot call this API with the temporary user credentials provided by Cognito Identity.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.SetCognitoEvents(new SetCognitoEventsRequest
    {
        IdentityPoolId = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<SetCognitoEventsError> ex)
{
    if (ex.Error.TryGetCognitoSyncInvalidParameterException(out var error))
    {
        // TODO: Handle 'error' of type CognitoSyncInvalidParameterException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetCognitoEventsRequest](src/AmazonCognito/Requests/Operations/SetCognitoEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[SetCognitoEventsError](src/AmazonCognito/Errors/SetCognitoEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SetIdentityPoolConfigurationResponse&gt; SetIdentityPoolConfiguration(SetIdentityPoolConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the necessary configuration for push sync.This API can only be called with developer credentials. You cannot call this API with the temporary user credentials provided by Cognito Identity. SetIdentityPoolConfiguration The following examples have been edited for readability. POST / HTTP/1.1 CONTENT-TYPE: application/json X-AMZN-REQUESTID: a46db021-f5dd-45d6-af5b-7069fa4a211b X-AMZ-TARGET: com.amazonaws.cognito.sync.model.AWSCognitoSyncService.SetIdentityPoolConfiguration HOST: cognito-sync.us-east-1.amazonaws.com X-AMZ-DATE: 20141004T200006Z AUTHORIZATION: AWS4-HMAC-SHA256 Credential=, SignedHeaders=content-type;content-length;host;x-amz-date;x-amz-target, Signature= { "Operation": "com.amazonaws.cognito.sync.model#SetIdentityPoolConfiguration", "Service": "com.amazonaws.cognito.sync.model#AWSCognitoSyncService", "Input": { "IdentityPoolId": "ID_POOL_ID", "PushSync": { "ApplicationArns": ["PLATFORMARN1", "PLATFORMARN2"], "RoleArn": "ROLEARN" } } } 1.1 200 OK x-amzn-requestid: a46db021-f5dd-45d6-af5b-7069fa4a211b date: Sat, 04 Oct 2014 20:00:06 GMT content-type: application/json content-length: 332 { "Output": { "__type": "com.amazonaws.cognito.sync.model#SetIdentityPoolConfigur

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.SetIdentityPoolConfiguration(new SetIdentityPoolConfigurationRequest
    {
        IdentityPoolId = "some example string",
    });
    // TODO: Handle 'response' of type SetIdentityPoolConfigurationResponse
}
catch (ApiException<SetIdentityPoolConfigurationError> ex)
{
    if (ex.Error.TryGetCognitoSyncConcurrentModificationException(out var error))
    {
        // TODO: Handle 'error' of type CognitoSyncConcurrentModificationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetIdentityPoolConfigurationRequest](src/AmazonCognito/Requests/Operations/SetIdentityPoolConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SetIdentityPoolConfigurationResponse](src/AmazonCognito/Models/SetIdentityPoolConfigurationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[SetIdentityPoolConfigurationError](src/AmazonCognito/Errors/SetIdentityPoolConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetUserPoolClientSessionConfiguration(SetUserPoolClientSessionConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the session configuration for a user pool app client. The configurable client-level setting is the maximum validity period for silent reuse of an SSO session. This operation performs a full replacement of the client-level session configuration; every request parameter is required, and session tracking must be enabled for the user pool. The user pool must be in the Essentials or Plus tier. Otherwise, this operation returns a FeatureUnavailableInTierException.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SetUserPoolClientSessionConfiguration(
        new SetUserPoolClientSessionConfigurationOperationRequest
        {
            XAmzTarget = XAmzTargetSetUserPoolClientSessionConfiguration.AwsCognitoIdentityProviderServiceSetUserPoolClientSessionConfiguration,
        });
}
catch (ApiException<SetUserPoolClientSessionConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetUserPoolClientSessionConfigurationOperationRequest](src/AmazonCognito/Requests/Operations/SetUserPoolClientSessionConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[SetUserPoolClientSessionConfigurationError](src/AmazonCognito/Errors/SetUserPoolClientSessionConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SetUserPoolSessionConfiguration(SetUserPoolSessionConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables or disables session tracking for a user pool, and sets the pool-wide maximum number of active token sessions that each user can have. This operation performs a full replacement of the pool-level session configuration; every request parameter is required. The user pool must be in the Essentials or Plus tier. Otherwise, this operation returns a FeatureUnavailableInTierException.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SetUserPoolSessionConfiguration(new SetUserPoolSessionConfigurationOperationRequest
    {
        XAmzTarget = XAmzTargetSetUserPoolSessionConfiguration.AwsCognitoIdentityProviderServiceSetUserPoolSessionConfiguration,
    });
}
catch (ApiException<SetUserPoolSessionConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetUserPoolSessionConfigurationOperationRequest](src/AmazonCognito/Requests/Operations/SetUserPoolSessionConfigurationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[SetUserPoolSessionConfigurationError](src/AmazonCognito/Errors/SetUserPoolSessionConfigurationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task SignUp2(SignUp2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers a user with an app client and requests a user name, password, and user attributes in the user pool. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints. This action might generate an SMS text message. Starting June 1, 2021, US telecom carriers require you to register an origination phone number before you can send SMS messages to US phone numbers. If you use SMS text messages in Amazon Cognito, you must register a phone number with Amazon Pinpoint. Amazon Cognito uses the registered number automatically. Otherwise, Amazon Cognito users who must receive SMS messages might not be able to sign up, activate their accounts, or sign in. If you have never used SMS text messages with Amazon Cognito or any other Amazon Web Services service, Amazon Simple Notification Service might place your account in the SMS sandbox. In sandbox mode , you can send messages only to v

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.SignUp2(new SignUp2Request
    {
        XAmzTarget = XAmzTargetSignUp.AwsCognitoIdentityProviderServiceSignUp,
    });
}
catch (ApiException<SignUp2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SignUp2Request](src/AmazonCognito/Requests/Operations/SignUp2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[SignUp2Error](src/AmazonCognito/Errors/SignUp2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartWebAuthnRegistration(StartWebAuthnRegistrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Requests credential creation options from your user pool for the currently signed-in user. Returns information about the user pool, the user profile, and authentication requirements. Users must provide this information in their request to enroll your application with their passkey provider. Authorize this action with a signed-in user's access token. It must include the scope aws.cognito.signin.user.admin.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.StartWebAuthnRegistration(new StartWebAuthnRegistrationOperationRequest
    {
        XAmzTarget = XAmzTargetStartWebAuthnRegistration.AwsCognitoIdentityProviderServiceStartWebAuthnRegistration,
    });
}
catch (ApiException<StartWebAuthnRegistrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartWebAuthnRegistrationOperationRequest](src/AmazonCognito/Requests/Operations/StartWebAuthnRegistrationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[StartWebAuthnRegistrationError](src/AmazonCognito/Errors/StartWebAuthnRegistrationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; SubscribeToDataset(SubscribeToDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Subscribes to receive notifications when a dataset is modified by another device.This API can only be called with temporary credentials provided by Cognito Identity. You cannot call this API with developer credentials. SubscribeToDataset The following examples have been edited for readability. POST / HTTP/1.1 CONTENT-TYPE: application/json X-AMZN-REQUESTID: 8b9932b7-201d-4418-a960-0a470e11de9f X-AMZ-TARGET: com.amazonaws.cognito.sync.model.AWSCognitoSyncService.SubscribeToDataset HOST: cognito-sync.us-east-1.amazonaws.com X-AMZ-DATE: 20141004T195350Z X-AMZ-SECURITY-TOKEN: AUTHORIZATION: AWS4-HMAC-SHA256 Credential=, SignedHeaders=content-type;content-length;host;x-amz-date;x-amz-target, Signature= { "Operation": "com.amazonaws.cognito.sync.model#SubscribeToDataset", "Service": "com.amazonaws.cognito.sync.model#AWSCognitoSyncService", "Input": { "IdentityPoolId": "ID_POOL_ID", "IdentityId": "IDENTITY_ID", "DatasetName": "Rufus", "DeviceId": "5cd28fbe-dd83-47ab-9f83-19093a5fb014" } } 1.1 200 OK x-amzn-requestid: 8b9932b7-201d-4418-a960-0a470e11de9f date: Sat, 04 Oct 2014 19:53:50 GMT content-type: application/json content-length: 99 { "Output": { "__type": "com.amazonaws.cognito.sync

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.SubscribeToDataset(new SubscribeToDatasetRequest
    {
        IdentityPoolId = "some example string",
        IdentityId = "some example string",
        DatasetName = "some example string",
        DeviceId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<SubscribeToDatasetError> ex)
{
    if (ex.Error.TryGetInvalidConfigurationException(out var error))
    {
        // TODO: Handle 'error' of type InvalidConfigurationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SubscribeToDatasetRequest](src/AmazonCognito/Requests/Operations/SubscribeToDatasetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[SubscribeToDatasetError](src/AmazonCognito/Errors/SubscribeToDatasetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UnlinkDeveloperIdentity2(UnlinkDeveloperIdentity2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Unlinks a DeveloperUserIdentifier from an existing identity. Unlinked developer users will be considered new identities next time they are seen. If, for a given Cognito identity, you remove all federated identities as well as the developer user identifier, the Cognito identity becomes inaccessible. You must use Amazon Web Services developer credentials to call this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UnlinkDeveloperIdentity2(new UnlinkDeveloperIdentity2Request
    {
        XAmzTarget = XAmzTargetUnlinkDeveloperIdentity.AwsCognitoIdentityServiceUnlinkDeveloperIdentity,
    });
}
catch (ApiException<UnlinkDeveloperIdentity2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UnlinkDeveloperIdentity2Request](src/AmazonCognito/Requests/Operations/UnlinkDeveloperIdentity2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[UnlinkDeveloperIdentity2Error](src/AmazonCognito/Errors/UnlinkDeveloperIdentity2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UnlinkIdentity2(UnlinkIdentity2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Unlinks a federated identity from an existing account. Unlinked logins will be considered new identities next time they are seen. Removing the last linked login will make this identity inaccessible. This is a public API. You do not need any credentials to call this API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UnlinkIdentity2(new UnlinkIdentity2Request
    {
        XAmzTarget = XAmzTargetUnlinkIdentity.AwsCognitoIdentityServiceUnlinkIdentity,
    });
}
catch (ApiException<UnlinkIdentity2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UnlinkIdentity2Request](src/AmazonCognito/Requests/Operations/UnlinkIdentity2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[UnlinkIdentity2Error](src/AmazonCognito/Errors/UnlinkIdentity2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UnsubscribeFromDataset(UnsubscribeFromDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Unsubscribes from receiving notifications when a dataset is modified by another device.This API can only be called with temporary credentials provided by Cognito Identity. You cannot call this API with developer credentials. UnsubscribeFromDataset The following examples have been edited for readability. POST / HTTP/1.1 CONTENT-TYPE: application/json X-AMZ-REQUESTSUPERTRACE: true X-AMZN-REQUESTID: 676896d6-14ca-45b1-8029-6d36b10a077e X-AMZ-TARGET: com.amazonaws.cognito.sync.model.AWSCognitoSyncService.UnsubscribeFromDataset HOST: cognito-sync.us-east-1.amazonaws.com X-AMZ-DATE: 20141004T195446Z X-AMZ-SECURITY-TOKEN: AUTHORIZATION: AWS4-HMAC-SHA256 Credential=, SignedHeaders=content-type;content-length;host;x-amz-date;x-amz-target, Signature= { "Operation": "com.amazonaws.cognito.sync.model#UnsubscribeFromDataset", "Service": "com.amazonaws.cognito.sync.model#AWSCognitoSyncService", "Input": { "IdentityPoolId": "ID_POOL_ID", "IdentityId": "IDENTITY_ID", "DatasetName": "Rufus", "DeviceId": "5cd28fbe-dd83-47ab-9f83-19093a5fb014" } } 1.1 200 OK x-amzn-requestid: 676896d6-14ca-45b1-8029-6d36b10a077e date: Sat, 04 Oct 2014 19:54:46 GMT content-type: application/json content-length: 103 {

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UnsubscribeFromDataset(new UnsubscribeFromDatasetRequest
    {
        IdentityPoolId = "some example string",
        IdentityId = "some example string",
        DatasetName = "some example string",
        DeviceId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UnsubscribeFromDatasetError> ex)
{
    if (ex.Error.TryGetInvalidConfigurationException(out var error))
    {
        // TODO: Handle 'error' of type InvalidConfigurationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UnsubscribeFromDatasetRequest](src/AmazonCognito/Requests/Operations/UnsubscribeFromDatasetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[UnsubscribeFromDatasetError](src/AmazonCognito/Errors/UnsubscribeFromDatasetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateProvisionedLimit(UpdateProvisionedLimitOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sets the provisioned limit for a specific API category. The value must be between the default limit and your account-level maximum limit in Service Quotas. Managed login user pools don't support adjustments to the UserAuthentication or UserFederation categories. To increase these limits, submit a Service Quotas increase request. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateProvisionedLimit(new UpdateProvisionedLimitOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateProvisionedLimit.AwsCognitoIdentityProviderServiceUpdateProvisionedLimit,
    });
}
catch (ApiException<UpdateProvisionedLimitError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateProvisionedLimitOperationRequest](src/AmazonCognito/Requests/Operations/UpdateProvisionedLimitOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[UpdateProvisionedLimitError](src/AmazonCognito/Errors/UpdateProvisionedLimitError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task VerifySoftwareToken2(VerifySoftwareToken2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers the current user's time-based one-time password (TOTP) authenticator with a code generated in their authenticator app from a private key that's supplied by your user pool. Marks the user's software token MFA status as "verified" if successful. The request takes an access token or a session string, but not both. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.VerifySoftwareToken2(new VerifySoftwareToken2Request
    {
        XAmzTarget = XAmzTargetVerifySoftwareToken.AwsCognitoIdentityProviderServiceVerifySoftwareToken,
    });
}
catch (ApiException<VerifySoftwareToken2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[VerifySoftwareToken2Request](src/AmazonCognito/Requests/Operations/VerifySoftwareToken2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[VerifySoftwareToken2Error](src/AmazonCognito/Errors/VerifySoftwareToken2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task VerifyUserAttribute2(VerifyUserAttribute2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Submits a verification code for a signed-in user who has added or changed a value of an auto-verified attribute. When successful, the user's attribute becomes verified and the attribute email_verified or phone_number_verified becomes true. If your user pool requires verification before Amazon Cognito updates the attribute value, this operation updates the affected attribute to its pending value. Authorize this action with a signed-in user's access token. It must include the scope aws.cognito.signin.user.admin. Amazon Cognito doesn't evaluate Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you can't use IAM credentials to authorize requests, and you can't grant IAM permissions in policies. For more information about authorization models in Amazon Cognito, see Using the Amazon Cognito user pools API and user pool endpoints.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.VerifyUserAttribute2(new VerifyUserAttribute2Request
    {
        XAmzTarget = XAmzTargetVerifyUserAttribute.AwsCognitoIdentityProviderServiceVerifyUserAttribute,
    });
}
catch (ApiException<VerifyUserAttribute2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[VerifyUserAttribute2Request](src/AmazonCognito/Requests/Operations/VerifyUserAttribute2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[VerifyUserAttribute2Error](src/AmazonCognito/Errors/VerifyUserAttribute2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Term

> Source: [Term](src/AmazonCognito/Api/Term.cs)

<details>
<summary><code>Task CreateTerms(CreateTermsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates terms documents for the requested app client. When Terms and conditions and Privacy policy documents are configured, the app client displays links to them in the sign-up page of managed login for the app client. You can provide URLs for terms documents in the languages that are supported by managed login localization. Amazon Cognito directs users to the terms documents for their current language, with fallback to default if no document exists for the language. Each request accepts one type of terms document and a map of language-to-link for that document type. You must provide both types of terms documents in at least one language before Amazon Cognito displays your terms documents. Supply each type in separate requests. For more information, see Terms documents. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Term.CreateTerms(new CreateTermsOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCognitoIdentityProviderTermApi.AwsCognitoIdentityProviderServiceCreateTerms,
    });
}
catch (ApiException<CreateTermsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTermsOperationRequest](src/AmazonCognito/Requests/Term/CreateTermsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[CreateTermsError](src/AmazonCognito/Errors/CreateTermsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteTerms(DeleteTermsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the terms documents with the requested ID from your app client. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Term.DeleteTerms(new DeleteTermsOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteTerms.AwsCognitoIdentityProviderServiceDeleteTerms,
    });
}
catch (ApiException<DeleteTermsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTermsOperationRequest](src/AmazonCognito/Requests/Term/DeleteTermsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DeleteTermsError](src/AmazonCognito/Errors/DeleteTermsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeTerms(DescribeTermsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns details for the requested terms documents ID. For more information, see Terms documents. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Term.DescribeTerms(new DescribeTermsOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeTerms.AwsCognitoIdentityProviderServiceDescribeTerms,
    });
}
catch (ApiException<DescribeTermsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeTermsOperationRequest](src/AmazonCognito/Requests/Term/DescribeTermsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DescribeTermsError](src/AmazonCognito/Errors/DescribeTermsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeTermsByClient(DescribeTermsByClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns details for the terms documents that are associated with an app client, identified by the app client ID, user pool ID, and terms name. For more information, see Terms documents. To call DescribeTermsByClient, you must have the cognito-idp:DescribeTermsByClient Identity and Access Management (IAM) permission. An IAM policy that denies cognito-idp:DescribeTerms also denies requests to DescribeTermsByClient. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Term.DescribeTermsByClient(new DescribeTermsByClientOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeTermsByClient.AwsCognitoIdentityProviderServiceDescribeTermsByClient,
    });
}
catch (ApiException<DescribeTermsByClientError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeTermsByClientOperationRequest](src/AmazonCognito/Requests/Term/DescribeTermsByClientOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DescribeTermsByClientError](src/AmazonCognito/Errors/DescribeTermsByClientError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTerms(ListTermsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns details about all terms documents for the requested user pool. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Term.ListTerms(new ListTermsOperationRequest
    {
        XAmzTarget = XAmzTargetListTerms.AwsCognitoIdentityProviderServiceListTerms,
    });
}
catch (ApiException<ListTermsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTermsOperationRequest](src/AmazonCognito/Requests/Term/ListTermsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ListTermsError](src/AmazonCognito/Errors/ListTermsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateTerms(UpdateTermsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies existing terms documents for the requested app client. When Terms and conditions and Privacy policy documents are configured, the app client displays links to them in the sign-up page of managed login for the app client. You can provide URLs for terms documents in the languages that are supported by managed login localization. Amazon Cognito directs users to the terms documents for their current language, with fallback to default if no document exists for the language. Each request accepts one type of terms document and a map of language-to-link for that document type. You must provide both types of terms documents in at least one language before Amazon Cognito displays your terms documents. Supply each type in separate requests. For more information, see Terms documents. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Term.UpdateTerms(new UpdateTermsOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateTerms.AwsCognitoIdentityProviderServiceUpdateTerms,
    });
}
catch (ApiException<UpdateTermsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateTermsOperationRequest](src/AmazonCognito/Requests/Term/UpdateTermsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[UpdateTermsError](src/AmazonCognito/Errors/UpdateTermsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## UserPoolClientSecret

> Source: [UserPoolClientSecret](src/AmazonCognito/Api/UserPoolClientSecret.cs)

<details>
<summary><code>Task AddUserPoolClientSecret(AddUserPoolClientSecretOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new client secret for an existing confidential user pool app client. Supports up to 2 active secrets per app client for zero-downtime credential rotation workflows.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.UserPoolClientSecret.AddUserPoolClientSecret(new AddUserPoolClientSecretOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCognitoIdentityProviderUserPoolClientSecretApi.AwsCognitoIdentityProviderServiceAddUserPoolClientSecret,
    });
}
catch (ApiException<AddUserPoolClientSecretError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddUserPoolClientSecretOperationRequest](src/AmazonCognito/Requests/UserPoolClientSecret/AddUserPoolClientSecretOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[AddUserPoolClientSecretError](src/AmazonCognito/Errors/AddUserPoolClientSecretError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteUserPoolClientSecret(DeleteUserPoolClientSecretOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a specific client secret from a user pool app client. You cannot delete the last remaining secret for an app client.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.UserPoolClientSecret.DeleteUserPoolClientSecret(new DeleteUserPoolClientSecretOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteUserPoolClientSecret.AwsCognitoIdentityProviderServiceDeleteUserPoolClientSecret,
    });
}
catch (ApiException<DeleteUserPoolClientSecretError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteUserPoolClientSecretOperationRequest](src/AmazonCognito/Requests/UserPoolClientSecret/DeleteUserPoolClientSecretOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DeleteUserPoolClientSecretError](src/AmazonCognito/Errors/DeleteUserPoolClientSecretError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListUserPoolClientSecrets(ListUserPoolClientSecretsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all client secrets associated with a user pool app client. Returns metadata about the secrets. The response does not include pagination tokens as there are only 2 secrets at any given time and we return both with every ListUserPoolClientSecrets call. For security reasons, the response never reveals the actual secret value in ClientSecretValue.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.UserPoolClientSecret.ListUserPoolClientSecrets(new ListUserPoolClientSecretsOperationRequest
    {
        XAmzTarget = XAmzTargetListUserPoolClientSecrets.AwsCognitoIdentityProviderServiceListUserPoolClientSecrets,
    });
}
catch (ApiException<ListUserPoolClientSecretsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListUserPoolClientSecretsOperationRequest](src/AmazonCognito/Requests/UserPoolClientSecret/ListUserPoolClientSecretsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ListUserPoolClientSecretsError](src/AmazonCognito/Errors/ListUserPoolClientSecretsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## UserPoolReplica

> Source: [UserPoolReplica](src/AmazonCognito/Api/UserPoolReplica.cs)

<details>
<summary><code>Task CreateUserPoolReplica(CreateUserPoolReplicaOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a replica of an existing user pool in a specified Amazon Web Services Region. The replica enables multi-region replication for high availability and disaster recovery. To create a replica, you must have permissions to create user pools in the target Region. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.UserPoolReplica.CreateUserPoolReplica(new CreateUserPoolReplicaOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonCognitoIdentityProviderUserPoolReplicaApi.AwsCognitoIdentityProviderServiceCreateUserPoolReplica,
    });
}
catch (ApiException<CreateUserPoolReplicaError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateUserPoolReplicaOperationRequest](src/AmazonCognito/Requests/UserPoolReplica/CreateUserPoolReplicaOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[CreateUserPoolReplicaError](src/AmazonCognito/Errors/CreateUserPoolReplicaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteUserPoolReplica(DeleteUserPoolReplicaOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a secondary replica user pool. You can only delete replicas that are in the INACTIVE status. This operation must be called from the primary Region. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.UserPoolReplica.DeleteUserPoolReplica(new DeleteUserPoolReplicaOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteUserPoolReplica.AwsCognitoIdentityProviderServiceDeleteUserPoolReplica,
    });
}
catch (ApiException<DeleteUserPoolReplicaError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteUserPoolReplicaOperationRequest](src/AmazonCognito/Requests/UserPoolReplica/DeleteUserPoolReplicaOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[DeleteUserPoolReplicaError](src/AmazonCognito/Errors/DeleteUserPoolReplicaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListUserPoolReplicas(ListUserPoolReplicasOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all replicas for a user pool, including both primary and secondary replicas. We recommend using pagination to ensure that the operation returns quickly and successfully. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.UserPoolReplica.ListUserPoolReplicas(new ListUserPoolReplicasOperationRequest
    {
        XAmzTarget = XAmzTargetListUserPoolReplicas.AwsCognitoIdentityProviderServiceListUserPoolReplicas,
    });
}
catch (ApiException<ListUserPoolReplicasError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListUserPoolReplicasOperationRequest](src/AmazonCognito/Requests/UserPoolReplica/ListUserPoolReplicasOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[ListUserPoolReplicasError](src/AmazonCognito/Errors/ListUserPoolReplicasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateUserPoolReplica(UpdateUserPoolReplicaOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates replica-specific settings for a user pool replica. You can modify the status to activate or deactivate the replica. This request can be made in both primary and secondary regions of the user pool. Amazon Cognito evaluates Identity and Access Management (IAM) policies in requests for this API operation. For this operation, you must use IAM credentials to authorize requests, and you must grant yourself the corresponding IAM permission in a policy. Learn more Signing Amazon Web Services API Requests Using the Amazon Cognito user pools API and user pool endpoints

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.UserPoolReplica.UpdateUserPoolReplica(new UpdateUserPoolReplicaOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateUserPoolReplica.AwsCognitoIdentityProviderServiceUpdateUserPoolReplica,
    });
}
catch (ApiException<UpdateUserPoolReplicaError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateUserPoolReplicaOperationRequest](src/AmazonCognito/Requests/UserPoolReplica/UpdateUserPoolReplicaOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCognito/Core/Exceptions/ApiException.cs)&lt;[UpdateUserPoolReplicaError](src/AmazonCognito/Errors/UpdateUserPoolReplicaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

