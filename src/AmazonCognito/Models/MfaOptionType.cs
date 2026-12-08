using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;
using AmazonCognito.Models.Enums;

namespace AmazonCognito.Models;

public record MfaOptionType
{
    /// <summary>
    /// The delivery medium to send the MFA code. You can use this parameter to set only the SMS delivery medium value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeliveryMedium")]
    public DeliveryMedium? DeliveryMedium { get; init; }

    /// <summary>
    /// The attribute name of the MFA option type. The only valid value is phone_number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttributeName")]
    public string? AttributeName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
