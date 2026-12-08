using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the SetUserMfaPreference operation.
/// </summary>
public sealed record SetUserMfaPreferenceOperationRequest
{
    public required XAmzTargetSetUserMfaPreference XAmzTarget { get; init; }
}
