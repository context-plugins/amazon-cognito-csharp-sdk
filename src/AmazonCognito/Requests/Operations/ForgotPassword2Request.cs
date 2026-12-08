using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the ForgotPassword2 operation.
/// </summary>
public sealed record ForgotPassword2Request
{
    public required XAmzTargetForgotPassword XAmzTarget { get; init; }
}
