using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the RevokeUserSession operation.
/// </summary>
public sealed record RevokeUserSessionOperationRequest
{
    public required XAmzTargetRevokeUserSession XAmzTarget { get; init; }
}
