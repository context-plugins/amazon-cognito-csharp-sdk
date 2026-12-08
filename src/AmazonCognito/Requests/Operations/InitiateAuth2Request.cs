using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the InitiateAuth2 operation.
/// </summary>
public sealed record InitiateAuth2Request
{
    public required XAmzTargetInitiateAuth XAmzTarget { get; init; }
}
