using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.ManagedLoginBranding;

/// <summary>
/// The inputs of the CreateManagedLoginBranding operation.
/// </summary>
public sealed record CreateManagedLoginBrandingOperationRequest
{
    public required XAmzTargetAmazonCognitoIdentityProviderManagedLoginBrandingApi XAmzTarget { get; init; }
}
