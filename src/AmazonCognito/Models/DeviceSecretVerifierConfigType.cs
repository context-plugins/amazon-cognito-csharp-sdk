using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record DeviceSecretVerifierConfigType
{
    /// <summary>
    /// A password verifier for a user's device. Used in SRP authentication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PasswordVerifier")]
    public string? PasswordVerifier { get; init; }

    /// <summary>
    /// The salt that you want to use in SRP authentication with the user's device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Salt")]
    public string? Salt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
