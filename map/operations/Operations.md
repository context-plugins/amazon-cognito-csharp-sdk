<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonCognito/Api/Operations.cs` · 75 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AdminAddUserToGroup2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminAddUserToGroup2(AdminAddUserToGroup2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminAddUserToGroup2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminAddUserToGroup2Request` | `src/AmazonCognito/Requests/Operations/AdminAddUserToGroup2Request.cs` |
| `XAmzTargetAdminAddUserToGroup` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminAddUserToGroup.cs` |
| `AdminAddUserToGroup2Error` | `src/AmazonCognito/Errors/AdminAddUserToGroup2Error.cs` |

### AdminConfirmSignUp2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminConfirmSignUp2(AdminConfirmSignUp2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminConfirmSignUp2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminConfirmSignUp2Request` | `src/AmazonCognito/Requests/Operations/AdminConfirmSignUp2Request.cs` |
| `XAmzTargetAdminConfirmSignUp` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminConfirmSignUp.cs` |
| `AdminConfirmSignUp2Error` | `src/AmazonCognito/Errors/AdminConfirmSignUp2Error.cs` |

### AdminCreateUser2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminCreateUser2(AdminCreateUser2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminCreateUser2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminCreateUser2Request` | `src/AmazonCognito/Requests/Operations/AdminCreateUser2Request.cs` |
| `XAmzTargetAdminCreateUser` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminCreateUser.cs` |
| `AdminCreateUser2Error` | `src/AmazonCognito/Errors/AdminCreateUser2Error.cs` |

### AdminDeleteSoftwareToken

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminDeleteSoftwareToken(AdminDeleteSoftwareTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminDeleteSoftwareTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminDeleteSoftwareTokenOperationRequest` | `src/AmazonCognito/Requests/Operations/AdminDeleteSoftwareTokenOperationRequest.cs` |
| `XAmzTargetAdminDeleteSoftwareToken` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminDeleteSoftwareToken.cs` |
| `AdminDeleteSoftwareTokenError` | `src/AmazonCognito/Errors/AdminDeleteSoftwareTokenError.cs` |

### AdminDeleteUser2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminDeleteUser2(AdminDeleteUser2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminDeleteUser2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminDeleteUser2Request` | `src/AmazonCognito/Requests/Operations/AdminDeleteUser2Request.cs` |
| `XAmzTargetAdminDeleteUser` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminDeleteUser.cs` |
| `AdminDeleteUser2Error` | `src/AmazonCognito/Errors/AdminDeleteUser2Error.cs` |

### AdminDeleteUserAttributes2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminDeleteUserAttributes2(AdminDeleteUserAttributes2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminDeleteUserAttributes2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminDeleteUserAttributes2Request` | `src/AmazonCognito/Requests/Operations/AdminDeleteUserAttributes2Request.cs` |
| `XAmzTargetAdminDeleteUserAttributes` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminDeleteUserAttributes.cs` |
| `AdminDeleteUserAttributes2Error` | `src/AmazonCognito/Errors/AdminDeleteUserAttributes2Error.cs` |

### AdminDisableProviderForUser2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminDisableProviderForUser2(AdminDisableProviderForUser2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminDisableProviderForUser2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminDisableProviderForUser2Request` | `src/AmazonCognito/Requests/Operations/AdminDisableProviderForUser2Request.cs` |
| `XAmzTargetAdminDisableProviderForUser` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminDisableProviderForUser.cs` |
| `AdminDisableProviderForUser2Error` | `src/AmazonCognito/Errors/AdminDisableProviderForUser2Error.cs` |

### AdminDisableUser2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminDisableUser2(AdminDisableUser2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminDisableUser2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminDisableUser2Request` | `src/AmazonCognito/Requests/Operations/AdminDisableUser2Request.cs` |
| `XAmzTargetAdminDisableUser` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminDisableUser.cs` |
| `AdminDisableUser2Error` | `src/AmazonCognito/Errors/AdminDisableUser2Error.cs` |

### AdminEnableUser2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminEnableUser2(AdminEnableUser2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminEnableUser2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminEnableUser2Request` | `src/AmazonCognito/Requests/Operations/AdminEnableUser2Request.cs` |
| `XAmzTargetAdminEnableUser` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminEnableUser.cs` |
| `AdminEnableUser2Error` | `src/AmazonCognito/Errors/AdminEnableUser2Error.cs` |

### AdminForgetDevice2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminForgetDevice2(AdminForgetDevice2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminForgetDevice2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminForgetDevice2Request` | `src/AmazonCognito/Requests/Operations/AdminForgetDevice2Request.cs` |
| `XAmzTargetAdminForgetDevice` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminForgetDevice.cs` |
| `AdminForgetDevice2Error` | `src/AmazonCognito/Errors/AdminForgetDevice2Error.cs` |

### AdminGetDevice2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminGetDevice2(AdminGetDevice2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminGetDevice2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminGetDevice2Request` | `src/AmazonCognito/Requests/Operations/AdminGetDevice2Request.cs` |
| `XAmzTargetAdminGetDevice` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminGetDevice.cs` |
| `AdminGetDevice2Error` | `src/AmazonCognito/Errors/AdminGetDevice2Error.cs` |

### AdminGetUser2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminGetUser2(AdminGetUser2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminGetUser2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminGetUser2Request` | `src/AmazonCognito/Requests/Operations/AdminGetUser2Request.cs` |
| `XAmzTargetAdminGetUser` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminGetUser.cs` |
| `AdminGetUser2Error` | `src/AmazonCognito/Errors/AdminGetUser2Error.cs` |

### AdminGetUserAuthFactors

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminGetUserAuthFactors(AdminGetUserAuthFactorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminGetUserAuthFactorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminGetUserAuthFactorsOperationRequest` | `src/AmazonCognito/Requests/Operations/AdminGetUserAuthFactorsOperationRequest.cs` |
| `XAmzTargetAdminGetUserAuthFactors` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminGetUserAuthFactors.cs` |
| `AdminGetUserAuthFactorsError` | `src/AmazonCognito/Errors/AdminGetUserAuthFactorsError.cs` |

### AdminInitiateAuth2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminInitiateAuth2(AdminInitiateAuth2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminInitiateAuth2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminInitiateAuth2Request` | `src/AmazonCognito/Requests/Operations/AdminInitiateAuth2Request.cs` |
| `XAmzTargetAdminInitiateAuth` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminInitiateAuth.cs` |
| `AdminInitiateAuth2Error` | `src/AmazonCognito/Errors/AdminInitiateAuth2Error.cs` |

### AdminLinkProviderForUser2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminLinkProviderForUser2(AdminLinkProviderForUser2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminLinkProviderForUser2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminLinkProviderForUser2Request` | `src/AmazonCognito/Requests/Operations/AdminLinkProviderForUser2Request.cs` |
| `XAmzTargetAdminLinkProviderForUser` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminLinkProviderForUser.cs` |
| `AdminLinkProviderForUser2Error` | `src/AmazonCognito/Errors/AdminLinkProviderForUser2Error.cs` |

### AdminListDevices2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminListDevices2(AdminListDevices2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminListDevices2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminListDevices2Request` | `src/AmazonCognito/Requests/Operations/AdminListDevices2Request.cs` |
| `XAmzTargetAdminListDevices` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminListDevices.cs` |
| `AdminListDevices2Error` | `src/AmazonCognito/Errors/AdminListDevices2Error.cs` |

### AdminListGroupsForUser2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminListGroupsForUser2(AdminListGroupsForUser2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminListGroupsForUser2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminListGroupsForUser2Request` | `src/AmazonCognito/Requests/Operations/AdminListGroupsForUser2Request.cs` |
| `XAmzTargetAdminListGroupsForUser` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminListGroupsForUser.cs` |
| `AdminListGroupsForUser2Error` | `src/AmazonCognito/Errors/AdminListGroupsForUser2Error.cs` |

### AdminListUserAuthEvents2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminListUserAuthEvents2(AdminListUserAuthEvents2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminListUserAuthEvents2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminListUserAuthEvents2Request` | `src/AmazonCognito/Requests/Operations/AdminListUserAuthEvents2Request.cs` |
| `XAmzTargetAdminListUserAuthEvents` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminListUserAuthEvents.cs` |
| `AdminListUserAuthEvents2Error` | `src/AmazonCognito/Errors/AdminListUserAuthEvents2Error.cs` |

### AdminListUserSessions

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminListUserSessions(AdminListUserSessionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminListUserSessionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminListUserSessionsOperationRequest` | `src/AmazonCognito/Requests/Operations/AdminListUserSessionsOperationRequest.cs` |
| `XAmzTargetAdminListUserSessions` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminListUserSessions.cs` |
| `AdminListUserSessionsError` | `src/AmazonCognito/Errors/AdminListUserSessionsError.cs` |

### AdminRemoveUserFromGroup2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminRemoveUserFromGroup2(AdminRemoveUserFromGroup2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminRemoveUserFromGroup2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminRemoveUserFromGroup2Request` | `src/AmazonCognito/Requests/Operations/AdminRemoveUserFromGroup2Request.cs` |
| `XAmzTargetAdminRemoveUserFromGroup` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminRemoveUserFromGroup.cs` |
| `AdminRemoveUserFromGroup2Error` | `src/AmazonCognito/Errors/AdminRemoveUserFromGroup2Error.cs` |

### AdminResetUserPassword2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminResetUserPassword2(AdminResetUserPassword2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminResetUserPassword2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminResetUserPassword2Request` | `src/AmazonCognito/Requests/Operations/AdminResetUserPassword2Request.cs` |
| `XAmzTargetAdminResetUserPassword` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminResetUserPassword.cs` |
| `AdminResetUserPassword2Error` | `src/AmazonCognito/Errors/AdminResetUserPassword2Error.cs` |

### AdminRespondToAuthChallenge2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminRespondToAuthChallenge2(AdminRespondToAuthChallenge2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminRespondToAuthChallenge2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminRespondToAuthChallenge2Request` | `src/AmazonCognito/Requests/Operations/AdminRespondToAuthChallenge2Request.cs` |
| `XAmzTargetAdminRespondToAuthChallenge` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminRespondToAuthChallenge.cs` |
| `AdminRespondToAuthChallenge2Error` | `src/AmazonCognito/Errors/AdminRespondToAuthChallenge2Error.cs` |

### AdminRevokeUserSession

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminRevokeUserSession(AdminRevokeUserSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminRevokeUserSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminRevokeUserSessionOperationRequest` | `src/AmazonCognito/Requests/Operations/AdminRevokeUserSessionOperationRequest.cs` |
| `XAmzTargetAdminRevokeUserSession` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminRevokeUserSession.cs` |
| `AdminRevokeUserSessionError` | `src/AmazonCognito/Errors/AdminRevokeUserSessionError.cs` |

### AdminSetUserMfaPreference2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminSetUserMfaPreference2(AdminSetUserMfaPreference2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminSetUserMfaPreference2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminSetUserMfaPreference2Request` | `src/AmazonCognito/Requests/Operations/AdminSetUserMfaPreference2Request.cs` |
| `XAmzTargetAdminSetUserMfaPreference` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminSetUserMfaPreference.cs` |
| `AdminSetUserMfaPreference2Error` | `src/AmazonCognito/Errors/AdminSetUserMfaPreference2Error.cs` |

### AdminSetUserPassword2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminSetUserPassword2(AdminSetUserPassword2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminSetUserPassword2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminSetUserPassword2Request` | `src/AmazonCognito/Requests/Operations/AdminSetUserPassword2Request.cs` |
| `XAmzTargetAdminSetUserPassword` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminSetUserPassword.cs` |
| `AdminSetUserPassword2Error` | `src/AmazonCognito/Errors/AdminSetUserPassword2Error.cs` |

### AdminSetUserSettings2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminSetUserSettings2(AdminSetUserSettings2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminSetUserSettings2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminSetUserSettings2Request` | `src/AmazonCognito/Requests/Operations/AdminSetUserSettings2Request.cs` |
| `XAmzTargetAdminSetUserSettings` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminSetUserSettings.cs` |
| `AdminSetUserSettings2Error` | `src/AmazonCognito/Errors/AdminSetUserSettings2Error.cs` |

### AdminUpdateAuthEventFeedback2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminUpdateAuthEventFeedback2(AdminUpdateAuthEventFeedback2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminUpdateAuthEventFeedback2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminUpdateAuthEventFeedback2Request` | `src/AmazonCognito/Requests/Operations/AdminUpdateAuthEventFeedback2Request.cs` |
| `XAmzTargetAdminUpdateAuthEventFeedback` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminUpdateAuthEventFeedback.cs` |
| `AdminUpdateAuthEventFeedback2Error` | `src/AmazonCognito/Errors/AdminUpdateAuthEventFeedback2Error.cs` |

### AdminUpdateDeviceStatus2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminUpdateDeviceStatus2(AdminUpdateDeviceStatus2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminUpdateDeviceStatus2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminUpdateDeviceStatus2Request` | `src/AmazonCognito/Requests/Operations/AdminUpdateDeviceStatus2Request.cs` |
| `XAmzTargetAdminUpdateDeviceStatus` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminUpdateDeviceStatus.cs` |
| `AdminUpdateDeviceStatus2Error` | `src/AmazonCognito/Errors/AdminUpdateDeviceStatus2Error.cs` |

### AdminUpdateUserAttributes2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminUpdateUserAttributes2(AdminUpdateUserAttributes2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminUpdateUserAttributes2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminUpdateUserAttributes2Request` | `src/AmazonCognito/Requests/Operations/AdminUpdateUserAttributes2Request.cs` |
| `XAmzTargetAdminUpdateUserAttributes` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminUpdateUserAttributes.cs` |
| `AdminUpdateUserAttributes2Error` | `src/AmazonCognito/Errors/AdminUpdateUserAttributes2Error.cs` |

### AdminUserGlobalSignOut2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminUserGlobalSignOut2(AdminUserGlobalSignOut2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminUserGlobalSignOut2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminUserGlobalSignOut2Request` | `src/AmazonCognito/Requests/Operations/AdminUserGlobalSignOut2Request.cs` |
| `XAmzTargetAdminUserGlobalSignOut` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminUserGlobalSignOut.cs` |
| `AdminUserGlobalSignOut2Error` | `src/AmazonCognito/Errors/AdminUserGlobalSignOut2Error.cs` |

### BulkPublish

- **Server group**: `DefaultAmazonCognitoIdentityProviderDatasetsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `BulkPublish(BulkPublishRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdentityPoolId`
- **Returns**: `BulkPublishResponse`
- **Error**: `ApiException<BulkPublishError>` — **Case A (typed)**
- **Error accessors**: `TryGetAlreadyStreamedException([NotNullWhen(true)] out AlreadyStreamedException? value)` [400] · `TryGetCognitoSyncNotAuthorizedException([NotNullWhen(true)] out CognitoSyncNotAuthorizedException? value)` [403] · `TryGetCognitoSyncResourceNotFoundException([NotNullWhen(true)] out CognitoSyncResourceNotFoundException? value)` [404] · `TryGetCognitoSyncInternalErrorException([NotNullWhen(true)] out CognitoSyncInternalErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BulkPublishRequest` | `src/AmazonCognito/Requests/Operations/BulkPublishRequest.cs` |
| `BulkPublishResponse` | `src/AmazonCognito/Models/BulkPublishResponse.cs` |
| `BulkPublishError` | `src/AmazonCognito/Errors/BulkPublishError.cs` |
| `AlreadyStreamedException` | `src/AmazonCognito/Models/AlreadyStreamedException.cs` |
| `CognitoSyncNotAuthorizedException` | `src/AmazonCognito/Models/CognitoSyncNotAuthorizedException.cs` |
| `CognitoSyncResourceNotFoundException` | `src/AmazonCognito/Models/CognitoSyncResourceNotFoundException.cs` |
| `CognitoSyncInternalErrorException` | `src/AmazonCognito/Models/CognitoSyncInternalErrorException.cs` |

