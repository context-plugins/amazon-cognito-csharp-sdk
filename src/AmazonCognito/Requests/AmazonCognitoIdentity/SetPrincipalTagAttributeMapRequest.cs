using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentity;

/// <summary>
/// The inputs of the SetPrincipalTagAttributeMap operation.
/// </summary>
public sealed record SetPrincipalTagAttributeMapRequest
{
    public required XAmzTargetSetPrincipalTagAttributeMap XAmzTarget { get; init; }
}
