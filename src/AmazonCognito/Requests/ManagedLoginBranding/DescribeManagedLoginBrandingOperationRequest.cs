using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.ManagedLoginBranding;

/// <summary>
/// The inputs of the DescribeManagedLoginBranding operation.
/// </summary>
public sealed record DescribeManagedLoginBrandingOperationRequest
{
    public required XAmzTargetDescribeManagedLoginBranding XAmzTarget { get; init; }
}
