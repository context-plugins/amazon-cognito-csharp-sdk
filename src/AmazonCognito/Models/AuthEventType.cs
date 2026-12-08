using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;
using AmazonCognito.Models.Enums;

namespace AmazonCognito.Models;

public record AuthEventType
{
    /// <summary>
    /// The event ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventId")]
    public string? EventId { get; init; }

    /// <summary>
    /// The type of authentication event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventType")]
    public EventType? EventType { get; init; }

    /// <summary>
    /// The date and time when the item was created. Amazon Cognito returns this timestamp in UNIX epoch time format. Your SDK might render the output in a human-readable format like ISO 8601 or a Java Date object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationDate")]
    public DateTimeOffset? CreationDate { get; init; }

    /// <summary>
    /// The event response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventResponse")]
    public EventResponse? EventResponse { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventRisk")]
    public EventRiskType? EventRisk { get; init; }

    /// <summary>
    /// A list of the challenges that the user was requested to answer, for example Password, and the result, for example Success.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChallengeResponses")]
    public IReadOnlyList<ChallengeResponseType>? ChallengeResponses { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventContextData")]
    public EventContextDataType? EventContextData { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventFeedback")]
    public EventFeedbackType? EventFeedback { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AuthEventType? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventId.ValueEquals(other.EventId)
            && EventType.ValueEquals(other.EventType)
            && CreationDate.ValueEquals(other.CreationDate)
            && EventResponse.ValueEquals(other.EventResponse)
            && EventRisk.ValueEquals(other.EventRisk)
            && ChallengeResponses.ValueEquals(other.ChallengeResponses)
            && EventContextData.ValueEquals(other.EventContextData)
            && EventFeedback.ValueEquals(other.EventFeedback)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventId);
        hash.AddValue(EventType);
        hash.AddValue(CreationDate);
        hash.AddValue(EventResponse);
        hash.AddValue(EventRisk);
        hash.AddValue(ChallengeResponses);
        hash.AddValue(EventContextData);
        hash.AddValue(EventFeedback);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
