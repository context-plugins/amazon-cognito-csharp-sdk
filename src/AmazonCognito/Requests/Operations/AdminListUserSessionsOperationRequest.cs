using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminListUserSessions operation.
/// </summary>
public sealed record AdminListUserSessionsOperationRequest
{
    public required XAmzTargetAdminListUserSessions XAmzTarget { get; init; }
}
