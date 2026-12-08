using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record DescribeTermsByClientRequest
{
    /// <summary>
    /// The ID of the app client that the terms documents are associated with.
    /// </summary>
    [JsonPropertyName("ClientId")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the user pool that contains the terms documents that you want to describe.
    /// </summary>
    [JsonPropertyName("UserPoolId")]
    public required string UserPoolId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the terms documents that you want to describe.
    /// </summary>
    [JsonPropertyName("TermsName")]
    public required string TermsName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
