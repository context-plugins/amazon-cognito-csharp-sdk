using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentityProvider;

/// <summary>
/// The inputs of the CreateUserImportJob operation.
/// </summary>
public sealed record CreateUserImportJobOperationRequest
{
    public required XAmzTargetCreateUserImportJob XAmzTarget { get; init; }
}
