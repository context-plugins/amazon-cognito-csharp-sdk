using AmazonCognito.Models;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the RegisterDevice operation.
/// </summary>
public sealed record RegisterDeviceRequest
{
    /// <summary>
    /// A name-spaced GUID (for example, us-east-1:23EC4050-6AEA-7089-A2DD-08002EXAMPLE) created by Amazon Cognito. Here, the ID of the pool that the identity belongs to.
    /// </summary>
    public required string IdentityPoolId { get; init; }

    /// <summary>
    /// The unique ID for this identity.
    /// </summary>
    public required string IdentityId { get; init; }

    public IdentitypoolsIdentityDeviceRequest? Body { get; init; }
}
