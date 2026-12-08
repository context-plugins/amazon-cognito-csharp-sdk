using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the AdminSetUserSettings operation.
/// </summary>
public sealed record AdminSetUserSettingsOperationRequest
{
    public required XAmzTargetAdminSetUserSettings XAmzTarget { get; init; }
}
