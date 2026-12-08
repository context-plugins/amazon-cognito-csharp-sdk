using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetResendConfirmationCode>))]
public sealed class XAmzTargetResendConfirmationCode : OpenStringEnum<XAmzTargetResendConfirmationCode>
{
    private XAmzTargetResendConfirmationCode(string value) : base(value)
    {
    }

    public static readonly XAmzTargetResendConfirmationCode AwsCognitoIdentityProviderServiceResendConfirmationCode = new(
        "AWSCognitoIdentityProviderService.ResendConfirmationCode");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceResendConfirmationCode,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceResendConfirmationCode => onAwsCognitoIdentityProviderServiceResendConfirmationCode(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceResendConfirmationCode, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceResendConfirmationCode) onAwsCognitoIdentityProviderServiceResendConfirmationCode();
        else otherwise(Value);
    }
}
