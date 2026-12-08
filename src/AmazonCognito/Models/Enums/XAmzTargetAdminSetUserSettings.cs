using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminSetUserSettings>))]
public sealed class XAmzTargetAdminSetUserSettings : OpenStringEnum<XAmzTargetAdminSetUserSettings>
{
    private XAmzTargetAdminSetUserSettings(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminSetUserSettings AwsCognitoIdentityProviderServiceAdminSetUserSettings = new(
        "AWSCognitoIdentityProviderService.AdminSetUserSettings");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminSetUserSettings,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminSetUserSettings => onAwsCognitoIdentityProviderServiceAdminSetUserSettings(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminSetUserSettings, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminSetUserSettings) onAwsCognitoIdentityProviderServiceAdminSetUserSettings();
        else otherwise(Value);
    }
}
