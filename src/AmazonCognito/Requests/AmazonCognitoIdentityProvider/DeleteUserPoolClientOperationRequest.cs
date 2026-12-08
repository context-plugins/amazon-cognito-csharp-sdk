using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the DeleteUserPoolClient operation.
/// </summary>
public sealed record DeleteUserPoolClientOperationRequest
{
    public required XAmzTargetDeleteUserPoolClient XAmzTarget { get; init; }
}
