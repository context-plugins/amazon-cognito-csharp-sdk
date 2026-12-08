using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.ManagedLoginBranding;

/// <summary>
/// The inputs of the DeleteManagedLoginBranding operation.
/// </summary>
public sealed record DeleteManagedLoginBrandingOperationRequest
{
    public required XAmzTargetDeleteManagedLoginBranding XAmzTarget { get; init; }
}
