using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record RiskExceptionConfigurationType
{
    /// <summary>
    /// An always-block IP address list. Overrides the risk decision and always blocks authentication requests. This parameter is displayed and set in CIDR notation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockedIPRangeList")]
    public IReadOnlyList<string>? BlockedIpRangeList { get; init; }

    /// <summary>
    /// An always-allow IP address list. Risk detection isn't performed on the IP addresses in this range list. This parameter is displayed and set in CIDR notation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SkippedIPRangeList")]
    public IReadOnlyList<string>? SkippedIpRangeList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RiskExceptionConfigurationType? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BlockedIpRangeList.ValueEquals(other.BlockedIpRangeList)
            && SkippedIpRangeList.ValueEquals(other.SkippedIpRangeList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BlockedIpRangeList);
        hash.AddValue(SkippedIpRangeList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
