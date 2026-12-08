using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record AnalyticsMetadataType
{
    /// <summary>
    /// The endpoint ID. Information that you want to pass to Amazon Pinpoint about where to send notifications.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnalyticsEndpointId")]
    public string? AnalyticsEndpointId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
