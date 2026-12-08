using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the SetLogDeliveryConfiguration operation.
/// </summary>
public sealed record SetLogDeliveryConfigurationOperationRequest
{
    public required XAmzTargetSetLogDeliveryConfiguration XAmzTarget { get; init; }
}
