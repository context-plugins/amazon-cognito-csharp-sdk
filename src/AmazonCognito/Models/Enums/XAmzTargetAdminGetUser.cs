using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminGetUser>))]
public sealed class XAmzTargetAdminGetUser : OpenStringEnum<XAmzTargetAdminGetUser>
{
    private XAmzTargetAdminGetUser(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminGetUser AwsCognitoIdentityProviderServiceAdminGetUser = new(
        "AWSCognitoIdentityProviderService.AdminGetUser");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminGetUser,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminGetUser => onAwsCognitoIdentityProviderServiceAdminGetUser(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminGetUser, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityProviderServiceAdminGetUser) onAwsCognitoIdentityProviderServiceAdminGetUser();
        else otherwise(Value);
    }
}
