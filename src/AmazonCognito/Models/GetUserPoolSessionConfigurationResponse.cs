using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;
using AmazonCognito.Models.Enums;

namespace AmazonCognito.Models;

public record GetUserPoolSessionConfigurationResponse
{
    /// <summary>
    /// The ID of the user pool that the session configuration applies to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserPoolId")]
    public string? UserPoolId { get; init; }

    /// <summary>
    /// Indicates whether session tracking is enabled for the user pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserSessionTracking")]
    public UserSessionTracking? UserSessionTracking { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TokenSession")]
    public UserPoolTokenSessionConfigType? TokenSession { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
