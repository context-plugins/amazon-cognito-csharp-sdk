using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.UserPoolClientSecret;

/// <summary>
/// The inputs of the DeleteUserPoolClientSecret operation.
/// </summary>
public sealed record DeleteUserPoolClientSecretOperationRequest
{
    public required XAmzTargetDeleteUserPoolClientSecret XAmzTarget { get; init; }
}
