using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the GetUser operation.
/// </summary>
public sealed record GetUserOperationRequest
{
    public required XAmzTargetGetUser XAmzTarget { get; init; }
}
