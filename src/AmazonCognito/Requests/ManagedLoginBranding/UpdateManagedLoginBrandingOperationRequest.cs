using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.ManagedLoginBranding;

/// <summary>
/// The inputs of the UpdateManagedLoginBranding operation.
/// </summary>
public sealed record UpdateManagedLoginBrandingOperationRequest
{
    public required XAmzTargetUpdateManagedLoginBranding XAmzTarget { get; init; }
}
