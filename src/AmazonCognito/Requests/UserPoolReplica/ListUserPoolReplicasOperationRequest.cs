using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.UserPoolReplica;

/// <summary>
/// The inputs of the ListUserPoolReplicas operation.
/// </summary>
public sealed record ListUserPoolReplicasOperationRequest
{
    public required XAmzTargetListUserPoolReplicas XAmzTarget { get; init; }
}
