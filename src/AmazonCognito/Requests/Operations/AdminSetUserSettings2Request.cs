using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminSetUserSettings2 operation.
/// </summary>
public sealed record AdminSetUserSettings2Request
{
    public required XAmzTargetAdminSetUserSettings XAmzTarget { get; init; }
}
