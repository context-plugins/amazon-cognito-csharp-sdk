using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;
using AmazonCognito.Models.Enums;

namespace AmazonCognito.Models;

public record UserPoolType
{
    /// <summary>
    /// The ID of the user pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The name of the user pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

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
    /// This parameter is no longer used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusUserPoolType? Status { get; init; }

    /// <summary>
    /// The date and time when the item was modified. Amazon Cognito returns this timestamp in UNIX epoch time format. Your SDK might render the output in a human-readable format like ISO 8601 or a Java Date object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; init; }

    /// <summary>
    /// The date and time when the item was created. Amazon Cognito returns this timestamp in UNIX epoch time format. Your SDK might render the output in a human-readable format like ISO 8601 or a Java Date object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationDate")]
    public DateTimeOffset? CreationDate { get; init; }

    /// <summary>
    /// A list of the user attributes and their properties in your user pool. The attribute schema contains standard attributes, custom attributes with a custom: prefix, and developer attributes with a dev: prefix. For more information, see User pool attributes. Developer-only attributes are a legacy feature of user pools, and are read-only to all app clients. You can create and update developer-only attributes only with IAM-authenticated API operations. Use app client read/write permissions instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SchemaAttributes")]
    public IReadOnlyList<SchemaAttributeType>? SchemaAttributes { get; init; }

    /// <summary>
    /// The attributes that are auto-verified in a user pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoVerifiedAttributes")]
    public IReadOnlyList<AutoVerifiedAttribute>? AutoVerifiedAttributes { get; init; }

    /// <summary>
    /// Attributes supported as an alias for this user pool. An alias is an attribute that users can enter as an alternative username. Possible values: phone_number, email, or preferred_username.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AliasAttributes")]
    public IReadOnlyList<AliasAttribute>? AliasAttributes { get; init; }

    /// <summary>
    /// Specifies whether a user can use an email address or phone number as a username when they sign up.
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
    /// The contents of the SMS authentication message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SmsAuthenticationMessage")]
    public string? SmsAuthenticationMessage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserAttributeUpdateSettings")]
    public UserAttributeUpdateSettingsType? UserAttributeUpdateSettings { get; init; }

    /// <summary>
    /// Can be one of the following values: OFF - MFA tokens aren't required and can't be specified during user registration. ON - MFA tokens are required for all user registrations. You can only specify required when you're initially creating a user pool. OPTIONAL - Users have the option when registering to create an MFA token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MfaConfiguration")]
    public MfaConfigurationUserPoolType? MfaConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceConfiguration")]
    public DeviceConfigurationType? DeviceConfiguration { get; init; }

    /// <summary>
    /// A number estimating the size of the user pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EstimatedNumberOfUsers")]
    public int? EstimatedNumberOfUsers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmailConfiguration")]
    public EmailConfigurationType? EmailConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SmsConfiguration")]
    public SmsConfigurationType? SmsConfiguration { get; init; }

    /// <summary>
    /// The tags that are assigned to the user pool. A tag is a label that you can apply to user pools to categorize and manage them in different ways, such as by purpose, owner, environment, or other criteria.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserPoolTags")]
    public IReadOnlyDictionary<string, string>? UserPoolTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The reason why the SMS configuration can't send the messages to your users. This message might include comma-separated values to describe why your SMS configuration can't send messages to user pool end users. InvalidSmsRoleAccessPolicyException The Identity and Access Management role that Amazon Cognito uses to send SMS messages isn't properly configured. For more information, see SmsConfigurationType. SNSSandbox The Amazon Web Services account is in the SNS SMS Sandbox and messages will only reach verified end users. This parameter won’t get populated with SNSSandbox if the user creating the
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SmsConfigurationFailure")]
    public string? SmsConfigurationFailure { get; init; }

    /// <summary>
    /// Deprecated. Review error codes from API requests with EventSource:cognito-idp.amazonaws.com in CloudTrail for information about problems with user pool email configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmailConfigurationFailure")]
    public string? EmailConfigurationFailure { get; init; }

    /// <summary>
    /// The domain prefix, if the user pool has a domain associated with it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Domain")]
    public string? Domain { get; init; }

