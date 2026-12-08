using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the AdminInitiateAuth operation.
/// </summary>
public sealed record AdminInitiateAuthOperationRequest
{
    public required XAmzTargetAdminInitiateAuth XAmzTarget { get; init; }
}
