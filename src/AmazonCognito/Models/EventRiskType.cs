using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;
using AmazonCognito.Models.Enums;

namespace AmazonCognito.Models;

public record EventRiskType
{
    /// <summary>
    /// The action taken by adaptive authentication. If NoRisk, your user pool took no action. If AccountTakeover, your user pool applied the adaptive authentication automated response that you configured. If Block, your user pool prevented the attempt.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RiskDecision")]
    public RiskDecision? RiskDecision { get; init; }

    /// <summary>
    /// The risk level that adaptive authentication assessed for the authentication event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RiskLevel")]
    public RiskLevel? RiskLevel { get; init; }

    /// <summary>
    /// Indicates whether compromised credentials were detected during an authentication event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CompromisedCredentialsDetected")]
    public bool? CompromisedCredentialsDetected { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
