using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record LimitType
{
    [JsonPropertyName("LimitDefinition")]
    public required LimitDefinitionType LimitDefinition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The provisioned limit value, in requests per second (RPS). This is the rate that Amazon Cognito currently enforces for your account.
    /// </summary>
    [JsonPropertyName("ProvisionedLimitValue")]
    public required int ProvisionedLimitValue { get; init; }

    /// <summary>
    /// The default (free) limit value, in requests per second (RPS). This is the rate included at no additional cost.
    /// </summary>
    [JsonPropertyName("FreeLimitValue")]
    public required int FreeLimitValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
