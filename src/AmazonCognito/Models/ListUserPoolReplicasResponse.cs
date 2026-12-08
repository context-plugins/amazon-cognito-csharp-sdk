using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record ListUserPoolReplicasResponse
{
    /// <summary>
    /// A list of user pool replicas, including information about their status, role, and Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserPoolReplicas")]
    public IReadOnlyList<UserPoolReplicaType>? UserPoolReplicas { get; init; }

    /// <summary>
    /// A pagination token for retrieving the next page of results. If this value is null, there are no more results to retrieve.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListUserPoolReplicasResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UserPoolReplicas.ValueEquals(other.UserPoolReplicas)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(UserPoolReplicas);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
