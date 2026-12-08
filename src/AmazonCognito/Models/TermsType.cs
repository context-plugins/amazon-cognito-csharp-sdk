using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record TermsType
{
    /// <summary>
    /// The ID of the terms documents.
    /// </summary>
    [JsonPropertyName("TermsId")]
    public required string TermsId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the user pool that contains the terms documents.
    /// </summary>
    [JsonPropertyName("UserPoolId")]
    public required string UserPoolId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the app client that the terms documents are assigned to.
    /// </summary>
    [JsonPropertyName("ClientId")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type and friendly name of the terms documents.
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
    [JsonPropertyName("TermsSource")]
    public string TermsSource { get; } = "LINK";

    /// <summary>
    /// This parameter is reserved for future use and currently accepts one value.
    /// </summary>
    [JsonPropertyName("Enforcement")]
    public string Enforcement { get; } = "NONE";

    /// <summary>
    /// A map of URLs to languages. For each localized language that will view the requested TermsName, assign a URL. A selection of cognito:default displays for all languages that don't have a language-specific URL. For example, "cognito:default": "https://terms.example.com", "cognito:spanish": "https://terms.example.com/es".
    /// </summary>
    [JsonPropertyName("Links")]
    public required IReadOnlyDictionary<string, string> Links
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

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

    public virtual bool Equals(TermsType? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TermsId.ValueEquals(other.TermsId)
            && UserPoolId.ValueEquals(other.UserPoolId)
            && ClientId.ValueEquals(other.ClientId)
            && TermsName.ValueEquals(other.TermsName)
            && TermsSource.ValueEquals(other.TermsSource)
            && Enforcement.ValueEquals(other.Enforcement)
            && Links.ValueEquals(other.Links)
            && CreationDate.ValueEquals(other.CreationDate)
            && LastModifiedDate.ValueEquals(other.LastModifiedDate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TermsId);
        hash.AddValue(UserPoolId);
        hash.AddValue(ClientId);
        hash.AddValue(TermsName);
        hash.AddValue(TermsSource);
        hash.AddValue(Enforcement);
        hash.AddValue(Links);
        hash.AddValue(CreationDate);
        hash.AddValue(LastModifiedDate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
