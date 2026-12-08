using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the ResendConfirmationCode2 operation.
/// </summary>
public sealed record ResendConfirmationCode2Request
{
    public required XAmzTargetResendConfirmationCode XAmzTarget { get; init; }
}
