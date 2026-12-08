using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record PasswordPolicyType
{
    /// <summary>
    /// The minimum length of the password in the policy that you have set. This value can't be less than 6.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinimumLength")]
    public int? MinimumLength { get; init; }

    /// <summary>
    /// The requirement in a password policy that users must include at least one uppercase letter in their password.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequireUppercase")]
    public bool? RequireUppercase { get; init; }

    /// <summary>
    /// The requirement in a password policy that users must include at least one lowercase letter in their password.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequireLowercase")]
    public bool? RequireLowercase { get; init; }

    /// <summary>
    /// The requirement in a password policy that users must include at least one number in their password.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequireNumbers")]
    public bool? RequireNumbers { get; init; }

    /// <summary>
    /// The requirement in a password policy that users must include at least one symbol in their password.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequireSymbols")]
    public bool? RequireSymbols { get; init; }

    /// <summary>
    /// The number of previous passwords that you want Amazon Cognito to restrict each user from reusing. Users can't set a password that matches any of n previous passwords, where n is the value of PasswordHistorySize.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PasswordHistorySize")]
    public int? PasswordHistorySize { get; init; }

    /// <summary>
    /// The number of days a temporary password is valid in the password policy. If the user doesn't sign in during this time, an administrator must reset their password. Defaults to 7. If you submit a value of 0, Amazon Cognito treats it as a null value and sets TemporaryPasswordValidityDays to its default value. When you set TemporaryPasswordValidityDays for a user pool, you can no longer set a value for the legacy UnusedAccountValidityDays parameter in that user pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TemporaryPasswordValidityDays")]
    public int? TemporaryPasswordValidityDays { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
