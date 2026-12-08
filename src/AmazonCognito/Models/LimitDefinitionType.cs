using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record LimitDefinitionType
{
    /// <summary>
    /// The class of the limit. For API rate limits, this is API_CATEGORY.
    /// </summary>
    [JsonPropertyName("LimitClass")]
    public string LimitClass { get; } = "API_CATEGORY";

    /// <summary>
    /// The attributes that identify the specific limit. For API rate limits, specify the Category key with a value like UserAuthentication or UserCreation.
    /// </summary>
    [JsonPropertyName("Attributes")]
    public required IReadOnlyDictionary<string, string> Attributes
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LimitDefinitionType? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LimitClass.ValueEquals(other.LimitClass)
            && Attributes.ValueEquals(other.Attributes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LimitClass);
        hash.AddValue(Attributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
