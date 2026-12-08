using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminRevokeUserSession operation.
/// </summary>
public sealed record AdminRevokeUserSessionOperationRequest
{
    public required XAmzTargetAdminRevokeUserSession XAmzTarget { get; init; }
}
