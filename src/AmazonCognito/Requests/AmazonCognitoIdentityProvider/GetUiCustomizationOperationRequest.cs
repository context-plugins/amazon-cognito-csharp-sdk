using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the GetUiCustomization operation.
/// </summary>
public sealed record GetUiCustomizationOperationRequest
{
    public required XAmzTargetGetUiCustomization XAmzTarget { get; init; }
}
