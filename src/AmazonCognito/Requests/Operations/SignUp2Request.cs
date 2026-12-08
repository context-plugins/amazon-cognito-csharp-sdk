using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the SignUp2 operation.
/// </summary>
public sealed record SignUp2Request
{
    public required XAmzTargetSignUp XAmzTarget { get; init; }
}
