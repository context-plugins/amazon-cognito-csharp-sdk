using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the UpdateUserAttributes operation.
/// </summary>
public sealed record UpdateUserAttributesOperationRequest
{
    public required XAmzTargetUpdateUserAttributes XAmzTarget { get; init; }
}
