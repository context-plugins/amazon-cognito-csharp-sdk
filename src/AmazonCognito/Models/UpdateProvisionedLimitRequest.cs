using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record UpdateProvisionedLimitRequest
{
    [JsonPropertyName("LimitDefinition")]
    public required LimitDefinitionType LimitDefinition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The provisioned rate to set, in requests per second (RPS).
    /// </summary>
    [JsonPropertyName("RequestedLimitValue")]
    public required int RequestedLimitValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
