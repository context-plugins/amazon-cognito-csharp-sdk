using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetUserAttributeVerificationCode>))]
public sealed class XAmzTargetGetUserAttributeVerificationCode : OpenStringEnum<XAmzTargetGetUserAttributeVerificationCode>
{
    private XAmzTargetGetUserAttributeVerificationCode(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetUserAttributeVerificationCode AwsCognitoIdentityProviderServiceGetUserAttributeVerificationCode = new(
        "AWSCognitoIdentityProviderService.GetUserAttributeVerificationCode");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceGetUserAttributeVerificationCode,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceGetUserAttributeVerificationCode => onAwsCognitoIdentityProviderServiceGetUserAttributeVerificationCode(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceGetUserAttributeVerificationCode,
        Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceGetUserAttributeVerificationCode) onAwsCognitoIdentityProviderServiceGetUserAttributeVerificationCode();
        else otherwise(Value);
    }
}
