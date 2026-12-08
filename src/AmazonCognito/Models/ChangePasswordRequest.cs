using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record ChangePasswordRequest
{
    /// <summary>
    /// The user's previous password. Required if the user has a password. If the user has no password and only signs in with passwordless authentication options, you can omit this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreviousPassword")]
    public string? PreviousPassword { get; init; }

    /// <summary>
    /// A new password that you prompted the user to enter in your application.
    /// </summary>
    [JsonPropertyName("ProposedPassword")]
    public required string ProposedPassword
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A valid access token that Amazon Cognito issued to the user whose password you want to change.
    /// </summary>
    [JsonPropertyName("AccessToken")]
    public required string AccessToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
