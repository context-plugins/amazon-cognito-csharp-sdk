using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminSetUserMfaPreference2 operation.
/// </summary>
public sealed record AdminSetUserMfaPreference2Request
{
    public required XAmzTargetAdminSetUserMfaPreference XAmzTarget { get; init; }
}
