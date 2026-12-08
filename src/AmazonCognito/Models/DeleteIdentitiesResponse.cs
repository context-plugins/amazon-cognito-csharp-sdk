using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record DeleteIdentitiesResponse
{
    /// <summary>
    /// An array of UnprocessedIdentityId objects, each of which contains an ErrorCode and IdentityId.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnprocessedIdentityIds")]
    public IReadOnlyList<UnprocessedIdentityId>? UnprocessedIdentityIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeleteIdentitiesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UnprocessedIdentityIds.ValueEquals(other.UnprocessedIdentityIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(UnprocessedIdentityIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
