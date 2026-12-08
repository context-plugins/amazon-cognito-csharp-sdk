using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the ListUserSessions operation.
/// </summary>
public sealed record ListUserSessionsOperationRequest
{
    public required XAmzTargetListUserSessions XAmzTarget { get; init; }
}
