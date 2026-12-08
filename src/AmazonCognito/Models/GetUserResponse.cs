using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record GetUserResponse
{
    /// <summary>
    /// The name of the user that you requested.
    /// </summary>
    [JsonPropertyName("Username")]
    public required string Username
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of name-value pairs representing user attributes. Custom attributes are prepended with the custom: prefix.
    /// </summary>
    [JsonPropertyName("UserAttributes")]
    public required IReadOnlyList<AttributeType> UserAttributes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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

    public virtual bool Equals(GetUserResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Username.ValueEquals(other.Username)
            && UserAttributes.ValueEquals(other.UserAttributes)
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
        hash.AddValue(MfaOptions);
        hash.AddValue(PreferredMfaSetting);
        hash.AddValue(UserMfaSettingList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
