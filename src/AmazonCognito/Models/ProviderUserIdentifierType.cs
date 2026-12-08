using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record ProviderUserIdentifierType
{
    /// <summary>
    /// The name of the provider, such as Facebook, Google, or Login with Amazon.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProviderName")]
    public string? ProviderName { get; init; }

    /// <summary>
    /// The name of the provider attribute to link to, such as NameID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProviderAttributeName")]
    public string? ProviderAttributeName { get; init; }

    /// <summary>
    /// The value of the provider attribute to link to, such as xxxxx_account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProviderAttributeValue")]
    public string? ProviderAttributeValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
