namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the DescribeIdentityUsage operation.
/// </summary>
public sealed record DescribeIdentityUsageRequest
{
    /// <summary>
    /// A name-spaced GUID (for example, us-east-1:23EC4050-6AEA-7089-A2DD-08002EXAMPLE) created by Amazon Cognito. GUID generation is unique within a region.
    /// </summary>
    public required string IdentityPoolId { get; init; }

    /// <summary>
    /// A name-spaced GUID (for example, us-east-1:23EC4050-6AEA-7089-A2DD-08002EXAMPLE) created by Amazon Cognito. GUID generation is unique within a region.
    /// </summary>
    public required string IdentityId { get; init; }
}
