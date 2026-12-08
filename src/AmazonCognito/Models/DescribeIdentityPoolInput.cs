using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record DescribeIdentityPoolInput
{
    /// <summary>
    /// An identity pool ID in the format REGION:GUID.
    /// </summary>
    [JsonPropertyName("IdentityPoolId")]
    public required string IdentityPoolId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
