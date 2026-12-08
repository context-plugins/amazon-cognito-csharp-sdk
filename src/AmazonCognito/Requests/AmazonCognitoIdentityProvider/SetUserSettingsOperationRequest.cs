using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the SetUserSettings operation.
/// </summary>
public sealed record SetUserSettingsOperationRequest
{
    public required XAmzTargetSetUserSettings XAmzTarget { get; init; }
}
