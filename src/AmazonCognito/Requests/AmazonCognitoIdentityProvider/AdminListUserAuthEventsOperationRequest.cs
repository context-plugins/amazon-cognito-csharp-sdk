using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the AdminListUserAuthEvents operation.
/// </summary>
public sealed record AdminListUserAuthEventsOperationRequest
{
    public required XAmzTargetAdminListUserAuthEvents XAmzTarget { get; init; }
}
