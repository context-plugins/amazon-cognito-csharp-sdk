namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the GetCognitoEvents operation.
/// </summary>
public sealed record GetCognitoEventsRequest
{
    /// <summary>
    /// The Cognito Identity Pool ID for the request
    /// </summary>
    public required string IdentityPoolId { get; init; }
}
