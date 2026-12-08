using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminUpdateAuthEventFeedback2 operation.
/// </summary>
public sealed record AdminUpdateAuthEventFeedback2Request
{
    public required XAmzTargetAdminUpdateAuthEventFeedback XAmzTarget { get; init; }
}
