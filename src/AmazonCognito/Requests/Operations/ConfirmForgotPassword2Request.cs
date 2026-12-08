using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the ConfirmForgotPassword2 operation.
/// </summary>
public sealed record ConfirmForgotPassword2Request
{
    public required XAmzTargetConfirmForgotPassword XAmzTarget { get; init; }
}
