using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;
using AmazonCognito.Models.Enums;

namespace AmazonCognito.Models;

public record AdminGetUserResponse
{
    /// <summary>
    /// The username of the user that you requested.
    /// </summary>
    [JsonPropertyName("Username")]
    public required string Username
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of name-value pairs of user attributes and their values, for example "email": "testuser@example.com".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserAttributes")]
    public IReadOnlyList<AttributeType>? UserAttributes { get; init; }

    /// <summary>
    /// The date and time when the item was created. Amazon Cognito returns this timestamp in UNIX epoch time format. Your SDK might render the output in a human-readable format like ISO 8601 or a Java Date object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserCreateDate")]
    public DateTimeOffset? UserCreateDate { get; init; }

    /// <summary>
    /// The date and time when the item was modified. Amazon Cognito returns this timestamp in UNIX epoch time format. Your SDK might render the output in a human-readable format like ISO 8601 or a Java Date object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserLastModifiedDate")]
    public DateTimeOffset? UserLastModifiedDate { get; init; }

    /// <summary>
    /// Indicates whether the user is activated for sign-in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// The user's status. Can be one of the following: UNCONFIRMED - User has been created but not confirmed. CONFIRMED - User has been confirmed. UNKNOWN - User status isn't known. RESET_REQUIRED - User is confirmed, but the user must request a code and reset their password before they can sign in. FORCE_CHANGE_PASSWORD - The user is confirmed and the user can sign in using a temporary password, but on first sign-in, the user must change their password to a new value before doing anything else. EXTERNAL_PROVIDER - The user signed in with a third-party identity provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserStatus")]
    public UserStatusAdminGetUserResponse? UserStatus { get; init; }

    /// <summary>
    /// This response parameter is no longer supported. It provides information only about SMS MFA configurations. It doesn't provide information about time-based one-time password (TOTP) software token MFA configurations. To look up information about either type of MFA configuration, use UserMFASettingList instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MFAOptions")]
    public IReadOnlyList<MfaOptionType>? MfaOptions { get; init; }

    /// <summary>
    /// The user's preferred MFA. Users can prefer SMS message, email message, or TOTP MFA.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredMfaSetting")]
    public string? PreferredMfaSetting { get; init; }

    /// <summary>
    /// The MFA options that are activated for the user. The possible values in this list are SMS_MFA, EMAIL_OTP, and SOFTWARE_TOKEN_MFA.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserMFASettingList")]
    public IReadOnlyList<string>? UserMfaSettingList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AdminGetUserResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Username.ValueEquals(other.Username)
            && UserAttributes.ValueEquals(other.UserAttributes)
            && UserCreateDate.ValueEquals(other.UserCreateDate)
            && UserLastModifiedDate.ValueEquals(other.UserLastModifiedDate)
            && Enabled.ValueEquals(other.Enabled)
            && UserStatus.ValueEquals(other.UserStatus)
            && MfaOptions.ValueEquals(other.MfaOptions)
            && PreferredMfaSetting.ValueEquals(other.PreferredMfaSetting)
            && UserMfaSettingList.ValueEquals(other.UserMfaSettingList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Username);
        hash.AddValue(UserAttributes);
        hash.AddValue(UserCreateDate);
        hash.AddValue(UserLastModifiedDate);
        hash.AddValue(Enabled);
        hash.AddValue(UserStatus);
        hash.AddValue(MfaOptions);
        hash.AddValue(PreferredMfaSetting);
        hash.AddValue(UserMfaSettingList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
