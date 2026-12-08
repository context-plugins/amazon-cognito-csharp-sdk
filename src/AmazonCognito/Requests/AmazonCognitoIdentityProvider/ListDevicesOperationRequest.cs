using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the ListDevices operation.
/// </summary>
public sealed record ListDevicesOperationRequest
{
    public required XAmzTargetListDevices XAmzTarget { get; init; }
}
