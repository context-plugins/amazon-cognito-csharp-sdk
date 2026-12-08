using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminDisableUser>))]
public sealed class XAmzTargetAdminDisableUser : OpenStringEnum<XAmzTargetAdminDisableUser>
{
    private XAmzTargetAdminDisableUser(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminDisableUser AwsCognitoIdentityProviderServiceAdminDisableUser = new(
        "AWSCognitoIdentityProviderService.AdminDisableUser");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminDisableUser,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminDisableUser => onAwsCognitoIdentityProviderServiceAdminDisableUser(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminDisableUser, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminDisableUser) onAwsCognitoIdentityProviderServiceAdminDisableUser();
        else otherwise(Value);
    }
}
