using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record SetPrincipalTagAttributeMapResponse
{
    /// <summary>
    /// The ID of the Identity Pool you want to set attribute mappings for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdentityPoolId")]
    public string? IdentityPoolId { get; init; }

    /// <summary>
    /// The provider name you want to use for attribute mappings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdentityProviderName")]
    public string? IdentityProviderName { get; init; }

    /// <summary>
    /// You can use this operation to select default (username and clientID) attribute mappings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseDefaults")]
    public bool? UseDefaults { get; init; }

    /// <summary>
    /// You can use this operation to add principal tags. The PrincipalTagsoperation enables you to reference user attributes in your IAM permissions policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrincipalTags")]
    public IReadOnlyDictionary<string, string>? PrincipalTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SetPrincipalTagAttributeMapResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IdentityPoolId.ValueEquals(other.IdentityPoolId)
            && IdentityProviderName.ValueEquals(other.IdentityProviderName)
            && UseDefaults.ValueEquals(other.UseDefaults)
            && PrincipalTags.ValueEquals(other.PrincipalTags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IdentityPoolId);
        hash.AddValue(IdentityProviderName);
        hash.AddValue(UseDefaults);
        hash.AddValue(PrincipalTags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
