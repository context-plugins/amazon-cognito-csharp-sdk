using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the AdminGetDevice operation.
/// </summary>
public sealed record AdminGetDeviceOperationRequest
{
    public required XAmzTargetAdminGetDevice XAmzTarget { get; init; }
}
