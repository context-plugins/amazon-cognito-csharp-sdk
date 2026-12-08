using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminCreateUser>))]
public sealed class XAmzTargetAdminCreateUser : OpenStringEnum<XAmzTargetAdminCreateUser>
{
    private XAmzTargetAdminCreateUser(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminCreateUser AwsCognitoIdentityProviderServiceAdminCreateUser = new(
        "AWSCognitoIdentityProviderService.AdminCreateUser");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminCreateUser,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminCreateUser => onAwsCognitoIdentityProviderServiceAdminCreateUser(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminCreateUser, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminCreateUser) onAwsCognitoIdentityProviderServiceAdminCreateUser();
        else otherwise(Value);
    }
}
