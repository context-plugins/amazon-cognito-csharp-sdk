using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the GetGroup operation.
/// </summary>
public sealed record GetGroupOperationRequest
{
    public required XAmzTargetGetGroup XAmzTarget { get; init; }
}
