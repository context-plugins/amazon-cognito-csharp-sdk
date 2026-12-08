using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminUpdateUserAttributes2 operation.
/// </summary>
public sealed record AdminUpdateUserAttributes2Request
{
    public required XAmzTargetAdminUpdateUserAttributes XAmzTarget { get; init; }
}
