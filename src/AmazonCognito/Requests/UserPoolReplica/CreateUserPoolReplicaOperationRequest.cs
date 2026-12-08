using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.UserPoolReplica;

/// <summary>
/// The inputs of the CreateUserPoolReplica operation.
/// </summary>
public sealed record CreateUserPoolReplicaOperationRequest
{
    public required XAmzTargetAmazonCognitoIdentityProviderUserPoolReplicaApi XAmzTarget { get; init; }
}
