using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;
using AmazonCognito.Models.Enums;

namespace AmazonCognito.Models;

public record AdminGetUserAuthFactorsResponse
{
    /// <summary>
    /// The name of the user who is eligible for the authentication factors in the response.
    /// </summary>
    [JsonPropertyName("Username")]
    public required string Username
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The challenge method that Amazon Cognito returns to the user in response to sign-in requests. Users can prefer SMS message, email message, or TOTP MFA.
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

    /// <summary>
    /// The authentication types that are available to the user with USER_AUTH sign-in, for example ["PASSWORD", "WEB_AUTHN"]. PASSWORD can only be used as a first authentication factor. SOFTWARE_TOKEN can only be used as an MFA factor. EMAIL_OTP, SMS_OTP, and WEB_AUTHN can be used as either a first authentication factor or an MFA factor. WEB_AUTHN is available as an MFA factor only when passkey MFA is enabled at the user pool level.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConfiguredUserAuthFactors")]
    public IReadOnlyList<ConfiguredUserAuthFactor>? ConfiguredUserAuthFactors { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AdminGetUserAuthFactorsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Username.ValueEquals(other.Username)
            && PreferredMfaSetting.ValueEquals(other.PreferredMfaSetting)
            && UserMfaSettingList.ValueEquals(other.UserMfaSettingList)
            && ConfiguredUserAuthFactors.ValueEquals(other.ConfiguredUserAuthFactors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Username);
        hash.AddValue(PreferredMfaSetting);
        hash.AddValue(UserMfaSettingList);
        hash.AddValue(ConfiguredUserAuthFactors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
