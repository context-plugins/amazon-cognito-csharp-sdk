using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetConfirmForgotPassword>))]
public sealed class XAmzTargetConfirmForgotPassword : OpenStringEnum<XAmzTargetConfirmForgotPassword>
{
    private XAmzTargetConfirmForgotPassword(string value) : base(value)
    {
    }

    public static readonly XAmzTargetConfirmForgotPassword AwsCognitoIdentityProviderServiceConfirmForgotPassword = new(
        "AWSCognitoIdentityProviderService.ConfirmForgotPassword");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceConfirmForgotPassword,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceConfirmForgotPassword => onAwsCognitoIdentityProviderServiceConfirmForgotPassword(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceConfirmForgotPassword, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceConfirmForgotPassword) onAwsCognitoIdentityProviderServiceConfirmForgotPassword();
        else otherwise(Value);
    }
}
