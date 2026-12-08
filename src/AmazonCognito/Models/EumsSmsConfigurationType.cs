using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record EumsSmsConfigurationType
{
    /// <summary>
    /// The ARN of the IAM role that Amazon Cognito assumes to send SMS messages through Amazon Web Services End User Messaging SMS. The role must grant permission to call the sms-voice:SendTextMessage operation.
    /// </summary>
    [JsonPropertyName("CallerArn")]
    public required string CallerArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The external ID that Amazon Cognito includes when it assumes the CallerArn role. Use this value as a condition in the role trust policy to prevent the confused deputy problem.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExternalId")]
    public string? ExternalId { get; init; }

    /// <summary>
    /// The origination identity that Amazon Web Services End User Messaging SMS uses to send messages to your users. This value can be one of the following: A phone number – A long code, toll-free number, or short code that is assigned to your account. A sender ID – An alphabetic name that identifies the message sender in supported countries. A phone pool – A group of phone numbers that Amazon Web Services End User Messaging SMS selects from when it sends messages. You can provide an E.164 phone number or the ARN of the phone number, sender ID, or phone pool. Amazon Web Services End User Messaging SM
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OriginationIdentity")]
    public string? OriginationIdentity { get; init; }

    /// <summary>
    /// The name of the Amazon Web Services End User Messaging SMS configuration set that Amazon Cognito applies to messages, for logging and event destinations. If you omit this member, Amazon Cognito sends messages without applying a configuration set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConfigurationSetName")]
    public string? ConfigurationSetName { get; init; }

    /// <summary>
    /// The principal entity ID required by India's Distributed Ledger Technology (DLT) regulations for SMS messages.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InEntityId")]
    public string? InEntityId { get; init; }

    /// <summary>
    /// The registered template ID for the message template required by India's DLT regulations for SMS messages.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InTemplateId")]
    public string? InTemplateId { get; init; }

    /// <summary>
    /// The Amazon Web Services Region of the Amazon Web Services End User Messaging SMS resources that Amazon Cognito uses to send messages. Amazon Web Services End User Messaging SMS must be available in your user pool's Region. If you omit this parameter, Amazon Cognito uses the same Region as your user pool. You can also set this parameter to your user pool's Region explicitly. Amazon Cognito rejects any other value with an InvalidParameterException.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Region")]
    public string? Region { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
