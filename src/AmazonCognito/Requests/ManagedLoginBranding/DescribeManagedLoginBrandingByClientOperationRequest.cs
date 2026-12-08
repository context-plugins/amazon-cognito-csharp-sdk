using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.ManagedLoginBranding;

/// <summary>
/// The inputs of the DescribeManagedLoginBrandingByClient operation.
/// </summary>
public sealed record DescribeManagedLoginBrandingByClientOperationRequest
{
    public required XAmzTargetDescribeManagedLoginBrandingByClient XAmzTarget { get; init; }
}
