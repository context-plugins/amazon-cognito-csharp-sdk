namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the SubscribeToDataset operation.
/// </summary>
public sealed record SubscribeToDatasetRequest
{
    /// <summary>
    /// A name-spaced GUID (for example, us-east-1:23EC4050-6AEA-7089-A2DD-08002EXAMPLE) created by Amazon Cognito. The ID of the pool to which the identity belongs.
    /// </summary>
    public required string IdentityPoolId { get; init; }

    /// <summary>
    /// Unique ID for this identity.
    /// </summary>
    public required string IdentityId { get; init; }

    /// <summary>
    /// The name of the dataset to subcribe to.
    /// </summary>
    public required string DatasetName { get; init; }

    /// <summary>
    /// The unique ID generated for this device by Cognito.
    /// </summary>
    public required string DeviceId { get; init; }
}
