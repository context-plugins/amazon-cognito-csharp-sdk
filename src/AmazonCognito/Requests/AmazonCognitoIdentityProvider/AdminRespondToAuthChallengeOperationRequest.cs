using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the AdminRespondToAuthChallenge operation.
/// </summary>
public sealed record AdminRespondToAuthChallengeOperationRequest
{
    public required XAmzTargetAdminRespondToAuthChallenge XAmzTarget { get; init; }
}
