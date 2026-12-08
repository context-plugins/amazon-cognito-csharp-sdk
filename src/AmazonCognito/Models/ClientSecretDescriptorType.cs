using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record ClientSecretDescriptorType
{
    /// <summary>
    /// The unique identifier for the client secret. This identifier follows the format --.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientSecretId")]
    public string? ClientSecretId { get; init; }

    /// <summary>
    /// The actual secret value. This is only returned when creating a new secret and only if Amazon Cognito generated the secret. For custom secrets that you provide, this field is not included in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientSecretValue")]
    public string? ClientSecretValue { get; init; }

    /// <summary>
    /// The date and time when the client secret was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientSecretCreateDate")]
    public DateTimeOffset? ClientSecretCreateDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
