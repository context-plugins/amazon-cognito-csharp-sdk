using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the AdminDeleteUserAttributes operation.
/// </summary>
public sealed record AdminDeleteUserAttributesOperationRequest
{
    public required XAmzTargetAdminDeleteUserAttributes XAmzTarget { get; init; }
}
