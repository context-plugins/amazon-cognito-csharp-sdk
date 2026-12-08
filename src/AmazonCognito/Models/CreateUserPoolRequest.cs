using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;
using AmazonCognito.Models.Enums;

namespace AmazonCognito.Models;

public record CreateUserPoolRequest
{
    /// <summary>
    /// A friendly name for your user pool.
    /// </summary>
    [JsonPropertyName("PoolName")]
    public required string PoolName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Policies")]
    public UserPoolPolicyType? Policies { get; init; }

    /// <summary>
    /// When active, DeletionProtection prevents accidental deletion of your user pool. Before you can delete a user pool that you have protected against deletion, you must deactivate this feature. When you try to delete a protected user pool in a DeleteUserPool API request, Amazon Cognito returns an InvalidParameterException error. To delete a protected user pool, send a new DeleteUserPool request after you deactivate deletion protection in an UpdateUserPool API request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeletionProtection")]
    public DeletionProtection? DeletionProtection { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LambdaConfig")]
    public LambdaConfigType? LambdaConfig { get; init; }

    /// <summary>
    /// The attributes that you want your user pool to automatically verify. For more information, see Verifying contact information at sign-up.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoVerifiedAttributes")]
    public IReadOnlyList<AutoVerifiedAttribute>? AutoVerifiedAttributes { get; init; }

    /// <summary>
    /// Attributes supported as an alias for this user pool. For more information about alias attributes, see Customizing sign-in attributes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AliasAttributes")]
    public IReadOnlyList<AliasAttribute>? AliasAttributes { get; init; }

    /// <summary>
    /// Specifies whether a user can use an email address or phone number as a username when they sign up. For more information, see Customizing sign-in attributes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UsernameAttributes")]
    public IReadOnlyList<UsernameAttribute>? UsernameAttributes { get; init; }

    /// <summary>
    /// This parameter is no longer used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SmsVerificationMessage")]
    public string? SmsVerificationMessage { get; init; }

    /// <summary>
    /// This parameter is no longer used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmailVerificationMessage")]
    public string? EmailVerificationMessage { get; init; }

    /// <summary>
    /// This parameter is no longer used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmailVerificationSubject")]
    public string? EmailVerificationSubject { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VerificationMessageTemplate")]
    public VerificationMessageTemplateType? VerificationMessageTemplate { get; init; }

    /// <summary>
    /// The contents of the SMS message that your user pool sends to users in SMS OTP and MFA authentication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SmsAuthenticationMessage")]
    public string? SmsAuthenticationMessage { get; init; }

    /// <summary>
    /// Sets multi-factor authentication (MFA) to be on, off, or optional. When ON, all users must set up MFA before they can sign in. When OPTIONAL, your application must make a client-side determination of whether a user wants to register an MFA device. For user pools with adaptive authentication with threat protection, choose OPTIONAL. When MfaConfiguration is OPTIONAL, managed login doesn't automatically prompt users to set up MFA. Amazon Cognito generates MFA prompts in API responses and in managed login for users who have chosen and configured a preferred MFA factor. The CreateUserPool operation
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MfaConfiguration")]
    public MfaConfiguration? MfaConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserAttributeUpdateSettings")]
    public UserAttributeUpdateSettingsType? UserAttributeUpdateSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceConfiguration")]
    public DeviceConfigurationType? DeviceConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmailConfiguration")]
    public EmailConfigurationType? EmailConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SmsConfiguration")]
    public SmsConfigurationType? SmsConfiguration { get; init; }

    /// <summary>
    /// The tag keys and values to assign to the user pool. A tag is a label that you can use to categorize and manage user pools in different ways, such as by purpose, owner, environment, or other criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserPoolTags")]
    public IReadOnlyDictionary<string, string>? UserPoolTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdminCreateUserConfig")]
    public AdminCreateUserConfigType? AdminCreateUserConfig { get; init; }

    /// <summary>
    /// An array of attributes for the new user pool. You can add custom attributes and modify the properties of default attributes. The specifications in this parameter set the required attributes in your user pool. For more information, see Working with user attributes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Schema")]
    public IReadOnlyList<SchemaAttributeType>? Schema { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserPoolAddOns")]
    public UserPoolAddOnsType? UserPoolAddOns { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UsernameConfiguration")]
    public UsernameConfigurationType? UsernameConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountRecoverySetting")]
    public AccountRecoverySettingType? AccountRecoverySetting { get; init; }

    /// <summary>
    /// The user pool feature plan, or tier. This parameter determines the eligibility of the user pool for features like managed login, access-token customization, and threat protection. Defaults to ESSENTIALS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserPoolTier")]
    public UserPoolTier? UserPoolTier { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeyConfiguration")]
    public KeyConfigurationType? KeyConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IssuerConfiguration")]
    public IssuerConfigurationType? IssuerConfiguration { get; init; }

    /// <summary>
    /// The custom names for the authentication context class reference (ACR) levels in your user pool. Amazon Cognito defines four fixed ACR levels that represent increasing authentication assurance. The combination of authentication factors that satisfies each level is fixed and you can't change it. With this configuration, you customize only the URI name that Amazon Cognito reports for each level in the acr token claim. You can override a subset of the levels. By default, the levels are named urn:cognito:loa:1 through urn:cognito:loa:4, and Amazon Cognito applies the default name to any level that
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcrConfiguration")]
    public IReadOnlyDictionary<string, AcrLevelConfigType>? AcrConfiguration
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateUserPoolRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PoolName.ValueEquals(other.PoolName)
            && Policies.ValueEquals(other.Policies)
            && DeletionProtection.ValueEquals(other.DeletionProtection)
            && LambdaConfig.ValueEquals(other.LambdaConfig)
            && AutoVerifiedAttributes.ValueEquals(other.AutoVerifiedAttributes)
            && AliasAttributes.ValueEquals(other.AliasAttributes)
            && UsernameAttributes.ValueEquals(other.UsernameAttributes)
            && SmsVerificationMessage.ValueEquals(other.SmsVerificationMessage)
            && EmailVerificationMessage.ValueEquals(other.EmailVerificationMessage)
            && EmailVerificationSubject.ValueEquals(other.EmailVerificationSubject)
            && VerificationMessageTemplate.ValueEquals(other.VerificationMessageTemplate)
            && SmsAuthenticationMessage.ValueEquals(other.SmsAuthenticationMessage)
            && MfaConfiguration.ValueEquals(other.MfaConfiguration)
            && UserAttributeUpdateSettings.ValueEquals(other.UserAttributeUpdateSettings)
            && DeviceConfiguration.ValueEquals(other.DeviceConfiguration)
            && EmailConfiguration.ValueEquals(other.EmailConfiguration)
            && SmsConfiguration.ValueEquals(other.SmsConfiguration)
            && UserPoolTags.ValueEquals(other.UserPoolTags)
            && AdminCreateUserConfig.ValueEquals(other.AdminCreateUserConfig)
            && Schema.ValueEquals(other.Schema)
            && UserPoolAddOns.ValueEquals(other.UserPoolAddOns)
            && UsernameConfiguration.ValueEquals(other.UsernameConfiguration)
            && AccountRecoverySetting.ValueEquals(other.AccountRecoverySetting)
            && UserPoolTier.ValueEquals(other.UserPoolTier)
            && KeyConfiguration.ValueEquals(other.KeyConfiguration)
            && IssuerConfiguration.ValueEquals(other.IssuerConfiguration)
            && AcrConfiguration.ValueEquals(other.AcrConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PoolName);
        hash.AddValue(Policies);
        hash.AddValue(DeletionProtection);
        hash.AddValue(LambdaConfig);
        hash.AddValue(AutoVerifiedAttributes);
        hash.AddValue(AliasAttributes);
        hash.AddValue(UsernameAttributes);
        hash.AddValue(SmsVerificationMessage);
        hash.AddValue(EmailVerificationMessage);
        hash.AddValue(EmailVerificationSubject);
        hash.AddValue(VerificationMessageTemplate);
        hash.AddValue(SmsAuthenticationMessage);
        hash.AddValue(MfaConfiguration);
        hash.AddValue(UserAttributeUpdateSettings);
        hash.AddValue(DeviceConfiguration);
        hash.AddValue(EmailConfiguration);
        hash.AddValue(SmsConfiguration);
        hash.AddValue(UserPoolTags);
        hash.AddValue(AdminCreateUserConfig);
        hash.AddValue(Schema);
        hash.AddValue(UserPoolAddOns);
        hash.AddValue(UsernameConfiguration);
        hash.AddValue(AccountRecoverySetting);
        hash.AddValue(UserPoolTier);
        hash.AddValue(KeyConfiguration);
        hash.AddValue(IssuerConfiguration);
        hash.AddValue(AcrConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
