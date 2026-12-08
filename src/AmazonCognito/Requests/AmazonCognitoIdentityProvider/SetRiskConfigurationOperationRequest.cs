using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the SetRiskConfiguration operation.
/// </summary>
public sealed record SetRiskConfigurationOperationRequest
{
    public required XAmzTargetSetRiskConfiguration XAmzTarget { get; init; }
}
