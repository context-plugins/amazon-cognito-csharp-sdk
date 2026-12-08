using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminResetUserPassword2 operation.
/// </summary>
public sealed record AdminResetUserPassword2Request
{
    public required XAmzTargetAdminResetUserPassword XAmzTarget { get; init; }
}
