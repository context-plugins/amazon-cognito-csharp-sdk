using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;
using AmazonCognito.Models.Enums;

namespace AmazonCognito.Models;

public record AdvancedSecurityAdditionalFlowsType
{
    /// <summary>
    /// The operating mode of threat protection in custom authentication with Custom authentication challenge Lambda triggers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomAuthMode")]
    public CustomAuthMode? CustomAuthMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
