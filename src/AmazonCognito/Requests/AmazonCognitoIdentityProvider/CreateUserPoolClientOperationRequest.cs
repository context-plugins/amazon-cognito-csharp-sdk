using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the CreateUserPoolClient operation.
/// </summary>
public sealed record CreateUserPoolClientOperationRequest
{
    public required XAmzTargetCreateUserPoolClient XAmzTarget { get; init; }
}
