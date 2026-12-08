using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminInitiateAuth2 operation.
/// </summary>
public sealed record AdminInitiateAuth2Request
{
    public required XAmzTargetAdminInitiateAuth XAmzTarget { get; init; }
}
