using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.AmazonCognitoIdentity;

/// <summary>
/// The inputs of the LookupDeveloperIdentity operation.
/// </summary>
public sealed record LookupDeveloperIdentityRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
