namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the GetIdentityPoolConfiguration operation.
/// </summary>
public sealed record GetIdentityPoolConfigurationRequest
{
    /// <summary>
    /// A name-spaced GUID (for example, us-east-1:23EC4050-6AEA-7089-A2DD-08002EXAMPLE) created by Amazon Cognito. This is the ID of the pool for which to return a configuration.
    /// </summary>
    public required string IdentityPoolId { get; init; }
}
