using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSetUserSettings>))]
public sealed class XAmzTargetSetUserSettings : OpenStringEnum<XAmzTargetSetUserSettings>
{
    private XAmzTargetSetUserSettings(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSetUserSettings AwsCognitoIdentityProviderServiceSetUserSettings = new(
        "AWSCognitoIdentityProviderService.SetUserSettings");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceSetUserSettings,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceSetUserSettings => onAwsCognitoIdentityProviderServiceSetUserSettings(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceSetUserSettings, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceSetUserSettings) onAwsCognitoIdentityProviderServiceSetUserSettings();
        else otherwise(Value);
    }
}
