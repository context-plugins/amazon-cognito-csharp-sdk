using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the ConfirmSignUp2 operation.
/// </summary>
public sealed record ConfirmSignUp2Request
{
    public required XAmzTargetConfirmSignUp XAmzTarget { get; init; }
}
