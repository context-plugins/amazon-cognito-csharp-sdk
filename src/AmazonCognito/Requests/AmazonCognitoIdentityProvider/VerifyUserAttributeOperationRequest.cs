using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the VerifyUserAttribute operation.
/// </summary>
public sealed record VerifyUserAttributeOperationRequest
{
    public required XAmzTargetVerifyUserAttribute XAmzTarget { get; init; }
}
