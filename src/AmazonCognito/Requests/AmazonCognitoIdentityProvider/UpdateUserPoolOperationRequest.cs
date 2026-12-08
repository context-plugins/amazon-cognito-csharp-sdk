using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the UpdateUserPool operation.
/// </summary>
public sealed record UpdateUserPoolOperationRequest
{
    public required XAmzTargetUpdateUserPool XAmzTarget { get; init; }
}
