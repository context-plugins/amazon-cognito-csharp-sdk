using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the AdminSetUserPassword operation.
/// </summary>
public sealed record AdminSetUserPasswordOperationRequest
{
    public required XAmzTargetAdminSetUserPassword XAmzTarget { get; init; }
}
