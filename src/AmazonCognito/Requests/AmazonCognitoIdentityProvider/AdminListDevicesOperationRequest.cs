using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the AdminListDevices operation.
/// </summary>
public sealed record AdminListDevicesOperationRequest
{
    public required XAmzTargetAdminListDevices XAmzTarget { get; init; }
}
