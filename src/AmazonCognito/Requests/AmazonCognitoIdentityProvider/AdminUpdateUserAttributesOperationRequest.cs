using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the AdminUpdateUserAttributes operation.
/// </summary>
public sealed record AdminUpdateUserAttributesOperationRequest
{
    public required XAmzTargetAdminUpdateUserAttributes XAmzTarget { get; init; }
}
