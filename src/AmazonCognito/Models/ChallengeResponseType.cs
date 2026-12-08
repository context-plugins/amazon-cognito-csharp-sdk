using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;
using AmazonCognito.Models.Enums;

namespace AmazonCognito.Models;

public record ChallengeResponseType
{
    /// <summary>
    /// The type of challenge that your previous authentication request returned in the parameter ChallengeName, for example SMS_MFA.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChallengeName")]
    public ChallengeNameChallengeResponseType? ChallengeName { get; init; }

    /// <summary>
    /// The set of key-value pairs that provides a response to the requested challenge.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChallengeResponse")]
    public ChallengeResponse? ChallengeResponse { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
