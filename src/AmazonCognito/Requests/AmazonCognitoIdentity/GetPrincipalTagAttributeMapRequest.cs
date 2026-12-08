using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentity;

/// <summary>
/// The inputs of the GetPrincipalTagAttributeMap operation.
/// </summary>
public sealed record GetPrincipalTagAttributeMapRequest
{
    public required XAmzTargetGetPrincipalTagAttributeMap XAmzTarget { get; init; }
}
