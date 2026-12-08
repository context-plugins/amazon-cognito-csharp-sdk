using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminConfirmSignUp2 operation.
/// </summary>
public sealed record AdminConfirmSignUp2Request
{
    public required XAmzTargetAdminConfirmSignUp XAmzTarget { get; init; }
}
