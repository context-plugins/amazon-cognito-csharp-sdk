using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record LogDeliveryConfigurationType
{
    /// <summary>
    /// The ID of the user pool where you configured logging.
    /// </summary>
    [JsonPropertyName("UserPoolId")]
    public required string UserPoolId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A logging destination of a user pool. User pools can have multiple logging destinations for message-delivery and user-activity logs.
    /// </summary>
    [JsonPropertyName("LogConfigurations")]
    public required IReadOnlyList<LogConfigurationType> LogConfigurations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LogDeliveryConfigurationType? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UserPoolId.ValueEquals(other.UserPoolId)
            && LogConfigurations.ValueEquals(other.LogConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(UserPoolId);
        hash.AddValue(LogConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