### ChangePassword2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ChangePassword2(ChangePassword2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ChangePassword2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ChangePassword2Request` | `src/AmazonCognito/Requests/Operations/ChangePassword2Request.cs` |
| `XAmzTargetChangePassword` | `src/AmazonCognito/Models/Enums/XAmzTargetChangePassword.cs` |
| `ChangePassword2Error` | `src/AmazonCognito/Errors/ChangePassword2Error.cs` |

### CompleteWebAuthnRegistration

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CompleteWebAuthnRegistration(CompleteWebAuthnRegistrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CompleteWebAuthnRegistrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompleteWebAuthnRegistrationOperationRequest` | `src/AmazonCognito/Requests/Operations/CompleteWebAuthnRegistrationOperationRequest.cs` |
| `XAmzTargetCompleteWebAuthnRegistration` | `src/AmazonCognito/Models/Enums/XAmzTargetCompleteWebAuthnRegistration.cs` |
| `CompleteWebAuthnRegistrationError` | `src/AmazonCognito/Errors/CompleteWebAuthnRegistrationError.cs` |

### ConfirmDevice2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ConfirmDevice2(ConfirmDevice2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ConfirmDevice2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfirmDevice2Request` | `src/AmazonCognito/Requests/Operations/ConfirmDevice2Request.cs` |
| `XAmzTargetConfirmDevice` | `src/AmazonCognito/Models/Enums/XAmzTargetConfirmDevice.cs` |
| `ConfirmDevice2Error` | `src/AmazonCognito/Errors/ConfirmDevice2Error.cs` |

### ConfirmForgotPassword2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ConfirmForgotPassword2(ConfirmForgotPassword2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ConfirmForgotPassword2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfirmForgotPassword2Request` | `src/AmazonCognito/Requests/Operations/ConfirmForgotPassword2Request.cs` |
| `XAmzTargetConfirmForgotPassword` | `src/AmazonCognito/Models/Enums/XAmzTargetConfirmForgotPassword.cs` |
| `ConfirmForgotPassword2Error` | `src/AmazonCognito/Errors/ConfirmForgotPassword2Error.cs` |

### ConfirmSignUp2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ConfirmSignUp2(ConfirmSignUp2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ConfirmSignUp2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfirmSignUp2Request` | `src/AmazonCognito/Requests/Operations/ConfirmSignUp2Request.cs` |
| `XAmzTargetConfirmSignUp` | `src/AmazonCognito/Models/Enums/XAmzTargetConfirmSignUp.cs` |
| `ConfirmSignUp2Error` | `src/AmazonCognito/Errors/ConfirmSignUp2Error.cs` |

### DeleteWebAuthnCredential

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteWebAuthnCredential(DeleteWebAuthnCredentialOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteWebAuthnCredentialError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteWebAuthnCredentialOperationRequest` | `src/AmazonCognito/Requests/Operations/DeleteWebAuthnCredentialOperationRequest.cs` |
| `XAmzTargetDeleteWebAuthnCredential` | `src/AmazonCognito/Models/Enums/XAmzTargetDeleteWebAuthnCredential.cs` |
| `DeleteWebAuthnCredentialError` | `src/AmazonCognito/Errors/DeleteWebAuthnCredentialError.cs` |

### DescribeIdentityPoolUsage

- **Server group**: `DefaultAmazonCognitoIdentityProviderDatasetsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeIdentityPoolUsage(DescribeIdentityPoolUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdentityPoolId`
- **Returns**: `DescribeIdentityPoolUsageResponse`
- **Error**: `ApiException<DescribeIdentityPoolUsageError>` — **Case A (typed)**
- **Error accessors**: `TryGetCognitoSyncInvalidParameterException([NotNullWhen(true)] out CognitoSyncInvalidParameterException? value)` [400] · `TryGetCognitoSyncNotAuthorizedException([NotNullWhen(true)] out CognitoSyncNotAuthorizedException? value)` [403] · `TryGetCognitoSyncResourceNotFoundException([NotNullWhen(true)] out CognitoSyncResourceNotFoundException? value)` [404] · `TryGetCognitoSyncTooManyRequestsException([NotNullWhen(true)] out CognitoSyncTooManyRequestsException? value)` [429] · `TryGetCognitoSyncInternalErrorException([NotNullWhen(true)] out CognitoSyncInternalErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeIdentityPoolUsageRequest` | `src/AmazonCognito/Requests/Operations/DescribeIdentityPoolUsageRequest.cs` |
| `DescribeIdentityPoolUsageResponse` | `src/AmazonCognito/Models/DescribeIdentityPoolUsageResponse.cs` |
| `DescribeIdentityPoolUsageError` | `src/AmazonCognito/Errors/DescribeIdentityPoolUsageError.cs` |
| `CognitoSyncInvalidParameterException` | `src/AmazonCognito/Models/CognitoSyncInvalidParameterException.cs` |
| `CognitoSyncNotAuthorizedException` | `src/AmazonCognito/Models/CognitoSyncNotAuthorizedException.cs` |
| `CognitoSyncResourceNotFoundException` | `src/AmazonCognito/Models/CognitoSyncResourceNotFoundException.cs` |
| `CognitoSyncTooManyRequestsException` | `src/AmazonCognito/Models/CognitoSyncTooManyRequestsException.cs` |
| `CognitoSyncInternalErrorException` | `src/AmazonCognito/Models/CognitoSyncInternalErrorException.cs` |

### DescribeIdentityUsage

- **Server group**: `DefaultAmazonCognitoIdentityProviderDatasetsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeIdentityUsage(DescribeIdentityUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdentityPoolId`, `IdentityId`
- **Returns**: `DescribeIdentityUsageResponse`
- **Error**: `ApiException<DescribeIdentityUsageError>` — **Case A (typed)**
- **Error accessors**: `TryGetCognitoSyncInvalidParameterException([NotNullWhen(true)] out CognitoSyncInvalidParameterException? value)` [400] · `TryGetCognitoSyncNotAuthorizedException([NotNullWhen(true)] out CognitoSyncNotAuthorizedException? value)` [403] · `TryGetCognitoSyncResourceNotFoundException([NotNullWhen(true)] out CognitoSyncResourceNotFoundException? value)` [404] · `TryGetCognitoSyncTooManyRequestsException([NotNullWhen(true)] out CognitoSyncTooManyRequestsException? value)` [429] · `TryGetCognitoSyncInternalErrorException([NotNullWhen(true)] out CognitoSyncInternalErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeIdentityUsageRequest` | `src/AmazonCognito/Requests/Operations/DescribeIdentityUsageRequest.cs` |
| `DescribeIdentityUsageResponse` | `src/AmazonCognito/Models/DescribeIdentityUsageResponse.cs` |
| `DescribeIdentityUsageError` | `src/AmazonCognito/Errors/DescribeIdentityUsageError.cs` |
| `CognitoSyncInvalidParameterException` | `src/AmazonCognito/Models/CognitoSyncInvalidParameterException.cs` |
| `CognitoSyncNotAuthorizedException` | `src/AmazonCognito/Models/CognitoSyncNotAuthorizedException.cs` |
| `CognitoSyncResourceNotFoundException` | `src/AmazonCognito/Models/CognitoSyncResourceNotFoundException.cs` |
| `CognitoSyncTooManyRequestsException` | `src/AmazonCognito/Models/CognitoSyncTooManyRequestsException.cs` |
| `CognitoSyncInternalErrorException` | `src/AmazonCognito/Models/CognitoSyncInternalErrorException.cs` |

### ForgetDevice2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ForgetDevice2(ForgetDevice2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ForgetDevice2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ForgetDevice2Request` | `src/AmazonCognito/Requests/Operations/ForgetDevice2Request.cs` |
| `XAmzTargetForgetDevice` | `src/AmazonCognito/Models/Enums/XAmzTargetForgetDevice.cs` |
| `ForgetDevice2Error` | `src/AmazonCognito/Errors/ForgetDevice2Error.cs` |

### ForgotPassword2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ForgotPassword2(ForgotPassword2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ForgotPassword2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ForgotPassword2Request` | `src/AmazonCognito/Requests/Operations/ForgotPassword2Request.cs` |
| `XAmzTargetForgotPassword` | `src/AmazonCognito/Models/Enums/XAmzTargetForgotPassword.cs` |
| `ForgotPassword2Error` | `src/AmazonCognito/Errors/ForgotPassword2Error.cs` |

### GetBulkPublishDetails

- **Server group**: `DefaultAmazonCognitoIdentityProviderDatasetsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetBulkPublishDetails(GetBulkPublishDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdentityPoolId`
- **Returns**: `GetBulkPublishDetailsResponse`
- **Error**: `ApiException<GetBulkPublishDetailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetCognitoSyncInvalidParameterException([NotNullWhen(true)] out CognitoSyncInvalidParameterException? value)` [400] · `TryGetCognitoSyncNotAuthorizedException([NotNullWhen(true)] out CognitoSyncNotAuthorizedException? value)` [403] · `TryGetCognitoSyncResourceNotFoundException([NotNullWhen(true)] out CognitoSyncResourceNotFoundException? value)` [404] · `TryGetCognitoSyncInternalErrorException([NotNullWhen(true)] out CognitoSyncInternalErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBulkPublishDetailsRequest` | `src/AmazonCognito/Requests/Operations/GetBulkPublishDetailsRequest.cs` |
| `GetBulkPublishDetailsResponse` | `src/AmazonCognito/Models/GetBulkPublishDetailsResponse.cs` |
| `GetBulkPublishDetailsError` | `src/AmazonCognito/Errors/GetBulkPublishDetailsError.cs` |
| `CognitoSyncInvalidParameterException` | `src/AmazonCognito/Models/CognitoSyncInvalidParameterException.cs` |
| `CognitoSyncNotAuthorizedException` | `src/AmazonCognito/Models/CognitoSyncNotAuthorizedException.cs` |
| `CognitoSyncResourceNotFoundException` | `src/AmazonCognito/Models/CognitoSyncResourceNotFoundException.cs` |
| `CognitoSyncInternalErrorException` | `src/AmazonCognito/Models/CognitoSyncInternalErrorException.cs` |

### GetClientToken

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetClientToken(GetClientTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetClientTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetClientTokenOperationRequest` | `src/AmazonCognito/Requests/Operations/GetClientTokenOperationRequest.cs` |
| `XAmzTargetGetClientToken` | `src/AmazonCognito/Models/Enums/XAmzTargetGetClientToken.cs` |
| `GetClientTokenError` | `src/AmazonCognito/Errors/GetClientTokenError.cs` |

### GetCognitoEvents

- **Server group**: `DefaultAmazonCognitoIdentityProviderDatasetsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetCognitoEvents(GetCognitoEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdentityPoolId`
- **Returns**: `GetCognitoEventsResponse`
- **Error**: `ApiException<GetCognitoEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetCognitoSyncInvalidParameterException([NotNullWhen(true)] out CognitoSyncInvalidParameterException? value)` [400] · `TryGetCognitoSyncNotAuthorizedException([NotNullWhen(true)] out CognitoSyncNotAuthorizedException? value)` [403] · `TryGetCognitoSyncResourceNotFoundException([NotNullWhen(true)] out CognitoSyncResourceNotFoundException? value)` [404] · `TryGetCognitoSyncTooManyRequestsException([NotNullWhen(true)] out CognitoSyncTooManyRequestsException? value)` [429] · `TryGetCognitoSyncInternalErrorException([NotNullWhen(true)] out CognitoSyncInternalErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCognitoEventsRequest` | `src/AmazonCognito/Requests/Operations/GetCognitoEventsRequest.cs` |
| `GetCognitoEventsResponse` | `src/AmazonCognito/Models/GetCognitoEventsResponse.cs` |
| `GetCognitoEventsError` | `src/AmazonCognito/Errors/GetCognitoEventsError.cs` |
| `CognitoSyncInvalidParameterException` | `src/AmazonCognito/Models/CognitoSyncInvalidParameterException.cs` |
| `CognitoSyncNotAuthorizedException` | `src/AmazonCognito/Models/CognitoSyncNotAuthorizedException.cs` |
| `CognitoSyncResourceNotFoundException` | `src/AmazonCognito/Models/CognitoSyncResourceNotFoundException.cs` |
| `CognitoSyncTooManyRequestsException` | `src/AmazonCognito/Models/CognitoSyncTooManyRequestsException.cs` |
| `CognitoSyncInternalErrorException` | `src/AmazonCognito/Models/CognitoSyncInternalErrorException.cs` |

### GetIdentityPoolConfiguration

- **Server group**: `DefaultAmazonCognitoIdentityProviderDatasetsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetIdentityPoolConfiguration(GetIdentityPoolConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdentityPoolId`
- **Returns**: `GetIdentityPoolConfigurationResponse`
- **Error**: `ApiException<GetIdentityPoolConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetCognitoSyncInvalidParameterException([NotNullWhen(true)] out CognitoSyncInvalidParameterException? value)` [400] · `TryGetCognitoSyncNotAuthorizedException([NotNullWhen(true)] out CognitoSyncNotAuthorizedException? value)` [403] · `TryGetCognitoSyncResourceNotFoundException([NotNullWhen(true)] out CognitoSyncResourceNotFoundException? value)` [404] · `TryGetCognitoSyncTooManyRequestsException([NotNullWhen(true)] out CognitoSyncTooManyRequestsException? value)` [429] · `TryGetCognitoSyncInternalErrorException([NotNullWhen(true)] out CognitoSyncInternalErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIdentityPoolConfigurationRequest` | `src/AmazonCognito/Requests/Operations/GetIdentityPoolConfigurationRequest.cs` |
| `GetIdentityPoolConfigurationResponse` | `src/AmazonCognito/Models/GetIdentityPoolConfigurationResponse.cs` |
| `GetIdentityPoolConfigurationError` | `src/AmazonCognito/Errors/GetIdentityPoolConfigurationError.cs` |
| `CognitoSyncInvalidParameterException` | `src/AmazonCognito/Models/CognitoSyncInvalidParameterException.cs` |
| `CognitoSyncNotAuthorizedException` | `src/AmazonCognito/Models/CognitoSyncNotAuthorizedException.cs` |
| `CognitoSyncResourceNotFoundException` | `src/AmazonCognito/Models/CognitoSyncResourceNotFoundException.cs` |
| `CognitoSyncTooManyRequestsException` | `src/AmazonCognito/Models/CognitoSyncTooManyRequestsException.cs` |
| `CognitoSyncInternalErrorException` | `src/AmazonCognito/Models/CognitoSyncInternalErrorException.cs` |

### GetProvisionedLimit

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetProvisionedLimit(GetProvisionedLimitOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetProvisionedLimitError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetProvisionedLimitOperationRequest` | `src/AmazonCognito/Requests/Operations/GetProvisionedLimitOperationRequest.cs` |
| `XAmzTargetGetProvisionedLimit` | `src/AmazonCognito/Models/Enums/XAmzTargetGetProvisionedLimit.cs` |
| `GetProvisionedLimitError` | `src/AmazonCognito/Errors/GetProvisionedLimitError.cs` |

### GetTokensFromRefreshToken

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetTokensFromRefreshToken(GetTokensFromRefreshTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetTokensFromRefreshTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTokensFromRefreshTokenOperationRequest` | `src/AmazonCognito/Requests/Operations/GetTokensFromRefreshTokenOperationRequest.cs` |
| `XAmzTargetGetTokensFromRefreshToken` | `src/AmazonCognito/Models/Enums/XAmzTargetGetTokensFromRefreshToken.cs` |
| `GetTokensFromRefreshTokenError` | `src/AmazonCognito/Errors/GetTokensFromRefreshTokenError.cs` |

### GetUserAuthFactors

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetUserAuthFactors(GetUserAuthFactorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetUserAuthFactorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetUserAuthFactorsOperationRequest` | `src/AmazonCognito/Requests/Operations/GetUserAuthFactorsOperationRequest.cs` |
| `XAmzTargetGetUserAuthFactors` | `src/AmazonCognito/Models/Enums/XAmzTargetGetUserAuthFactors.cs` |
| `GetUserAuthFactorsError` | `src/AmazonCognito/Errors/GetUserAuthFactorsError.cs` |

### GetUserPoolClientSessionConfiguration

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetUserPoolClientSessionConfiguration(GetUserPoolClientSessionConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetUserPoolClientSessionConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetUserPoolClientSessionConfigurationOperationRequest` | `src/AmazonCognito/Requests/Operations/GetUserPoolClientSessionConfigurationOperationRequest.cs` |
| `XAmzTargetGetUserPoolClientSessionConfiguration` | `src/AmazonCognito/Models/Enums/XAmzTargetGetUserPoolClientSessionConfiguration.cs` |
| `GetUserPoolClientSessionConfigurationError` | `src/AmazonCognito/Errors/GetUserPoolClientSessionConfigurationError.cs` |

### GetUserPoolSessionConfiguration

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetUserPoolSessionConfiguration(GetUserPoolSessionConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetUserPoolSessionConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetUserPoolSessionConfigurationOperationRequest` | `src/AmazonCognito/Requests/Operations/GetUserPoolSessionConfigurationOperationRequest.cs` |
| `XAmzTargetGetUserPoolSessionConfiguration` | `src/AmazonCognito/Models/Enums/XAmzTargetGetUserPoolSessionConfiguration.cs` |
| `GetUserPoolSessionConfigurationError` | `src/AmazonCognito/Errors/GetUserPoolSessionConfigurationError.cs` |

### GlobalSignOut2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GlobalSignOut2(GlobalSignOut2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GlobalSignOut2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GlobalSignOut2Request` | `src/AmazonCognito/Requests/Operations/GlobalSignOut2Request.cs` |
| `XAmzTargetGlobalSignOut` | `src/AmazonCognito/Models/Enums/XAmzTargetGlobalSignOut.cs` |
| `GlobalSignOut2Error` | `src/AmazonCognito/Errors/GlobalSignOut2Error.cs` |

### InitiateAuth2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `InitiateAuth2(InitiateAuth2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<InitiateAuth2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InitiateAuth2Request` | `src/AmazonCognito/Requests/Operations/InitiateAuth2Request.cs` |
| `XAmzTargetInitiateAuth` | `src/AmazonCognito/Models/Enums/XAmzTargetInitiateAuth.cs` |
| `InitiateAuth2Error` | `src/AmazonCognito/Errors/InitiateAuth2Error.cs` |

### ListIdentityPoolUsage

- **Server group**: `DefaultAmazonCognitoIdentityProviderDatasetsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListIdentityPoolUsage(ListIdentityPoolUsageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListIdentityPoolUsageResponse`
- **Error**: `ApiException<ListIdentityPoolUsageError>` — **Case A (typed)**
- **Error accessors**: `TryGetCognitoSyncInvalidParameterException([NotNullWhen(true)] out CognitoSyncInvalidParameterException? value)` [400] · `TryGetCognitoSyncNotAuthorizedException([NotNullWhen(true)] out CognitoSyncNotAuthorizedException? value)` [403] · `TryGetCognitoSyncTooManyRequestsException([NotNullWhen(true)] out CognitoSyncTooManyRequestsException? value)` [429] · `TryGetCognitoSyncInternalErrorException([NotNullWhen(true)] out CognitoSyncInternalErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIdentityPoolUsageRequest` | `src/AmazonCognito/Requests/Operations/ListIdentityPoolUsageRequest.cs` |
| `ListIdentityPoolUsageResponse` | `src/AmazonCognito/Models/ListIdentityPoolUsageResponse.cs` |
| `ListIdentityPoolUsageError` | `src/AmazonCognito/Errors/ListIdentityPoolUsageError.cs` |
| `CognitoSyncInvalidParameterException` | `src/AmazonCognito/Models/CognitoSyncInvalidParameterException.cs` |
| `CognitoSyncNotAuthorizedException` | `src/AmazonCognito/Models/CognitoSyncNotAuthorizedException.cs` |
| `CognitoSyncTooManyRequestsException` | `src/AmazonCognito/Models/CognitoSyncTooManyRequestsException.cs` |
| `CognitoSyncInternalErrorException` | `src/AmazonCognito/Models/CognitoSyncInternalErrorException.cs` |

### ListRecords

- **Server group**: `DefaultAmazonCognitoIdentityProviderDatasetsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListRecords(ListRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdentityPoolId`, `IdentityId`, `DatasetName`
- **Query params (wire ← C#)**: `lastSyncCount` ← `LastSyncCount`, `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `syncSessionToken` ← `SyncSessionToken`
- **Returns**: `ListRecordsResponse`
- **Error**: `ApiException<ListRecordsError>` — **Case A (typed)**
- **Error accessors**: `TryGetCognitoSyncInvalidParameterException([NotNullWhen(true)] out CognitoSyncInvalidParameterException? value)` [400] · `TryGetCognitoSyncNotAuthorizedException([NotNullWhen(true)] out CognitoSyncNotAuthorizedException? value)` [403] · `TryGetCognitoSyncTooManyRequestsException([NotNullWhen(true)] out CognitoSyncTooManyRequestsException? value)` [429] · `TryGetCognitoSyncInternalErrorException([NotNullWhen(true)] out CognitoSyncInternalErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRecordsRequest` | `src/AmazonCognito/Requests/Operations/ListRecordsRequest.cs` |
| `ListRecordsResponse` | `src/AmazonCognito/Models/ListRecordsResponse.cs` |
| `ListRecordsError` | `src/AmazonCognito/Errors/ListRecordsError.cs` |
| `CognitoSyncInvalidParameterException` | `src/AmazonCognito/Models/CognitoSyncInvalidParameterException.cs` |
| `CognitoSyncNotAuthorizedException` | `src/AmazonCognito/Models/CognitoSyncNotAuthorizedException.cs` |
| `CognitoSyncTooManyRequestsException` | `src/AmazonCognito/Models/CognitoSyncTooManyRequestsException.cs` |
| `CognitoSyncInternalErrorException` | `src/AmazonCognito/Models/CognitoSyncInternalErrorException.cs` |

### ListUserSessions

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListUserSessions(ListUserSessionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListUserSessionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListUserSessionsOperationRequest` | `src/AmazonCognito/Requests/Operations/ListUserSessionsOperationRequest.cs` |
| `XAmzTargetListUserSessions` | `src/AmazonCognito/Models/Enums/XAmzTargetListUserSessions.cs` |
| `ListUserSessionsError` | `src/AmazonCognito/Errors/ListUserSessionsError.cs` |

### ListWebAuthnCredentials

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListWebAuthnCredentials(ListWebAuthnCredentialsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListWebAuthnCredentialsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWebAuthnCredentialsOperationRequest` | `src/AmazonCognito/Requests/Operations/ListWebAuthnCredentialsOperationRequest.cs` |
| `XAmzTargetListWebAuthnCredentials` | `src/AmazonCognito/Models/Enums/XAmzTargetListWebAuthnCredentials.cs` |
| `ListWebAuthnCredentialsError` | `src/AmazonCognito/Errors/ListWebAuthnCredentialsError.cs` |

### LookupDeveloperIdentity2

- **Auth**: `options.Sigv4`
- **Signature**: `LookupDeveloperIdentity2(LookupDeveloperIdentity2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<LookupDeveloperIdentity2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `LookupDeveloperIdentity2Request` | `src/AmazonCognito/Requests/Operations/LookupDeveloperIdentity2Request.cs` |
| `XAmzTargetLookupDeveloperIdentity` | `src/AmazonCognito/Models/Enums/XAmzTargetLookupDeveloperIdentity.cs` |
| `LookupDeveloperIdentity2Error` | `src/AmazonCognito/Errors/LookupDeveloperIdentity2Error.cs` |

### MergeDeveloperIdentities2

- **Auth**: `options.Sigv4`
- **Signature**: `MergeDeveloperIdentities2(MergeDeveloperIdentities2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<MergeDeveloperIdentities2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MergeDeveloperIdentities2Request` | `src/AmazonCognito/Requests/Operations/MergeDeveloperIdentities2Request.cs` |
| `XAmzTargetMergeDeveloperIdentities` | `src/AmazonCognito/Models/Enums/XAmzTargetMergeDeveloperIdentities.cs` |
| `MergeDeveloperIdentities2Error` | `src/AmazonCognito/Errors/MergeDeveloperIdentities2Error.cs` |

### RegisterDevice

- **Server group**: `DefaultAmazonCognitoIdentityProviderDatasetsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `RegisterDevice(RegisterDeviceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdentityPoolId`, `IdentityId`
- **Returns**: `RegisterDeviceResponse`
- **Error**: `ApiException<RegisterDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidConfigurationException([NotNullWhen(true)] out InvalidConfigurationException? value)` [400] · `TryGetCognitoSyncNotAuthorizedException([NotNullWhen(true)] out CognitoSyncNotAuthorizedException? value)` [403] · `TryGetCognitoSyncResourceNotFoundException([NotNullWhen(true)] out CognitoSyncResourceNotFoundException? value)` [404] · `TryGetCognitoSyncTooManyRequestsException([NotNullWhen(true)] out CognitoSyncTooManyRequestsException? value)` [429] · `TryGetCognitoSyncInternalErrorException([NotNullWhen(true)] out CognitoSyncInternalErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterDeviceRequest` | `src/AmazonCognito/Requests/Operations/RegisterDeviceRequest.cs` |
| `IdentitypoolsIdentityDeviceRequest` | `src/AmazonCognito/Models/IdentitypoolsIdentityDeviceRequest.cs` |
| `RegisterDeviceResponse` | `src/AmazonCognito/Models/RegisterDeviceResponse.cs` |
| `RegisterDeviceError` | `src/AmazonCognito/Errors/RegisterDeviceError.cs` |
| `InvalidConfigurationException` | `src/AmazonCognito/Models/InvalidConfigurationException.cs` |
| `CognitoSyncNotAuthorizedException` | `src/AmazonCognito/Models/CognitoSyncNotAuthorizedException.cs` |
| `CognitoSyncResourceNotFoundException` | `src/AmazonCognito/Models/CognitoSyncResourceNotFoundException.cs` |
| `CognitoSyncTooManyRequestsException` | `src/AmazonCognito/Models/CognitoSyncTooManyRequestsException.cs` |
| `CognitoSyncInternalErrorException` | `src/AmazonCognito/Models/CognitoSyncInternalErrorException.cs` |

### ResendConfirmationCode2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ResendConfirmationCode2(ResendConfirmationCode2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ResendConfirmationCode2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResendConfirmationCode2Request` | `src/AmazonCognito/Requests/Operations/ResendConfirmationCode2Request.cs` |
| `XAmzTargetResendConfirmationCode` | `src/AmazonCognito/Models/Enums/XAmzTargetResendConfirmationCode.cs` |
| `ResendConfirmationCode2Error` | `src/AmazonCognito/Errors/ResendConfirmationCode2Error.cs` |

### RespondToAuthChallenge2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `RespondToAuthChallenge2(RespondToAuthChallenge2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RespondToAuthChallenge2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RespondToAuthChallenge2Request` | `src/AmazonCognito/Requests/Operations/RespondToAuthChallenge2Request.cs` |
| `XAmzTargetRespondToAuthChallenge` | `src/AmazonCognito/Models/Enums/XAmzTargetRespondToAuthChallenge.cs` |
| `RespondToAuthChallenge2Error` | `src/AmazonCognito/Errors/RespondToAuthChallenge2Error.cs` |

### RevokeUserSession

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `RevokeUserSession(RevokeUserSessionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RevokeUserSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RevokeUserSessionOperationRequest` | `src/AmazonCognito/Requests/Operations/RevokeUserSessionOperationRequest.cs` |
| `XAmzTargetRevokeUserSession` | `src/AmazonCognito/Models/Enums/XAmzTargetRevokeUserSession.cs` |
| `RevokeUserSessionError` | `src/AmazonCognito/Errors/RevokeUserSessionError.cs` |

### SetCognitoEvents

- **Server group**: `DefaultAmazonCognitoIdentityProviderDatasetsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `SetCognitoEvents(SetCognitoEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdentityPoolId`
- **Returns**: `string`
- **Error**: `ApiException<SetCognitoEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetCognitoSyncInvalidParameterException([NotNullWhen(true)] out CognitoSyncInvalidParameterException? value)` [400] · `TryGetCognitoSyncNotAuthorizedException([NotNullWhen(true)] out CognitoSyncNotAuthorizedException? value)` [403] · `TryGetCognitoSyncResourceNotFoundException([NotNullWhen(true)] out CognitoSyncResourceNotFoundException? value)` [404] · `TryGetCognitoSyncTooManyRequestsException([NotNullWhen(true)] out CognitoSyncTooManyRequestsException? value)` [429] · `TryGetCognitoSyncInternalErrorException([NotNullWhen(true)] out CognitoSyncInternalErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetCognitoEventsRequest` | `src/AmazonCognito/Requests/Operations/SetCognitoEventsRequest.cs` |
| `IdentitypoolsEventsRequest` | `src/AmazonCognito/Models/IdentitypoolsEventsRequest.cs` |
| `SetCognitoEventsError` | `src/AmazonCognito/Errors/SetCognitoEventsError.cs` |
| `CognitoSyncInvalidParameterException` | `src/AmazonCognito/Models/CognitoSyncInvalidParameterException.cs` |
| `CognitoSyncNotAuthorizedException` | `src/AmazonCognito/Models/CognitoSyncNotAuthorizedException.cs` |
| `CognitoSyncResourceNotFoundException` | `src/AmazonCognito/Models/CognitoSyncResourceNotFoundException.cs` |
| `CognitoSyncTooManyRequestsException` | `src/AmazonCognito/Models/CognitoSyncTooManyRequestsException.cs` |
| `CognitoSyncInternalErrorException` | `src/AmazonCognito/Models/CognitoSyncInternalErrorException.cs` |

### SetIdentityPoolConfiguration

- **Server group**: `DefaultAmazonCognitoIdentityProviderDatasetsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `SetIdentityPoolConfiguration(SetIdentityPoolConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdentityPoolId`
- **Returns**: `SetIdentityPoolConfigurationResponse`
- **Error**: `ApiException<SetIdentityPoolConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetCognitoSyncConcurrentModificationException([NotNullWhen(true)] out CognitoSyncConcurrentModificationException? value)` [400] · `TryGetCognitoSyncNotAuthorizedException([NotNullWhen(true)] out CognitoSyncNotAuthorizedException? value)` [403] · `TryGetCognitoSyncResourceNotFoundException([NotNullWhen(true)] out CognitoSyncResourceNotFoundException? value)` [404] · `TryGetCognitoSyncTooManyRequestsException([NotNullWhen(true)] out CognitoSyncTooManyRequestsException? value)` [429] · `TryGetCognitoSyncInternalErrorException([NotNullWhen(true)] out CognitoSyncInternalErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetIdentityPoolConfigurationRequest` | `src/AmazonCognito/Requests/Operations/SetIdentityPoolConfigurationRequest.cs` |
| `IdentitypoolsConfigurationRequest` | `src/AmazonCognito/Models/IdentitypoolsConfigurationRequest.cs` |
| `SetIdentityPoolConfigurationResponse` | `src/AmazonCognito/Models/SetIdentityPoolConfigurationResponse.cs` |
| `SetIdentityPoolConfigurationError` | `src/AmazonCognito/Errors/SetIdentityPoolConfigurationError.cs` |
| `CognitoSyncConcurrentModificationException` | `src/AmazonCognito/Models/CognitoSyncConcurrentModificationException.cs` |
| `CognitoSyncNotAuthorizedException` | `src/AmazonCognito/Models/CognitoSyncNotAuthorizedException.cs` |
| `CognitoSyncResourceNotFoundException` | `src/AmazonCognito/Models/CognitoSyncResourceNotFoundException.cs` |
| `CognitoSyncTooManyRequestsException` | `src/AmazonCognito/Models/CognitoSyncTooManyRequestsException.cs` |
| `CognitoSyncInternalErrorException` | `src/AmazonCognito/Models/CognitoSyncInternalErrorException.cs` |

### SetUserPoolClientSessionConfiguration

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `SetUserPoolClientSessionConfiguration(SetUserPoolClientSessionConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SetUserPoolClientSessionConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetUserPoolClientSessionConfigurationOperationRequest` | `src/AmazonCognito/Requests/Operations/SetUserPoolClientSessionConfigurationOperationRequest.cs` |
| `XAmzTargetSetUserPoolClientSessionConfiguration` | `src/AmazonCognito/Models/Enums/XAmzTargetSetUserPoolClientSessionConfiguration.cs` |
| `SetUserPoolClientSessionConfigurationError` | `src/AmazonCognito/Errors/SetUserPoolClientSessionConfigurationError.cs` |

### SetUserPoolSessionConfiguration

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `SetUserPoolSessionConfiguration(SetUserPoolSessionConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SetUserPoolSessionConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetUserPoolSessionConfigurationOperationRequest` | `src/AmazonCognito/Requests/Operations/SetUserPoolSessionConfigurationOperationRequest.cs` |
| `XAmzTargetSetUserPoolSessionConfiguration` | `src/AmazonCognito/Models/Enums/XAmzTargetSetUserPoolSessionConfiguration.cs` |
| `SetUserPoolSessionConfigurationError` | `src/AmazonCognito/Errors/SetUserPoolSessionConfigurationError.cs` |

### SignUp2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `SignUp2(SignUp2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SignUp2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SignUp2Request` | `src/AmazonCognito/Requests/Operations/SignUp2Request.cs` |
| `XAmzTargetSignUp` | `src/AmazonCognito/Models/Enums/XAmzTargetSignUp.cs` |
| `SignUp2Error` | `src/AmazonCognito/Errors/SignUp2Error.cs` |

### StartWebAuthnRegistration

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `StartWebAuthnRegistration(StartWebAuthnRegistrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StartWebAuthnRegistrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartWebAuthnRegistrationOperationRequest` | `src/AmazonCognito/Requests/Operations/StartWebAuthnRegistrationOperationRequest.cs` |
| `XAmzTargetStartWebAuthnRegistration` | `src/AmazonCognito/Models/Enums/XAmzTargetStartWebAuthnRegistration.cs` |
| `StartWebAuthnRegistrationError` | `src/AmazonCognito/Errors/StartWebAuthnRegistrationError.cs` |

### SubscribeToDataset

- **Server group**: `DefaultAmazonCognitoIdentityProviderDatasetsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `SubscribeToDataset(SubscribeToDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdentityPoolId`, `IdentityId`, `DatasetName`, `DeviceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<SubscribeToDatasetError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidConfigurationException([NotNullWhen(true)] out InvalidConfigurationException? value)` [400] · `TryGetCognitoSyncNotAuthorizedException([NotNullWhen(true)] out CognitoSyncNotAuthorizedException? value)` [403] · `TryGetCognitoSyncResourceNotFoundException([NotNullWhen(true)] out CognitoSyncResourceNotFoundException? value)` [404] · `TryGetCognitoSyncTooManyRequestsException([NotNullWhen(true)] out CognitoSyncTooManyRequestsException? value)` [429] · `TryGetCognitoSyncInternalErrorException([NotNullWhen(true)] out CognitoSyncInternalErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SubscribeToDatasetRequest` | `src/AmazonCognito/Requests/Operations/SubscribeToDatasetRequest.cs` |
| `SubscribeToDatasetError` | `src/AmazonCognito/Errors/SubscribeToDatasetError.cs` |
| `InvalidConfigurationException` | `src/AmazonCognito/Models/InvalidConfigurationException.cs` |
| `CognitoSyncNotAuthorizedException` | `src/AmazonCognito/Models/CognitoSyncNotAuthorizedException.cs` |
| `CognitoSyncResourceNotFoundException` | `src/AmazonCognito/Models/CognitoSyncResourceNotFoundException.cs` |
| `CognitoSyncTooManyRequestsException` | `src/AmazonCognito/Models/CognitoSyncTooManyRequestsException.cs` |
| `CognitoSyncInternalErrorException` | `src/AmazonCognito/Models/CognitoSyncInternalErrorException.cs` |

### UnlinkDeveloperIdentity2

- **Auth**: `options.Sigv4`
- **Signature**: `UnlinkDeveloperIdentity2(UnlinkDeveloperIdentity2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UnlinkDeveloperIdentity2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UnlinkDeveloperIdentity2Request` | `src/AmazonCognito/Requests/Operations/UnlinkDeveloperIdentity2Request.cs` |
| `XAmzTargetUnlinkDeveloperIdentity` | `src/AmazonCognito/Models/Enums/XAmzTargetUnlinkDeveloperIdentity.cs` |
| `UnlinkDeveloperIdentity2Error` | `src/AmazonCognito/Errors/UnlinkDeveloperIdentity2Error.cs` |

### UnlinkIdentity2

- **Auth**: `options.Sigv4`
- **Signature**: `UnlinkIdentity2(UnlinkIdentity2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UnlinkIdentity2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UnlinkIdentity2Request` | `src/AmazonCognito/Requests/Operations/UnlinkIdentity2Request.cs` |
| `XAmzTargetUnlinkIdentity` | `src/AmazonCognito/Models/Enums/XAmzTargetUnlinkIdentity.cs` |
| `UnlinkIdentity2Error` | `src/AmazonCognito/Errors/UnlinkIdentity2Error.cs` |

### UnsubscribeFromDataset

- **Server group**: `DefaultAmazonCognitoIdentityProviderDatasetsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UnsubscribeFromDataset(UnsubscribeFromDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdentityPoolId`, `IdentityId`, `DatasetName`, `DeviceId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UnsubscribeFromDatasetError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidConfigurationException([NotNullWhen(true)] out InvalidConfigurationException? value)` [400] · `TryGetCognitoSyncNotAuthorizedException([NotNullWhen(true)] out CognitoSyncNotAuthorizedException? value)` [403] · `TryGetCognitoSyncResourceNotFoundException([NotNullWhen(true)] out CognitoSyncResourceNotFoundException? value)` [404] · `TryGetCognitoSyncTooManyRequestsException([NotNullWhen(true)] out CognitoSyncTooManyRequestsException? value)` [429] · `TryGetCognitoSyncInternalErrorException([NotNullWhen(true)] out CognitoSyncInternalErrorException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UnsubscribeFromDatasetRequest` | `src/AmazonCognito/Requests/Operations/UnsubscribeFromDatasetRequest.cs` |
| `UnsubscribeFromDatasetError` | `src/AmazonCognito/Errors/UnsubscribeFromDatasetError.cs` |
| `InvalidConfigurationException` | `src/AmazonCognito/Models/InvalidConfigurationException.cs` |
| `CognitoSyncNotAuthorizedException` | `src/AmazonCognito/Models/CognitoSyncNotAuthorizedException.cs` |
| `CognitoSyncResourceNotFoundException` | `src/AmazonCognito/Models/CognitoSyncResourceNotFoundException.cs` |
| `CognitoSyncTooManyRequestsException` | `src/AmazonCognito/Models/CognitoSyncTooManyRequestsException.cs` |
| `CognitoSyncInternalErrorException` | `src/AmazonCognito/Models/CognitoSyncInternalErrorException.cs` |

### UpdateProvisionedLimit

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateProvisionedLimit(UpdateProvisionedLimitOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateProvisionedLimitError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateProvisionedLimitOperationRequest` | `src/AmazonCognito/Requests/Operations/UpdateProvisionedLimitOperationRequest.cs` |
| `XAmzTargetUpdateProvisionedLimit` | `src/AmazonCognito/Models/Enums/XAmzTargetUpdateProvisionedLimit.cs` |
| `UpdateProvisionedLimitError` | `src/AmazonCognito/Errors/UpdateProvisionedLimitError.cs` |

### VerifySoftwareToken2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `VerifySoftwareToken2(VerifySoftwareToken2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<VerifySoftwareToken2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `VerifySoftwareToken2Request` | `src/AmazonCognito/Requests/Operations/VerifySoftwareToken2Request.cs` |
| `XAmzTargetVerifySoftwareToken` | `src/AmazonCognito/Models/Enums/XAmzTargetVerifySoftwareToken.cs` |
| `VerifySoftwareToken2Error` | `src/AmazonCognito/Errors/VerifySoftwareToken2Error.cs` |

### VerifyUserAttribute2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `VerifyUserAttribute2(VerifyUserAttribute2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<VerifyUserAttribute2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `VerifyUserAttribute2Request` | `src/AmazonCognito/Requests/Operations/VerifyUserAttribute2Request.cs` |
| `XAmzTargetVerifyUserAttribute` | `src/AmazonCognito/Models/Enums/XAmzTargetVerifyUserAttribute.cs` |
| `VerifyUserAttribute2Error` | `src/AmazonCognito/Errors/VerifyUserAttribute2Error.cs` |

