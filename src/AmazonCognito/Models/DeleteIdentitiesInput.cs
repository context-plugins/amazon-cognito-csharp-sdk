using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record DeleteIdentitiesInput
{
    /// <summary>
    /// A list of 1-60 identities that you want to delete.
    /// </summary>
    [JsonPropertyName("IdentityIdsToDelete")]
    public required IReadOnlyList<string> IdentityIdsToDelete
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeleteIdentitiesInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IdentityIdsToDelete.ValueEquals(other.IdentityIdsToDelete)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IdentityIdsToDelete);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
