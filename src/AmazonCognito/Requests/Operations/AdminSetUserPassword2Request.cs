using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminSetUserPassword2 operation.
/// </summary>
public sealed record AdminSetUserPassword2Request
{
    public required XAmzTargetAdminSetUserPassword XAmzTarget { get; init; }
}
