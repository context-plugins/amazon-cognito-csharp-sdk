using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.UserPoolReplica;

/// <summary>
/// The inputs of the UpdateUserPoolReplica operation.
/// </summary>
public sealed record UpdateUserPoolReplicaOperationRequest
{
    public required XAmzTargetUpdateUserPoolReplica XAmzTarget { get; init; }
}
