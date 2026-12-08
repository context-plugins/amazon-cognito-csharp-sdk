using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record AccountTakeoverRiskConfigurationType
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotifyConfiguration")]
    public NotifyConfigurationType? NotifyConfiguration { get; init; }

    [JsonPropertyName("Actions")]
    public required AccountTakeoverActionsType Actions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
