using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;
using AmazonCognito.Models.Enums;

namespace AmazonCognito.Models;

public record MappingRule
{
    /// <summary>
    /// The claim name that must be present in the token, for example, "isAdmin" or "paid".
    /// </summary>
    [JsonPropertyName("Claim")]
    public required string Claim
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The match condition that specifies how closely the claim value in the IdP token must match Value.
    /// </summary>
    [JsonPropertyName("MatchType")]
    public required MatchType MatchType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A brief string that the claim must match, for example, "paid" or "yes".
    /// </summary>
    [JsonPropertyName("Value")]
    public required string Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The role ARN.
    /// </summary>
    [JsonPropertyName("RoleARN")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
