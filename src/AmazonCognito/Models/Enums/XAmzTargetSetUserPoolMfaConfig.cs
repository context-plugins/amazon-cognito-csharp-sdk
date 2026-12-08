using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSetUserPoolMfaConfig>))]
public sealed class XAmzTargetSetUserPoolMfaConfig : OpenStringEnum<XAmzTargetSetUserPoolMfaConfig>
{
    private XAmzTargetSetUserPoolMfaConfig(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSetUserPoolMfaConfig AwsCognitoIdentityProviderServiceSetUserPoolMfaConfig = new(
        "AWSCognitoIdentityProviderService.SetUserPoolMfaConfig");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceSetUserPoolMfaConfig,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceSetUserPoolMfaConfig => onAwsCognitoIdentityProviderServiceSetUserPoolMfaConfig(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceSetUserPoolMfaConfig, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceSetUserPoolMfaConfig) onAwsCognitoIdentityProviderServiceSetUserPoolMfaConfig();
        else otherwise(Value);
    }
}
