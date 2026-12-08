using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the UpdateUserPoolClient operation.
/// </summary>
public sealed record UpdateUserPoolClientOperationRequest
{
    public required XAmzTargetUpdateUserPoolClient XAmzTarget { get; init; }
}
