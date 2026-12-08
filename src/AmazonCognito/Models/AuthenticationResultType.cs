using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record AuthenticationResultType
{
    /// <summary>
    /// Your user's access token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessToken")]
    public string? AccessToken { get; init; }

    /// <summary>
    /// The expiration period of the authentication result in seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpiresIn")]
    public int? ExpiresIn { get; init; }

    /// <summary>
    /// The intended use of the token, for example Bearer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TokenType")]
    public string? TokenType { get; init; }

    /// <summary>
    /// Your user's refresh token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RefreshToken")]
    public string? RefreshToken { get; init; }

    /// <summary>
    /// Your user's ID token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdToken")]
    public string? IdToken { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NewDeviceMetadata")]
    public NewDeviceMetadataType? NewDeviceMetadata { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
