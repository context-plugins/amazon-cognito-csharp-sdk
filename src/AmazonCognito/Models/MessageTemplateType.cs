using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record MessageTemplateType
{
    /// <summary>
    /// The message template for SMS messages.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SMSMessage")]
    public string? SmsMessage { get; init; }

    /// <summary>
    /// The message template for email messages. EmailMessage is allowed only if EmailSendingAccount is DEVELOPER.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmailMessage")]
    public string? EmailMessage { get; init; }

    /// <summary>
    /// The subject line for email messages. EmailSubject is allowed only if EmailSendingAccount is DEVELOPER.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmailSubject")]
    public string? EmailSubject { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
