using AmazonCognito.Models;

namespace AmazonCognito.Requests.Datasets;

/// <summary>
/// The inputs of the UpdateRecords operation.
/// </summary>
public sealed record UpdateRecordsRequest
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
    /// Intended to supply a device ID that will populate the lastModifiedBy field referenced in other methods. The ClientContext field is not yet implemented.
    /// </summary>
    public string? XAmzClientContext { get; init; }

    public IdentitypoolsIdentitiesDatasetsDatasetNameRequest? Body { get; init; }
}
