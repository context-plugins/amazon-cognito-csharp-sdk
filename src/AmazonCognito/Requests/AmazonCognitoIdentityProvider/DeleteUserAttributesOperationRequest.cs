using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the DeleteUserAttributes operation.
/// </summary>
public sealed record DeleteUserAttributesOperationRequest
{
    public required XAmzTargetDeleteUserAttributes XAmzTarget { get; init; }
}
