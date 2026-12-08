using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetUserPoolMfaConfig>))]
public sealed class XAmzTargetGetUserPoolMfaConfig : OpenStringEnum<XAmzTargetGetUserPoolMfaConfig>
{
    private XAmzTargetGetUserPoolMfaConfig(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetUserPoolMfaConfig AwsCognitoIdentityProviderServiceGetUserPoolMfaConfig = new(
        "AWSCognitoIdentityProviderService.GetUserPoolMfaConfig");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceGetUserPoolMfaConfig,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceGetUserPoolMfaConfig => onAwsCognitoIdentityProviderServiceGetUserPoolMfaConfig(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceGetUserPoolMfaConfig, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceGetUserPoolMfaConfig) onAwsCognitoIdentityProviderServiceGetUserPoolMfaConfig();
        else otherwise(Value);
    }
}
