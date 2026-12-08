using AmazonCognito.Models;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the SetCognitoEvents operation.
/// </summary>
public sealed record SetCognitoEventsRequest
{
    /// <summary>
    /// The Cognito Identity Pool to use when configuring Cognito Events
    /// </summary>
    public required string IdentityPoolId { get; init; }

    public IdentitypoolsEventsRequest? Body { get; init; }
}
