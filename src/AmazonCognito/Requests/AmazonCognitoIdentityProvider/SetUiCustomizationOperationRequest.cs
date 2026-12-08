using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the SetUiCustomization operation.
/// </summary>
public sealed record SetUiCustomizationOperationRequest
{
    public required XAmzTargetSetUiCustomization XAmzTarget { get; init; }
}
