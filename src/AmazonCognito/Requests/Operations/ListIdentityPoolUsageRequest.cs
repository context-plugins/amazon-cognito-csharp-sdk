namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the ListIdentityPoolUsage operation.
/// </summary>
public sealed record ListIdentityPoolUsageRequest
{
    /// <summary>
    /// A pagination token for obtaining the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to be returned.
    /// </summary>
    public int? MaxResults { get; init; }
}
