using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the RespondToAuthChallenge2 operation.
/// </summary>
public sealed record RespondToAuthChallenge2Request
{
    public required XAmzTargetRespondToAuthChallenge XAmzTarget { get; init; }
}