    /// <summary>
    /// A custom domain name that you provide to Amazon Cognito. This parameter applies only if you use a custom domain to host the sign-up and sign-in pages for your application. An example of a custom domain name might be auth.example.com. For more information about adding a custom domain to your user pool, see Using Your Own Domain for the Hosted UI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomDomain")]
    public string? CustomDomain { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdminCreateUserConfig")]
    public AdminCreateUserConfigType? AdminCreateUserConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserPoolAddOns")]
    public UserPoolAddOnsType? UserPoolAddOns { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UsernameConfiguration")]
    public UsernameConfigurationType? UsernameConfiguration { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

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
    /// The names of the authentication context class reference (ACR) levels for the user pool. Amazon Cognito always returns the effective configuration, with default names merged in for any level that you haven't customized. Configuring custom ACR level names requires the Essentials or Plus feature plan. To activate this setting, your user pool must be in the Essentials tier or higher.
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

    public virtual bool Equals(UserPoolType? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Policies.ValueEquals(other.Policies)
            && DeletionProtection.ValueEquals(other.DeletionProtection)
            && LambdaConfig.ValueEquals(other.LambdaConfig)
            && Status.ValueEquals(other.Status)
            && LastModifiedDate.ValueEquals(other.LastModifiedDate)
            && CreationDate.ValueEquals(other.CreationDate)
            && SchemaAttributes.ValueEquals(other.SchemaAttributes)
            && AutoVerifiedAttributes.ValueEquals(other.AutoVerifiedAttributes)
            && AliasAttributes.ValueEquals(other.AliasAttributes)
            && UsernameAttributes.ValueEquals(other.UsernameAttributes)
            && SmsVerificationMessage.ValueEquals(other.SmsVerificationMessage)
            && EmailVerificationMessage.ValueEquals(other.EmailVerificationMessage)
            && EmailVerificationSubject.ValueEquals(other.EmailVerificationSubject)
            && VerificationMessageTemplate.ValueEquals(other.VerificationMessageTemplate)
            && SmsAuthenticationMessage.ValueEquals(other.SmsAuthenticationMessage)
            && UserAttributeUpdateSettings.ValueEquals(other.UserAttributeUpdateSettings)
            && MfaConfiguration.ValueEquals(other.MfaConfiguration)
            && DeviceConfiguration.ValueEquals(other.DeviceConfiguration)
            && EstimatedNumberOfUsers.ValueEquals(other.EstimatedNumberOfUsers)
            && EmailConfiguration.ValueEquals(other.EmailConfiguration)
            && SmsConfiguration.ValueEquals(other.SmsConfiguration)
            && UserPoolTags.ValueEquals(other.UserPoolTags)
            && SmsConfigurationFailure.ValueEquals(other.SmsConfigurationFailure)
            && EmailConfigurationFailure.ValueEquals(other.EmailConfigurationFailure)
            && Domain.ValueEquals(other.Domain)
            && CustomDomain.ValueEquals(other.CustomDomain)
            && AdminCreateUserConfig.ValueEquals(other.AdminCreateUserConfig)
            && UserPoolAddOns.ValueEquals(other.UserPoolAddOns)
            && UsernameConfiguration.ValueEquals(other.UsernameConfiguration)
            && Arn.ValueEquals(other.Arn)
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
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Policies);
        hash.AddValue(DeletionProtection);
        hash.AddValue(LambdaConfig);
        hash.AddValue(Status);
        hash.AddValue(LastModifiedDate);
        hash.AddValue(CreationDate);
        hash.AddValue(SchemaAttributes);
        hash.AddValue(AutoVerifiedAttributes);
        hash.AddValue(AliasAttributes);
        hash.AddValue(UsernameAttributes);
        hash.AddValue(SmsVerificationMessage);
        hash.AddValue(EmailVerificationMessage);
        hash.AddValue(EmailVerificationSubject);
        hash.AddValue(VerificationMessageTemplate);
        hash.AddValue(SmsAuthenticationMessage);
        hash.AddValue(UserAttributeUpdateSettings);
        hash.AddValue(MfaConfiguration);
        hash.AddValue(DeviceConfiguration);
        hash.AddValue(EstimatedNumberOfUsers);
        hash.AddValue(EmailConfiguration);
        hash.AddValue(SmsConfiguration);
        hash.AddValue(UserPoolTags);
        hash.AddValue(SmsConfigurationFailure);
        hash.AddValue(EmailConfigurationFailure);
        hash.AddValue(Domain);
        hash.AddValue(CustomDomain);
        hash.AddValue(AdminCreateUserConfig);
        hash.AddValue(UserPoolAddOns);
        hash.AddValue(UsernameConfiguration);
        hash.AddValue(Arn);
        hash.AddValue(AccountRecoverySetting);
        hash.AddValue(UserPoolTier);
        hash.AddValue(KeyConfiguration);
        hash.AddValue(IssuerConfiguration);
        hash.AddValue(AcrConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
