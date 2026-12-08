using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record TermsDescriptionType
{
    /// <summary>
    /// The ID of the requested terms documents.
    /// </summary>
    [JsonPropertyName("TermsId")]
    public required string TermsId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type and friendly name of the requested terms documents.
    /// </summary>
    [JsonPropertyName("TermsName")]
    public required string TermsName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// This parameter is reserved for future use and currently accepts one value.
    /// </summary>
    [JsonPropertyName("Enforcement")]
    public string Enforcement { get; } = "NONE";

    /// <summary>
    /// The date and time when the item was created. Amazon Cognito returns this timestamp in UNIX epoch time format. Your SDK might render the output in a human-readable format like ISO 8601 or a Java Date object.
    /// </summary>
    [JsonPropertyName("CreationDate")]
    public required DateTimeOffset CreationDate { get; init; }

    /// <summary>
    /// The date and time when the item was modified. Amazon Cognito returns this timestamp in UNIX epoch time format. Your SDK might render the output in a human-readable format like ISO 8601 or a Java Date object.
    /// </summary>
    [JsonPropertyName("LastModifiedDate")]
    public required DateTimeOffset LastModifiedDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
