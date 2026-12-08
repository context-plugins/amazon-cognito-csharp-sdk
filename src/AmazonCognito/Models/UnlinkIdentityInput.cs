using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record UnlinkIdentityInput
{
    /// <summary>
    /// A unique identifier in the format REGION:GUID.
    /// </summary>
    [JsonPropertyName("IdentityId")]
    public required string IdentityId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A set of optional name-value pairs that map provider names to provider tokens.
    /// </summary>
    [JsonPropertyName("Logins")]
    public required IReadOnlyDictionary<string, string> Logins
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Provider names to unlink from this identity.
    /// </summary>
    [JsonPropertyName("LoginsToRemove")]
    public required IReadOnlyList<string> LoginsToRemove
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UnlinkIdentityInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IdentityId.ValueEquals(other.IdentityId)
            && Logins.ValueEquals(other.Logins)
            && LoginsToRemove.ValueEquals(other.LoginsToRemove)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IdentityId);
        hash.AddValue(Logins);
        hash.AddValue(LoginsToRemove);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
