using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the ListUserPoolClients operation.
/// </summary>
public sealed record ListUserPoolClientsOperationRequest
{
    public required XAmzTargetListUserPoolClients XAmzTarget { get; init; }
}
