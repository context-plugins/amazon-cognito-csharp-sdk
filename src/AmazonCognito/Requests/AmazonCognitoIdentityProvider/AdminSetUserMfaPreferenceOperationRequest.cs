using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the AdminSetUserMfaPreference operation.
/// </summary>
public sealed record AdminSetUserMfaPreferenceOperationRequest
{
    public required XAmzTargetAdminSetUserMfaPreference XAmzTarget { get; init; }
}
