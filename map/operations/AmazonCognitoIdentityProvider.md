<!-- Generated file — do not edit; regenerated with the SDK. -->

# AmazonCognitoIdentityProvider — operations

Accessor: `client.AmazonCognitoIdentityProvider` · Source: `src/AmazonCognito/Api/AmazonCognitoIdentityProvider.cs` · 103 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddCustomAttributes

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AddCustomAttributes(AddCustomAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AddCustomAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddCustomAttributesOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AddCustomAttributesOperationRequest.cs` |
| `XAmzTargetAmazonCognitoIdentityProviderAmazonCognitoIdentityProviderApi` | `src/AmazonCognito/Models/Enums/XAmzTargetAmazonCognitoIdentityProviderAmazonCognitoIdentityProviderApi.cs` |
| `AddCustomAttributesError` | `src/AmazonCognito/Errors/AddCustomAttributesError.cs` |

### AdminAddUserToGroup

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminAddUserToGroup(AdminAddUserToGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminAddUserToGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminAddUserToGroupOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminAddUserToGroupOperationRequest.cs` |
| `XAmzTargetAdminAddUserToGroup` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminAddUserToGroup.cs` |
| `AdminAddUserToGroupError` | `src/AmazonCognito/Errors/AdminAddUserToGroupError.cs` |

### AdminConfirmSignUp

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminConfirmSignUp(AdminConfirmSignUpOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminConfirmSignUpError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminConfirmSignUpOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminConfirmSignUpOperationRequest.cs` |
| `XAmzTargetAdminConfirmSignUp` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminConfirmSignUp.cs` |
| `AdminConfirmSignUpError` | `src/AmazonCognito/Errors/AdminConfirmSignUpError.cs` |

### AdminCreateUser

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminCreateUser(AdminCreateUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminCreateUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminCreateUserOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminCreateUserOperationRequest.cs` |
| `XAmzTargetAdminCreateUser` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminCreateUser.cs` |
| `AdminCreateUserError` | `src/AmazonCognito/Errors/AdminCreateUserError.cs` |

### AdminDeleteUser

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminDeleteUser(AdminDeleteUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminDeleteUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminDeleteUserOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminDeleteUserOperationRequest.cs` |
| `XAmzTargetAdminDeleteUser` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminDeleteUser.cs` |
| `AdminDeleteUserError` | `src/AmazonCognito/Errors/AdminDeleteUserError.cs` |

### AdminDeleteUserAttributes

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminDeleteUserAttributes(AdminDeleteUserAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminDeleteUserAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminDeleteUserAttributesOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminDeleteUserAttributesOperationRequest.cs` |
| `XAmzTargetAdminDeleteUserAttributes` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminDeleteUserAttributes.cs` |
| `AdminDeleteUserAttributesError` | `src/AmazonCognito/Errors/AdminDeleteUserAttributesError.cs` |

### AdminDisableProviderForUser

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminDisableProviderForUser(AdminDisableProviderForUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminDisableProviderForUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminDisableProviderForUserOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminDisableProviderForUserOperationRequest.cs` |
| `XAmzTargetAdminDisableProviderForUser` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminDisableProviderForUser.cs` |
| `AdminDisableProviderForUserError` | `src/AmazonCognito/Errors/AdminDisableProviderForUserError.cs` |

### AdminDisableUser

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminDisableUser(AdminDisableUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminDisableUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminDisableUserOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminDisableUserOperationRequest.cs` |
| `XAmzTargetAdminDisableUser` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminDisableUser.cs` |
| `AdminDisableUserError` | `src/AmazonCognito/Errors/AdminDisableUserError.cs` |

### AdminEnableUser

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminEnableUser(AdminEnableUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminEnableUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminEnableUserOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminEnableUserOperationRequest.cs` |
| `XAmzTargetAdminEnableUser` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminEnableUser.cs` |
| `AdminEnableUserError` | `src/AmazonCognito/Errors/AdminEnableUserError.cs` |

### AdminForgetDevice

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminForgetDevice(AdminForgetDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminForgetDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminForgetDeviceOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminForgetDeviceOperationRequest.cs` |
| `XAmzTargetAdminForgetDevice` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminForgetDevice.cs` |
| `AdminForgetDeviceError` | `src/AmazonCognito/Errors/AdminForgetDeviceError.cs` |

### AdminGetDevice

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminGetDevice(AdminGetDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminGetDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminGetDeviceOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminGetDeviceOperationRequest.cs` |
| `XAmzTargetAdminGetDevice` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminGetDevice.cs` |
| `AdminGetDeviceError` | `src/AmazonCognito/Errors/AdminGetDeviceError.cs` |

### AdminGetUser

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminGetUser(AdminGetUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminGetUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminGetUserOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminGetUserOperationRequest.cs` |
| `XAmzTargetAdminGetUser` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminGetUser.cs` |
| `AdminGetUserError` | `src/AmazonCognito/Errors/AdminGetUserError.cs` |

### AdminInitiateAuth

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminInitiateAuth(AdminInitiateAuthOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminInitiateAuthError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminInitiateAuthOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminInitiateAuthOperationRequest.cs` |
| `XAmzTargetAdminInitiateAuth` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminInitiateAuth.cs` |
| `AdminInitiateAuthError` | `src/AmazonCognito/Errors/AdminInitiateAuthError.cs` |

### AdminLinkProviderForUser

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminLinkProviderForUser(AdminLinkProviderForUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminLinkProviderForUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminLinkProviderForUserOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminLinkProviderForUserOperationRequest.cs` |
| `XAmzTargetAdminLinkProviderForUser` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminLinkProviderForUser.cs` |
| `AdminLinkProviderForUserError` | `src/AmazonCognito/Errors/AdminLinkProviderForUserError.cs` |

### AdminListDevices

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminListDevices(AdminListDevicesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminListDevicesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminListDevicesOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminListDevicesOperationRequest.cs` |
| `XAmzTargetAdminListDevices` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminListDevices.cs` |
| `AdminListDevicesError` | `src/AmazonCognito/Errors/AdminListDevicesError.cs` |

### AdminListGroupsForUser

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminListGroupsForUser(AdminListGroupsForUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminListGroupsForUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminListGroupsForUserOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminListGroupsForUserOperationRequest.cs` |
| `XAmzTargetAdminListGroupsForUser` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminListGroupsForUser.cs` |
| `AdminListGroupsForUserError` | `src/AmazonCognito/Errors/AdminListGroupsForUserError.cs` |

### AdminListUserAuthEvents

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminListUserAuthEvents(AdminListUserAuthEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminListUserAuthEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminListUserAuthEventsOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminListUserAuthEventsOperationRequest.cs` |
| `XAmzTargetAdminListUserAuthEvents` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminListUserAuthEvents.cs` |
| `AdminListUserAuthEventsError` | `src/AmazonCognito/Errors/AdminListUserAuthEventsError.cs` |

### AdminRemoveUserFromGroup

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminRemoveUserFromGroup(AdminRemoveUserFromGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminRemoveUserFromGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminRemoveUserFromGroupOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminRemoveUserFromGroupOperationRequest.cs` |
| `XAmzTargetAdminRemoveUserFromGroup` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminRemoveUserFromGroup.cs` |
| `AdminRemoveUserFromGroupError` | `src/AmazonCognito/Errors/AdminRemoveUserFromGroupError.cs` |

### AdminResetUserPassword

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminResetUserPassword(AdminResetUserPasswordOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminResetUserPasswordError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminResetUserPasswordOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminResetUserPasswordOperationRequest.cs` |
| `XAmzTargetAdminResetUserPassword` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminResetUserPassword.cs` |
| `AdminResetUserPasswordError` | `src/AmazonCognito/Errors/AdminResetUserPasswordError.cs` |

### AdminRespondToAuthChallenge

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminRespondToAuthChallenge(AdminRespondToAuthChallengeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminRespondToAuthChallengeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminRespondToAuthChallengeOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminRespondToAuthChallengeOperationRequest.cs` |
| `XAmzTargetAdminRespondToAuthChallenge` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminRespondToAuthChallenge.cs` |
| `AdminRespondToAuthChallengeError` | `src/AmazonCognito/Errors/AdminRespondToAuthChallengeError.cs` |

### AdminSetUserMfaPreference

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminSetUserMfaPreference(AdminSetUserMfaPreferenceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminSetUserMfaPreferenceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminSetUserMfaPreferenceOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminSetUserMfaPreferenceOperationRequest.cs` |
| `XAmzTargetAdminSetUserMfaPreference` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminSetUserMfaPreference.cs` |
| `AdminSetUserMfaPreferenceError` | `src/AmazonCognito/Errors/AdminSetUserMfaPreferenceError.cs` |

### AdminSetUserPassword

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminSetUserPassword(AdminSetUserPasswordOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminSetUserPasswordError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminSetUserPasswordOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminSetUserPasswordOperationRequest.cs` |
| `XAmzTargetAdminSetUserPassword` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminSetUserPassword.cs` |
| `AdminSetUserPasswordError` | `src/AmazonCognito/Errors/AdminSetUserPasswordError.cs` |

### AdminSetUserSettings

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminSetUserSettings(AdminSetUserSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminSetUserSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminSetUserSettingsOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminSetUserSettingsOperationRequest.cs` |
| `XAmzTargetAdminSetUserSettings` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminSetUserSettings.cs` |
| `AdminSetUserSettingsError` | `src/AmazonCognito/Errors/AdminSetUserSettingsError.cs` |

### AdminUpdateAuthEventFeedback

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminUpdateAuthEventFeedback(AdminUpdateAuthEventFeedbackOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminUpdateAuthEventFeedbackError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminUpdateAuthEventFeedbackOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminUpdateAuthEventFeedbackOperationRequest.cs` |
| `XAmzTargetAdminUpdateAuthEventFeedback` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminUpdateAuthEventFeedback.cs` |
| `AdminUpdateAuthEventFeedbackError` | `src/AmazonCognito/Errors/AdminUpdateAuthEventFeedbackError.cs` |

### AdminUpdateDeviceStatus

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminUpdateDeviceStatus(AdminUpdateDeviceStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminUpdateDeviceStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminUpdateDeviceStatusOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminUpdateDeviceStatusOperationRequest.cs` |
| `XAmzTargetAdminUpdateDeviceStatus` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminUpdateDeviceStatus.cs` |
| `AdminUpdateDeviceStatusError` | `src/AmazonCognito/Errors/AdminUpdateDeviceStatusError.cs` |

### AdminUpdateUserAttributes

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminUpdateUserAttributes(AdminUpdateUserAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminUpdateUserAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminUpdateUserAttributesOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminUpdateUserAttributesOperationRequest.cs` |
| `XAmzTargetAdminUpdateUserAttributes` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminUpdateUserAttributes.cs` |
| `AdminUpdateUserAttributesError` | `src/AmazonCognito/Errors/AdminUpdateUserAttributesError.cs` |

### AdminUserGlobalSignOut

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AdminUserGlobalSignOut(AdminUserGlobalSignOutOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdminUserGlobalSignOutError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdminUserGlobalSignOutOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AdminUserGlobalSignOutOperationRequest.cs` |
| `XAmzTargetAdminUserGlobalSignOut` | `src/AmazonCognito/Models/Enums/XAmzTargetAdminUserGlobalSignOut.cs` |
| `AdminUserGlobalSignOutError` | `src/AmazonCognito/Errors/AdminUserGlobalSignOutError.cs` |

### AssociateSoftwareToken

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AssociateSoftwareToken(AssociateSoftwareTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AssociateSoftwareTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateSoftwareTokenOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/AssociateSoftwareTokenOperationRequest.cs` |
| `XAmzTargetAssociateSoftwareToken` | `src/AmazonCognito/Models/Enums/XAmzTargetAssociateSoftwareToken.cs` |
| `AssociateSoftwareTokenError` | `src/AmazonCognito/Errors/AssociateSoftwareTokenError.cs` |

### ChangePassword

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ChangePassword(ChangePasswordOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ChangePasswordError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ChangePasswordOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ChangePasswordOperationRequest.cs` |
| `XAmzTargetChangePassword` | `src/AmazonCognito/Models/Enums/XAmzTargetChangePassword.cs` |
| `ChangePasswordError` | `src/AmazonCognito/Errors/ChangePasswordError.cs` |

### ConfirmDevice

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ConfirmDevice(ConfirmDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ConfirmDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfirmDeviceOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ConfirmDeviceOperationRequest.cs` |
| `XAmzTargetConfirmDevice` | `src/AmazonCognito/Models/Enums/XAmzTargetConfirmDevice.cs` |
| `ConfirmDeviceError` | `src/AmazonCognito/Errors/ConfirmDeviceError.cs` |

### ConfirmForgotPassword

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ConfirmForgotPassword(ConfirmForgotPasswordOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ConfirmForgotPasswordError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfirmForgotPasswordOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ConfirmForgotPasswordOperationRequest.cs` |
| `XAmzTargetConfirmForgotPassword` | `src/AmazonCognito/Models/Enums/XAmzTargetConfirmForgotPassword.cs` |
| `ConfirmForgotPasswordError` | `src/AmazonCognito/Errors/ConfirmForgotPasswordError.cs` |

### ConfirmSignUp

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ConfirmSignUp(ConfirmSignUpOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ConfirmSignUpError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfirmSignUpOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ConfirmSignUpOperationRequest.cs` |
| `XAmzTargetConfirmSignUp` | `src/AmazonCognito/Models/Enums/XAmzTargetConfirmSignUp.cs` |
| `ConfirmSignUpError` | `src/AmazonCognito/Errors/ConfirmSignUpError.cs` |

### CreateGroup

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateGroup(CreateGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateGroupOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/CreateGroupOperationRequest.cs` |
| `XAmzTargetCreateGroup` | `src/AmazonCognito/Models/Enums/XAmzTargetCreateGroup.cs` |
| `CreateGroupError` | `src/AmazonCognito/Errors/CreateGroupError.cs` |

### CreateIdentityProvider

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateIdentityProvider(CreateIdentityProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateIdentityProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateIdentityProviderOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/CreateIdentityProviderOperationRequest.cs` |
| `XAmzTargetCreateIdentityProvider` | `src/AmazonCognito/Models/Enums/XAmzTargetCreateIdentityProvider.cs` |
| `CreateIdentityProviderError` | `src/AmazonCognito/Errors/CreateIdentityProviderError.cs` |

### CreateResourceServer

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateResourceServer(CreateResourceServerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateResourceServerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateResourceServerOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/CreateResourceServerOperationRequest.cs` |
| `XAmzTargetCreateResourceServer` | `src/AmazonCognito/Models/Enums/XAmzTargetCreateResourceServer.cs` |
| `CreateResourceServerError` | `src/AmazonCognito/Errors/CreateResourceServerError.cs` |

### CreateUserImportJob

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateUserImportJob(CreateUserImportJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateUserImportJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateUserImportJobOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/CreateUserImportJobOperationRequest.cs` |
| `XAmzTargetCreateUserImportJob` | `src/AmazonCognito/Models/Enums/XAmzTargetCreateUserImportJob.cs` |
| `CreateUserImportJobError` | `src/AmazonCognito/Errors/CreateUserImportJobError.cs` |

### CreateUserPool

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateUserPool(CreateUserPoolOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateUserPoolError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateUserPoolOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/CreateUserPoolOperationRequest.cs` |
| `XAmzTargetCreateUserPool` | `src/AmazonCognito/Models/Enums/XAmzTargetCreateUserPool.cs` |
| `CreateUserPoolError` | `src/AmazonCognito/Errors/CreateUserPoolError.cs` |

### CreateUserPoolClient

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateUserPoolClient(CreateUserPoolClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateUserPoolClientError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateUserPoolClientOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/CreateUserPoolClientOperationRequest.cs` |
| `XAmzTargetCreateUserPoolClient` | `src/AmazonCognito/Models/Enums/XAmzTargetCreateUserPoolClient.cs` |
| `CreateUserPoolClientError` | `src/AmazonCognito/Errors/CreateUserPoolClientError.cs` |

### CreateUserPoolDomain

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateUserPoolDomain(CreateUserPoolDomainOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateUserPoolDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateUserPoolDomainOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/CreateUserPoolDomainOperationRequest.cs` |
| `XAmzTargetCreateUserPoolDomain` | `src/AmazonCognito/Models/Enums/XAmzTargetCreateUserPoolDomain.cs` |
| `CreateUserPoolDomainError` | `src/AmazonCognito/Errors/CreateUserPoolDomainError.cs` |

### DeleteGroup

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteGroup(DeleteGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteGroupOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DeleteGroupOperationRequest.cs` |
| `XAmzTargetDeleteGroup` | `src/AmazonCognito/Models/Enums/XAmzTargetDeleteGroup.cs` |
| `DeleteGroupError` | `src/AmazonCognito/Errors/DeleteGroupError.cs` |

### DeleteIdentityProvider

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteIdentityProvider(DeleteIdentityProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteIdentityProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteIdentityProviderOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DeleteIdentityProviderOperationRequest.cs` |
| `XAmzTargetDeleteIdentityProvider` | `src/AmazonCognito/Models/Enums/XAmzTargetDeleteIdentityProvider.cs` |
| `DeleteIdentityProviderError` | `src/AmazonCognito/Errors/DeleteIdentityProviderError.cs` |

### DeleteResourceServer

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteResourceServer(DeleteResourceServerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteResourceServerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteResourceServerOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DeleteResourceServerOperationRequest.cs` |
| `XAmzTargetDeleteResourceServer` | `src/AmazonCognito/Models/Enums/XAmzTargetDeleteResourceServer.cs` |
| `DeleteResourceServerError` | `src/AmazonCognito/Errors/DeleteResourceServerError.cs` |

### DeleteUser

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteUser(DeleteUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteUserOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DeleteUserOperationRequest.cs` |
| `XAmzTargetDeleteUser` | `src/AmazonCognito/Models/Enums/XAmzTargetDeleteUser.cs` |
| `DeleteUserError` | `src/AmazonCognito/Errors/DeleteUserError.cs` |

### DeleteUserAttributes

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteUserAttributes(DeleteUserAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteUserAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteUserAttributesOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DeleteUserAttributesOperationRequest.cs` |
| `XAmzTargetDeleteUserAttributes` | `src/AmazonCognito/Models/Enums/XAmzTargetDeleteUserAttributes.cs` |
| `DeleteUserAttributesError` | `src/AmazonCognito/Errors/DeleteUserAttributesError.cs` |

### DeleteUserPool

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteUserPool(DeleteUserPoolOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteUserPoolError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteUserPoolOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DeleteUserPoolOperationRequest.cs` |
| `XAmzTargetDeleteUserPool` | `src/AmazonCognito/Models/Enums/XAmzTargetDeleteUserPool.cs` |
| `DeleteUserPoolError` | `src/AmazonCognito/Errors/DeleteUserPoolError.cs` |

### DeleteUserPoolClient

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteUserPoolClient(DeleteUserPoolClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteUserPoolClientError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteUserPoolClientOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DeleteUserPoolClientOperationRequest.cs` |
| `XAmzTargetDeleteUserPoolClient` | `src/AmazonCognito/Models/Enums/XAmzTargetDeleteUserPoolClient.cs` |
| `DeleteUserPoolClientError` | `src/AmazonCognito/Errors/DeleteUserPoolClientError.cs` |

### DeleteUserPoolDomain

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteUserPoolDomain(DeleteUserPoolDomainOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteUserPoolDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteUserPoolDomainOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DeleteUserPoolDomainOperationRequest.cs` |
| `XAmzTargetDeleteUserPoolDomain` | `src/AmazonCognito/Models/Enums/XAmzTargetDeleteUserPoolDomain.cs` |
| `DeleteUserPoolDomainError` | `src/AmazonCognito/Errors/DeleteUserPoolDomainError.cs` |

### DescribeIdentityProvider

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeIdentityProvider(DescribeIdentityProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeIdentityProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeIdentityProviderOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DescribeIdentityProviderOperationRequest.cs` |
| `XAmzTargetDescribeIdentityProvider` | `src/AmazonCognito/Models/Enums/XAmzTargetDescribeIdentityProvider.cs` |
| `DescribeIdentityProviderError` | `src/AmazonCognito/Errors/DescribeIdentityProviderError.cs` |

### DescribeResourceServer

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeResourceServer(DescribeResourceServerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeResourceServerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeResourceServerOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DescribeResourceServerOperationRequest.cs` |
| `XAmzTargetDescribeResourceServer` | `src/AmazonCognito/Models/Enums/XAmzTargetDescribeResourceServer.cs` |
| `DescribeResourceServerError` | `src/AmazonCognito/Errors/DescribeResourceServerError.cs` |

### DescribeRiskConfiguration

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeRiskConfiguration(DescribeRiskConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeRiskConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeRiskConfigurationOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DescribeRiskConfigurationOperationRequest.cs` |
| `XAmzTargetDescribeRiskConfiguration` | `src/AmazonCognito/Models/Enums/XAmzTargetDescribeRiskConfiguration.cs` |
| `DescribeRiskConfigurationError` | `src/AmazonCognito/Errors/DescribeRiskConfigurationError.cs` |

### DescribeUserImportJob

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeUserImportJob(DescribeUserImportJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeUserImportJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeUserImportJobOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DescribeUserImportJobOperationRequest.cs` |
| `XAmzTargetDescribeUserImportJob` | `src/AmazonCognito/Models/Enums/XAmzTargetDescribeUserImportJob.cs` |
| `DescribeUserImportJobError` | `src/AmazonCognito/Errors/DescribeUserImportJobError.cs` |

### DescribeUserPool

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeUserPool(DescribeUserPoolOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeUserPoolError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeUserPoolOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DescribeUserPoolOperationRequest.cs` |
| `XAmzTargetDescribeUserPool` | `src/AmazonCognito/Models/Enums/XAmzTargetDescribeUserPool.cs` |
| `DescribeUserPoolError` | `src/AmazonCognito/Errors/DescribeUserPoolError.cs` |

### DescribeUserPoolClient

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeUserPoolClient(DescribeUserPoolClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeUserPoolClientError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeUserPoolClientOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DescribeUserPoolClientOperationRequest.cs` |
| `XAmzTargetDescribeUserPoolClient` | `src/AmazonCognito/Models/Enums/XAmzTargetDescribeUserPoolClient.cs` |
| `DescribeUserPoolClientError` | `src/AmazonCognito/Errors/DescribeUserPoolClientError.cs` |

### DescribeUserPoolDomain

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeUserPoolDomain(DescribeUserPoolDomainOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeUserPoolDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeUserPoolDomainOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/DescribeUserPoolDomainOperationRequest.cs` |
| `XAmzTargetDescribeUserPoolDomain` | `src/AmazonCognito/Models/Enums/XAmzTargetDescribeUserPoolDomain.cs` |
| `DescribeUserPoolDomainError` | `src/AmazonCognito/Errors/DescribeUserPoolDomainError.cs` |

### ForgetDevice

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ForgetDevice(ForgetDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ForgetDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ForgetDeviceOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ForgetDeviceOperationRequest.cs` |
| `XAmzTargetForgetDevice` | `src/AmazonCognito/Models/Enums/XAmzTargetForgetDevice.cs` |
| `ForgetDeviceError` | `src/AmazonCognito/Errors/ForgetDeviceError.cs` |

### ForgotPassword

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ForgotPassword(ForgotPasswordOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ForgotPasswordError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ForgotPasswordOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ForgotPasswordOperationRequest.cs` |
| `XAmzTargetForgotPassword` | `src/AmazonCognito/Models/Enums/XAmzTargetForgotPassword.cs` |
| `ForgotPasswordError` | `src/AmazonCognito/Errors/ForgotPasswordError.cs` |

### GetCsvHeader

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetCsvHeader(GetCsvHeaderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetCsvHeaderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCsvHeaderOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/GetCsvHeaderOperationRequest.cs` |
| `XAmzTargetGetCsvHeader` | `src/AmazonCognito/Models/Enums/XAmzTargetGetCsvHeader.cs` |
| `GetCsvHeaderError` | `src/AmazonCognito/Errors/GetCsvHeaderError.cs` |

### GetDevice

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetDevice(GetDeviceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetDeviceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDeviceOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/GetDeviceOperationRequest.cs` |
| `XAmzTargetGetDevice` | `src/AmazonCognito/Models/Enums/XAmzTargetGetDevice.cs` |
| `GetDeviceError` | `src/AmazonCognito/Errors/GetDeviceError.cs` |

### GetGroup

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetGroup(GetGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetGroupOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/GetGroupOperationRequest.cs` |
| `XAmzTargetGetGroup` | `src/AmazonCognito/Models/Enums/XAmzTargetGetGroup.cs` |
| `GetGroupError` | `src/AmazonCognito/Errors/GetGroupError.cs` |

### GetIdentityProviderByIdentifier

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetIdentityProviderByIdentifier(GetIdentityProviderByIdentifierOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetIdentityProviderByIdentifierError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIdentityProviderByIdentifierOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/GetIdentityProviderByIdentifierOperationRequest.cs` |
| `XAmzTargetGetIdentityProviderByIdentifier` | `src/AmazonCognito/Models/Enums/XAmzTargetGetIdentityProviderByIdentifier.cs` |
| `GetIdentityProviderByIdentifierError` | `src/AmazonCognito/Errors/GetIdentityProviderByIdentifierError.cs` |

### GetLogDeliveryConfiguration

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetLogDeliveryConfiguration(GetLogDeliveryConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetLogDeliveryConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLogDeliveryConfigurationOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/GetLogDeliveryConfigurationOperationRequest.cs` |
| `XAmzTargetGetLogDeliveryConfiguration` | `src/AmazonCognito/Models/Enums/XAmzTargetGetLogDeliveryConfiguration.cs` |
| `GetLogDeliveryConfigurationError` | `src/AmazonCognito/Errors/GetLogDeliveryConfigurationError.cs` |

### GetSigningCertificate

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetSigningCertificate(GetSigningCertificateOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetSigningCertificateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSigningCertificateOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/GetSigningCertificateOperationRequest.cs` |
| `XAmzTargetGetSigningCertificate` | `src/AmazonCognito/Models/Enums/XAmzTargetGetSigningCertificate.cs` |
| `GetSigningCertificateError` | `src/AmazonCognito/Errors/GetSigningCertificateError.cs` |

### GetUiCustomization

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetUiCustomization(GetUiCustomizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetUiCustomizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetUiCustomizationOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/GetUiCustomizationOperationRequest.cs` |
| `XAmzTargetGetUiCustomization` | `src/AmazonCognito/Models/Enums/XAmzTargetGetUiCustomization.cs` |
| `GetUiCustomizationError` | `src/AmazonCognito/Errors/GetUiCustomizationError.cs` |

### GetUser

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetUser(GetUserOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetUserOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/GetUserOperationRequest.cs` |
| `XAmzTargetGetUser` | `src/AmazonCognito/Models/Enums/XAmzTargetGetUser.cs` |
| `GetUserError` | `src/AmazonCognito/Errors/GetUserError.cs` |

### GetUserAttributeVerificationCode

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetUserAttributeVerificationCode(GetUserAttributeVerificationCodeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetUserAttributeVerificationCodeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetUserAttributeVerificationCodeOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/GetUserAttributeVerificationCodeOperationRequest.cs` |
| `XAmzTargetGetUserAttributeVerificationCode` | `src/AmazonCognito/Models/Enums/XAmzTargetGetUserAttributeVerificationCode.cs` |
| `GetUserAttributeVerificationCodeError` | `src/AmazonCognito/Errors/GetUserAttributeVerificationCodeError.cs` |

### GetUserPoolMfaConfig

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetUserPoolMfaConfig(GetUserPoolMfaConfigOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetUserPoolMfaConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetUserPoolMfaConfigOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/GetUserPoolMfaConfigOperationRequest.cs` |
| `XAmzTargetGetUserPoolMfaConfig` | `src/AmazonCognito/Models/Enums/XAmzTargetGetUserPoolMfaConfig.cs` |
| `GetUserPoolMfaConfigError` | `src/AmazonCognito/Errors/GetUserPoolMfaConfigError.cs` |

### GlobalSignOut

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GlobalSignOut(GlobalSignOutOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GlobalSignOutError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GlobalSignOutOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/GlobalSignOutOperationRequest.cs` |
| `XAmzTargetGlobalSignOut` | `src/AmazonCognito/Models/Enums/XAmzTargetGlobalSignOut.cs` |
| `GlobalSignOutError` | `src/AmazonCognito/Errors/GlobalSignOutError.cs` |

### InitiateAuth

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `InitiateAuth(InitiateAuthOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<InitiateAuthError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `InitiateAuthOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/InitiateAuthOperationRequest.cs` |
| `XAmzTargetInitiateAuth` | `src/AmazonCognito/Models/Enums/XAmzTargetInitiateAuth.cs` |
| `InitiateAuthError` | `src/AmazonCognito/Errors/InitiateAuthError.cs` |

### ListDevices

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListDevices(ListDevicesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListDevicesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDevicesOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ListDevicesOperationRequest.cs` |
| `XAmzTargetListDevices` | `src/AmazonCognito/Models/Enums/XAmzTargetListDevices.cs` |
| `ListDevicesError` | `src/AmazonCognito/Errors/ListDevicesError.cs` |

### ListGroups

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListGroups(ListGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGroupsOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ListGroupsOperationRequest.cs` |
| `XAmzTargetListGroups` | `src/AmazonCognito/Models/Enums/XAmzTargetListGroups.cs` |
| `ListGroupsError` | `src/AmazonCognito/Errors/ListGroupsError.cs` |

### ListIdentityProviders

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListIdentityProviders(ListIdentityProvidersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListIdentityProvidersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIdentityProvidersOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ListIdentityProvidersOperationRequest.cs` |
| `XAmzTargetListIdentityProviders` | `src/AmazonCognito/Models/Enums/XAmzTargetListIdentityProviders.cs` |
| `ListIdentityProvidersError` | `src/AmazonCognito/Errors/ListIdentityProvidersError.cs` |

### ListResourceServers

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListResourceServers(ListResourceServersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListResourceServersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListResourceServersOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ListResourceServersOperationRequest.cs` |
| `XAmzTargetListResourceServers` | `src/AmazonCognito/Models/Enums/XAmzTargetListResourceServers.cs` |
| `ListResourceServersError` | `src/AmazonCognito/Errors/ListResourceServersError.cs` |

### ListTagsForResource2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource2(ListTagsForResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTagsForResource2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResource2Request` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ListTagsForResource2Request.cs` |
| `XAmzTargetListTagsForResource` | `src/AmazonCognito/Models/Enums/XAmzTargetListTagsForResource.cs` |
| `ListTagsForResource2Error` | `src/AmazonCognito/Errors/ListTagsForResource2Error.cs` |

### ListUserImportJobs

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListUserImportJobs(ListUserImportJobsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListUserImportJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListUserImportJobsOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ListUserImportJobsOperationRequest.cs` |
| `XAmzTargetListUserImportJobs` | `src/AmazonCognito/Models/Enums/XAmzTargetListUserImportJobs.cs` |
| `ListUserImportJobsError` | `src/AmazonCognito/Errors/ListUserImportJobsError.cs` |

### ListUserPoolClients

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListUserPoolClients(ListUserPoolClientsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListUserPoolClientsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListUserPoolClientsOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ListUserPoolClientsOperationRequest.cs` |
| `XAmzTargetListUserPoolClients` | `src/AmazonCognito/Models/Enums/XAmzTargetListUserPoolClients.cs` |
| `ListUserPoolClientsError` | `src/AmazonCognito/Errors/ListUserPoolClientsError.cs` |

### ListUserPools

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListUserPools(ListUserPoolsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListUserPoolsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListUserPoolsOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ListUserPoolsOperationRequest.cs` |
| `XAmzTargetListUserPools` | `src/AmazonCognito/Models/Enums/XAmzTargetListUserPools.cs` |
| `ListUserPoolsError` | `src/AmazonCognito/Errors/ListUserPoolsError.cs` |

### ListUsers

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListUsers(ListUsersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListUsersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListUsersOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ListUsersOperationRequest.cs` |
| `XAmzTargetListUsers` | `src/AmazonCognito/Models/Enums/XAmzTargetListUsers.cs` |
| `ListUsersError` | `src/AmazonCognito/Errors/ListUsersError.cs` |

### ListUsersInGroup

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListUsersInGroup(ListUsersInGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListUsersInGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListUsersInGroupOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ListUsersInGroupOperationRequest.cs` |
| `XAmzTargetListUsersInGroup` | `src/AmazonCognito/Models/Enums/XAmzTargetListUsersInGroup.cs` |
| `ListUsersInGroupError` | `src/AmazonCognito/Errors/ListUsersInGroupError.cs` |

### ResendConfirmationCode

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ResendConfirmationCode(ResendConfirmationCodeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ResendConfirmationCodeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResendConfirmationCodeOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/ResendConfirmationCodeOperationRequest.cs` |
| `XAmzTargetResendConfirmationCode` | `src/AmazonCognito/Models/Enums/XAmzTargetResendConfirmationCode.cs` |
| `ResendConfirmationCodeError` | `src/AmazonCognito/Errors/ResendConfirmationCodeError.cs` |

### RespondToAuthChallenge

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `RespondToAuthChallenge(RespondToAuthChallengeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RespondToAuthChallengeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RespondToAuthChallengeOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/RespondToAuthChallengeOperationRequest.cs` |
| `XAmzTargetRespondToAuthChallenge` | `src/AmazonCognito/Models/Enums/XAmzTargetRespondToAuthChallenge.cs` |
| `RespondToAuthChallengeError` | `src/AmazonCognito/Errors/RespondToAuthChallengeError.cs` |

### RevokeToken

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `RevokeToken(RevokeTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RevokeTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 403, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RevokeTokenOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/RevokeTokenOperationRequest.cs` |
| `XAmzTargetRevokeToken` | `src/AmazonCognito/Models/Enums/XAmzTargetRevokeToken.cs` |
| `RevokeTokenError` | `src/AmazonCognito/Errors/RevokeTokenError.cs` |

### SetLogDeliveryConfiguration

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `SetLogDeliveryConfiguration(SetLogDeliveryConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SetLogDeliveryConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetLogDeliveryConfigurationOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/SetLogDeliveryConfigurationOperationRequest.cs` |
| `XAmzTargetSetLogDeliveryConfiguration` | `src/AmazonCognito/Models/Enums/XAmzTargetSetLogDeliveryConfiguration.cs` |
| `SetLogDeliveryConfigurationError` | `src/AmazonCognito/Errors/SetLogDeliveryConfigurationError.cs` |

### SetRiskConfiguration

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `SetRiskConfiguration(SetRiskConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SetRiskConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetRiskConfigurationOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/SetRiskConfigurationOperationRequest.cs` |
| `XAmzTargetSetRiskConfiguration` | `src/AmazonCognito/Models/Enums/XAmzTargetSetRiskConfiguration.cs` |
| `SetRiskConfigurationError` | `src/AmazonCognito/Errors/SetRiskConfigurationError.cs` |

### SetUiCustomization

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `SetUiCustomization(SetUiCustomizationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SetUiCustomizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetUiCustomizationOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/SetUiCustomizationOperationRequest.cs` |
| `XAmzTargetSetUiCustomization` | `src/AmazonCognito/Models/Enums/XAmzTargetSetUiCustomization.cs` |
| `SetUiCustomizationError` | `src/AmazonCognito/Errors/SetUiCustomizationError.cs` |

### SetUserMfaPreference

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `SetUserMfaPreference(SetUserMfaPreferenceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SetUserMfaPreferenceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetUserMfaPreferenceOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/SetUserMfaPreferenceOperationRequest.cs` |
| `XAmzTargetSetUserMfaPreference` | `src/AmazonCognito/Models/Enums/XAmzTargetSetUserMfaPreference.cs` |
| `SetUserMfaPreferenceError` | `src/AmazonCognito/Errors/SetUserMfaPreferenceError.cs` |

### SetUserPoolMfaConfig

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `SetUserPoolMfaConfig(SetUserPoolMfaConfigOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SetUserPoolMfaConfigError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetUserPoolMfaConfigOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/SetUserPoolMfaConfigOperationRequest.cs` |
| `XAmzTargetSetUserPoolMfaConfig` | `src/AmazonCognito/Models/Enums/XAmzTargetSetUserPoolMfaConfig.cs` |
| `SetUserPoolMfaConfigError` | `src/AmazonCognito/Errors/SetUserPoolMfaConfigError.cs` |

### SetUserSettings

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `SetUserSettings(SetUserSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SetUserSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetUserSettingsOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/SetUserSettingsOperationRequest.cs` |
| `XAmzTargetSetUserSettings` | `src/AmazonCognito/Models/Enums/XAmzTargetSetUserSettings.cs` |
| `SetUserSettingsError` | `src/AmazonCognito/Errors/SetUserSettingsError.cs` |

### SignUp

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `SignUp(SignUpOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SignUpError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SignUpOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/SignUpOperationRequest.cs` |
| `XAmzTargetSignUp` | `src/AmazonCognito/Models/Enums/XAmzTargetSignUp.cs` |
| `SignUpError` | `src/AmazonCognito/Errors/SignUpError.cs` |

### StartUserImportJob

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `StartUserImportJob(StartUserImportJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StartUserImportJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartUserImportJobOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/StartUserImportJobOperationRequest.cs` |
| `XAmzTargetStartUserImportJob` | `src/AmazonCognito/Models/Enums/XAmzTargetStartUserImportJob.cs` |
| `StartUserImportJobError` | `src/AmazonCognito/Errors/StartUserImportJobError.cs` |

### StopUserImportJob

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `StopUserImportJob(StopUserImportJobOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StopUserImportJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopUserImportJobOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/StopUserImportJobOperationRequest.cs` |
| `XAmzTargetStopUserImportJob` | `src/AmazonCognito/Models/Enums/XAmzTargetStopUserImportJob.cs` |
| `StopUserImportJobError` | `src/AmazonCognito/Errors/StopUserImportJobError.cs` |

### TagResource2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `TagResource2(TagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TagResource2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResource2Request` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/TagResource2Request.cs` |
| `XAmzTargetTagResource` | `src/AmazonCognito/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResource2Error` | `src/AmazonCognito/Errors/TagResource2Error.cs` |

### UntagResource2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource2(UntagResource2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UntagResource2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResource2Request` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/UntagResource2Request.cs` |
| `XAmzTargetUntagResource` | `src/AmazonCognito/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResource2Error` | `src/AmazonCognito/Errors/UntagResource2Error.cs` |

### UpdateAuthEventFeedback

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAuthEventFeedback(UpdateAuthEventFeedbackOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateAuthEventFeedbackError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAuthEventFeedbackOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/UpdateAuthEventFeedbackOperationRequest.cs` |
| `XAmzTargetUpdateAuthEventFeedback` | `src/AmazonCognito/Models/Enums/XAmzTargetUpdateAuthEventFeedback.cs` |
| `UpdateAuthEventFeedbackError` | `src/AmazonCognito/Errors/UpdateAuthEventFeedbackError.cs` |

### UpdateDeviceStatus

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDeviceStatus(UpdateDeviceStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateDeviceStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDeviceStatusOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/UpdateDeviceStatusOperationRequest.cs` |
| `XAmzTargetUpdateDeviceStatus` | `src/AmazonCognito/Models/Enums/XAmzTargetUpdateDeviceStatus.cs` |
| `UpdateDeviceStatusError` | `src/AmazonCognito/Errors/UpdateDeviceStatusError.cs` |

### UpdateGroup

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateGroup(UpdateGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateGroupOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/UpdateGroupOperationRequest.cs` |
| `XAmzTargetUpdateGroup` | `src/AmazonCognito/Models/Enums/XAmzTargetUpdateGroup.cs` |
| `UpdateGroupError` | `src/AmazonCognito/Errors/UpdateGroupError.cs` |

### UpdateIdentityProvider

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateIdentityProvider(UpdateIdentityProviderOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateIdentityProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateIdentityProviderOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/UpdateIdentityProviderOperationRequest.cs` |
| `XAmzTargetUpdateIdentityProvider` | `src/AmazonCognito/Models/Enums/XAmzTargetUpdateIdentityProvider.cs` |
| `UpdateIdentityProviderError` | `src/AmazonCognito/Errors/UpdateIdentityProviderError.cs` |

### UpdateResourceServer

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateResourceServer(UpdateResourceServerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateResourceServerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateResourceServerOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/UpdateResourceServerOperationRequest.cs` |
| `XAmzTargetUpdateResourceServer` | `src/AmazonCognito/Models/Enums/XAmzTargetUpdateResourceServer.cs` |
| `UpdateResourceServerError` | `src/AmazonCognito/Errors/UpdateResourceServerError.cs` |

### UpdateUserAttributes

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateUserAttributes(UpdateUserAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateUserAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateUserAttributesOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/UpdateUserAttributesOperationRequest.cs` |
| `XAmzTargetUpdateUserAttributes` | `src/AmazonCognito/Models/Enums/XAmzTargetUpdateUserAttributes.cs` |
| `UpdateUserAttributesError` | `src/AmazonCognito/Errors/UpdateUserAttributesError.cs` |

### UpdateUserPool

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateUserPool(UpdateUserPoolOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateUserPoolError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateUserPoolOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/UpdateUserPoolOperationRequest.cs` |
| `XAmzTargetUpdateUserPool` | `src/AmazonCognito/Models/Enums/XAmzTargetUpdateUserPool.cs` |
| `UpdateUserPoolError` | `src/AmazonCognito/Errors/UpdateUserPoolError.cs` |

### UpdateUserPoolClient

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateUserPoolClient(UpdateUserPoolClientOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateUserPoolClientError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateUserPoolClientOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/UpdateUserPoolClientOperationRequest.cs` |
| `XAmzTargetUpdateUserPoolClient` | `src/AmazonCognito/Models/Enums/XAmzTargetUpdateUserPoolClient.cs` |
| `UpdateUserPoolClientError` | `src/AmazonCognito/Errors/UpdateUserPoolClientError.cs` |

### UpdateUserPoolDomain

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateUserPoolDomain(UpdateUserPoolDomainOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateUserPoolDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateUserPoolDomainOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/UpdateUserPoolDomainOperationRequest.cs` |
| `XAmzTargetUpdateUserPoolDomain` | `src/AmazonCognito/Models/Enums/XAmzTargetUpdateUserPoolDomain.cs` |
| `UpdateUserPoolDomainError` | `src/AmazonCognito/Errors/UpdateUserPoolDomainError.cs` |

### VerifySoftwareToken

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `VerifySoftwareToken(VerifySoftwareTokenOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<VerifySoftwareTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `VerifySoftwareTokenOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/VerifySoftwareTokenOperationRequest.cs` |
| `XAmzTargetVerifySoftwareToken` | `src/AmazonCognito/Models/Enums/XAmzTargetVerifySoftwareToken.cs` |
| `VerifySoftwareTokenError` | `src/AmazonCognito/Errors/VerifySoftwareTokenError.cs` |

### VerifyUserAttribute

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `VerifyUserAttribute(VerifyUserAttributeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<VerifyUserAttributeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `VerifyUserAttributeOperationRequest` | `src/AmazonCognito/Requests/AmazonCognitoIdentityProvider/VerifyUserAttributeOperationRequest.cs` |
| `XAmzTargetVerifyUserAttribute` | `src/AmazonCognito/Models/Enums/XAmzTargetVerifyUserAttribute.cs` |
| `VerifyUserAttributeError` | `src/AmazonCognito/Errors/VerifyUserAttributeError.cs` |

