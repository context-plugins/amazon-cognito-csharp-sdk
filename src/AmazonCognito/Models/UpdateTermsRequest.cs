using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;
using AmazonCognito.Models.Enums;

namespace AmazonCognito.Models;

public record UpdateTermsRequest
{
    /// <summary>
    /// The ID of the terms document that you want to update.
    /// </summary>
    [JsonPropertyName("TermsId")]
    public required string TermsId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the user pool that contains the terms that you want to update.
    /// </summary>
    [JsonPropertyName("UserPoolId")]
    public required string UserPoolId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The new name that you want to apply to the requested terms documents.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TermsName")]
    public string? TermsName { get; init; }

    /// <summary>
    /// This parameter is reserved for future use and currently accepts only one value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TermsSource")]
    public TermsSource? TermsSource { get; init; }

    /// <summary>
    /// This parameter is reserved for future use and currently accepts only one value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Enforcement")]
    public Enforcement? Enforcement { get; init; }

    /// <summary>
    /// A map of URLs to languages. For each localized language that will view the requested TermsName, assign a URL. A selection of cognito:default displays for all languages that don't have a language-specific URL. For example, "cognito:default": "https://terms.example.com", "cognito:spanish": "https://terms.example.com/es".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Links")]
    public IReadOnlyDictionary<string, string>? Links
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateTermsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TermsId.ValueEquals(other.TermsId)
            && UserPoolId.ValueEquals(other.UserPoolId)
            && TermsName.ValueEquals(other.TermsName)
            && TermsSource.ValueEquals(other.TermsSource)
            && Enforcement.ValueEquals(other.Enforcement)
            && Links.ValueEquals(other.Links)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TermsId);
        hash.AddValue(UserPoolId);
        hash.AddValue(TermsName);
        hash.AddValue(TermsSource);
        hash.AddValue(Enforcement);
        hash.AddValue(Links);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
