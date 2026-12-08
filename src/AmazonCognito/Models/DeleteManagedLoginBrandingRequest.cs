using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record DeleteManagedLoginBrandingRequest
{
    /// <summary>
    /// The ID of the managed login branding style that you want to delete.
    /// </summary>
    [JsonPropertyName("ManagedLoginBrandingId")]
    public required string ManagedLoginBrandingId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the user pool that contains the managed login branding style that you want to delete.
    /// </summary>
    [JsonPropertyName("UserPoolId")]
    public required string UserPoolId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
