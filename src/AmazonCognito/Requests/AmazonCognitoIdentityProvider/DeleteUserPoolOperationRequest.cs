using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the DeleteUserPool operation.
/// </summary>
public sealed record DeleteUserPoolOperationRequest
{
    public required XAmzTargetDeleteUserPool XAmzTarget { get; init; }
}
