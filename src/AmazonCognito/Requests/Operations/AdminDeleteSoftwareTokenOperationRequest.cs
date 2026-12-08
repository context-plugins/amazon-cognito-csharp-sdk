using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the AdminDeleteSoftwareToken operation.
/// </summary>
public sealed record AdminDeleteSoftwareTokenOperationRequest
{
    public required XAmzTargetAdminDeleteSoftwareToken XAmzTarget { get; init; }
}
