using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminEnableUser>))]
public sealed class XAmzTargetAdminEnableUser : OpenStringEnum<XAmzTargetAdminEnableUser>
{
    private XAmzTargetAdminEnableUser(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminEnableUser AwsCognitoIdentityProviderServiceAdminEnableUser = new(
        "AWSCognitoIdentityProviderService.AdminEnableUser");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminEnableUser,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminEnableUser => onAwsCognitoIdentityProviderServiceAdminEnableUser(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminEnableUser, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminEnableUser) onAwsCognitoIdentityProviderServiceAdminEnableUser();
        else otherwise(Value);
    }
}
