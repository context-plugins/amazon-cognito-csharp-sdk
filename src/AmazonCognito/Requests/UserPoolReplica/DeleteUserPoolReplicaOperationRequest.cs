using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.UserPoolReplica;

/// <summary>
/// The inputs of the DeleteUserPoolReplica operation.
/// </summary>
public sealed record DeleteUserPoolReplicaOperationRequest
{
    public required XAmzTargetDeleteUserPoolReplica XAmzTarget { get; init; }
}
