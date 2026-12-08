using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the CreateUserPool operation.
/// </summary>
public sealed record CreateUserPoolOperationRequest
{
    public required XAmzTargetCreateUserPool XAmzTarget { get; init; }
}
