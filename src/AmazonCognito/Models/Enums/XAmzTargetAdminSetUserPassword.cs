using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminSetUserPassword>))]
public sealed class XAmzTargetAdminSetUserPassword : OpenStringEnum<XAmzTargetAdminSetUserPassword>
{
    private XAmzTargetAdminSetUserPassword(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminSetUserPassword AwsCognitoIdentityProviderServiceAdminSetUserPassword = new(
        "AWSCognitoIdentityProviderService.AdminSetUserPassword");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminSetUserPassword,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminSetUserPassword => onAwsCognitoIdentityProviderServiceAdminSetUserPassword(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminSetUserPassword, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminSetUserPassword) onAwsCognitoIdentityProviderServiceAdminSetUserPassword();
        else otherwise(Value);
    }
}
