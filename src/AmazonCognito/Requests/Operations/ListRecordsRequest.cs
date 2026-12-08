namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the ListRecords operation.
/// </summary>
public sealed record ListRecordsRequest
{
    /// <summary>
    /// A name-spaced GUID (for example, us-east-1:23EC4050-6AEA-7089-A2DD-08002EXAMPLE) created by Amazon Cognito. GUID generation is unique within a region.
    /// </summary>
    public required string IdentityPoolId { get; init; }

    /// <summary>
    /// A name-spaced GUID (for example, us-east-1:23EC4050-6AEA-7089-A2DD-08002EXAMPLE) created by Amazon Cognito. GUID generation is unique within a region.
    /// </summary>
    public required string IdentityId { get; init; }

    /// <summary>
    /// A string of up to 128 characters. Allowed characters are a-z, A-Z, 0-9, '_' (underscore), '-' (dash), and '.' (dot).
    /// </summary>
    public required string DatasetName { get; init; }

    /// <summary>
    /// The last server sync count for this record.
    /// </summary>
    public int? LastSyncCount { get; init; }

    /// <summary>
    /// A pagination token for obtaining the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to be returned.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token containing a session ID, identity ID, and expiration.
    /// </summary>
    public string? SyncSessionToken { get; init; }
}
