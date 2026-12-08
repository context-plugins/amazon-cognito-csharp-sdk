using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record DescribeIdentityInput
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
