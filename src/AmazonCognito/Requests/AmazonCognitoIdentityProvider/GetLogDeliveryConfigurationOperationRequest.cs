using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the GetLogDeliveryConfiguration operation.
/// </summary>
public sealed record GetLogDeliveryConfigurationOperationRequest
{
    public required XAmzTargetGetLogDeliveryConfiguration XAmzTarget { get; init; }
}
