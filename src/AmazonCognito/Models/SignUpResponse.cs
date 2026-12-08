using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record SignUpResponse
{
    /// <summary>
    /// Indicates whether the user was automatically confirmed. You can auto-confirm users with a pre sign-up Lambda trigger.
    /// </summary>
    [JsonPropertyName("UserConfirmed")]
    public required bool UserConfirmed { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CodeDeliveryDetails")]
    public CodeDeliveryDetailsType? CodeDeliveryDetails { get; init; }

    /// <summary>
    /// The unique identifier of the new user, for example a1b2c3d4-5678-90ab-cdef-EXAMPLE11111.
    /// </summary>
    [JsonPropertyName("UserSub")]
    public required string UserSub
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A session Id that you can pass to ConfirmSignUp when you want to immediately sign in your user with the USER_AUTH flow after they complete sign-up.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Session")]
    public string? Session { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
