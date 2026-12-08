using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.UserPoolClientSecret;

/// <summary>
/// The inputs of the ListUserPoolClientSecrets operation.
/// </summary>
public sealed record ListUserPoolClientSecretsOperationRequest
{
    public required XAmzTargetListUserPoolClientSecrets XAmzTarget { get; init; }
}
