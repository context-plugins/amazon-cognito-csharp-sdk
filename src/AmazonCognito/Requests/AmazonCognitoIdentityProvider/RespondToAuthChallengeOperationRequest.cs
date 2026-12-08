using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the RespondToAuthChallenge operation.
/// </summary>
public sealed record RespondToAuthChallengeOperationRequest
{
    public required XAmzTargetRespondToAuthChallenge XAmzTarget { get; init; }
}
