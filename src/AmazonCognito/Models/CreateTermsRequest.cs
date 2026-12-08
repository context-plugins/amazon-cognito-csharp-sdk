using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record CreateTermsRequest
{
    /// <summary>
    /// The ID of the user pool where you want to create terms documents.
    /// </summary>
    [JsonPropertyName("UserPoolId")]
    public required string UserPoolId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the app client where you want to create terms documents. Must be an app client in the requested user pool.
    /// </summary>
    [JsonPropertyName("ClientId")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A friendly name for the document that you want to create in the current request. Must begin with terms-of-use or privacy-policy as identification of the document type. Provide URLs for both terms-of-use and privacy-policy in separate requests.
    /// </summary>
    [JsonPropertyName("TermsName")]
    public required string TermsName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// This parameter is reserved for future use and currently accepts only one value.
    /// </summary>
    [JsonPropertyName("TermsSource")]
    public string TermsSource { get; } = "LINK";

    /// <summary>
    /// This parameter is reserved for future use and currently accepts only one value.
    /// </summary>
    [JsonPropertyName("Enforcement")]
    public string Enforcement { get; } = "NONE";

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

    public virtual bool Equals(CreateTermsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UserPoolId.ValueEquals(other.UserPoolId)
            && ClientId.ValueEquals(other.ClientId)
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
        hash.AddValue(UserPoolId);
        hash.AddValue(ClientId);
        hash.AddValue(TermsName);
        hash.AddValue(TermsSource);
        hash.AddValue(Enforcement);
        hash.AddValue(Links);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
