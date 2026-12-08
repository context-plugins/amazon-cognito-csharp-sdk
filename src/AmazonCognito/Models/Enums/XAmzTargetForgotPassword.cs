using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetForgotPassword>))]
public sealed class XAmzTargetForgotPassword : OpenStringEnum<XAmzTargetForgotPassword>
{
    private XAmzTargetForgotPassword(string value) : base(value)
    {
    }

    public static readonly XAmzTargetForgotPassword AwsCognitoIdentityProviderServiceForgotPassword = new(
        "AWSCognitoIdentityProviderService.ForgotPassword");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceForgotPassword,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceForgotPassword => onAwsCognitoIdentityProviderServiceForgotPassword(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceForgotPassword, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceForgotPassword) onAwsCognitoIdentityProviderServiceForgotPassword();
        else otherwise(Value);
    }
}
