using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminResetUserPassword>))]
public sealed class XAmzTargetAdminResetUserPassword : OpenStringEnum<XAmzTargetAdminResetUserPassword>
{
    private XAmzTargetAdminResetUserPassword(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminResetUserPassword AwsCognitoIdentityProviderServiceAdminResetUserPassword = new(
        "AWSCognitoIdentityProviderService.AdminResetUserPassword");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminResetUserPassword,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminResetUserPassword => onAwsCognitoIdentityProviderServiceAdminResetUserPassword(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminResetUserPassword, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminResetUserPassword) onAwsCognitoIdentityProviderServiceAdminResetUserPassword();
        else otherwise(Value);
    }
}
