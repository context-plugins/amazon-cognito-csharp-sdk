using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the CreateGroup operation.
/// </summary>
public sealed record CreateGroupOperationRequest
{
    public required XAmzTargetCreateGroup XAmzTarget { get; init; }
}
