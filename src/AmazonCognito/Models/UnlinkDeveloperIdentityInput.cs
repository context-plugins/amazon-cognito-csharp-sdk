using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record UnlinkDeveloperIdentityInput
{
    /// <summary>
    /// A unique identifier in the format REGION:GUID.
    /// </summary>
    [JsonPropertyName("IdentityId")]
    public required string IdentityId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An identity pool ID in the format REGION:GUID.
    /// </summary>
    [JsonPropertyName("IdentityPoolId")]
    public required string IdentityPoolId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The "domain" by which Cognito will refer to your users.
    /// </summary>
    [JsonPropertyName("DeveloperProviderName")]
    public required string DeveloperProviderName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique ID used by your backend authentication process to identify a user.
    /// </summary>
    [JsonPropertyName("DeveloperUserIdentifier")]
    public required string DeveloperUserIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
