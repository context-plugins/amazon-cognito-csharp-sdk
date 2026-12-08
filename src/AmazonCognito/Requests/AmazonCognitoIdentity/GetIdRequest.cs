using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentity;

/// <summary>
/// The inputs of the GetId operation.
/// </summary>
public sealed record GetIdRequest
{
    public required XAmzTargetGetId XAmzTarget { get; init; }
}
