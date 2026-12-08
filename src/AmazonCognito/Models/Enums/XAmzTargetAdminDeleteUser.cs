using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminDeleteUser>))]
public sealed class XAmzTargetAdminDeleteUser : OpenStringEnum<XAmzTargetAdminDeleteUser>
{
    private XAmzTargetAdminDeleteUser(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminDeleteUser AwsCognitoIdentityProviderServiceAdminDeleteUser = new(
        "AWSCognitoIdentityProviderService.AdminDeleteUser");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminDeleteUser,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminDeleteUser => onAwsCognitoIdentityProviderServiceAdminDeleteUser(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminDeleteUser, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminDeleteUser) onAwsCognitoIdentityProviderServiceAdminDeleteUser();
        else otherwise(Value);
    }
}
