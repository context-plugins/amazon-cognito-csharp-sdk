using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminRespondToAuthChallenge2 operation.
/// </summary>
public sealed record AdminRespondToAuthChallenge2Request
{
    public required XAmzTargetAdminRespondToAuthChallenge XAmzTarget { get; init; }
}
