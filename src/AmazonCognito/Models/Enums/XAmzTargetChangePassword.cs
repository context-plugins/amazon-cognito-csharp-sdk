using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetChangePassword>))]
public sealed class XAmzTargetChangePassword : OpenStringEnum<XAmzTargetChangePassword>
{
    private XAmzTargetChangePassword(string value) : base(value)
    {
    }

    public static readonly XAmzTargetChangePassword AwsCognitoIdentityProviderServiceChangePassword = new(
        "AWSCognitoIdentityProviderService.ChangePassword");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceChangePassword,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceChangePassword => onAwsCognitoIdentityProviderServiceChangePassword(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceChangePassword, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceChangePassword) onAwsCognitoIdentityProviderServiceChangePassword();
        else otherwise(Value);
    }
}
