using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record GetPrincipalTagAttributeMapInput
{
    /// <summary>
    /// You can use this operation to get the ID of the Identity Pool you setup attribute mappings for.
    /// </summary>
    [JsonPropertyName("IdentityPoolId")]
    public required string IdentityPoolId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// You can use this operation to get the provider name.
    /// </summary>
    [JsonPropertyName("IdentityProviderName")]
    public required string IdentityProviderName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
