using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record AssociateSoftwareTokenResponse
{
    /// <summary>
    /// A unique generated shared secret code that is used by the TOTP algorithm to generate a one-time code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecretCode")]
    public string? SecretCode { get; init; }

    /// <summary>
    /// The session identifier that maintains the state of authentication requests and challenge responses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Session")]
    public string? Session { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
