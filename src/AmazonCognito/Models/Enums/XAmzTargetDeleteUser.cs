using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteUser>))]
public sealed class XAmzTargetDeleteUser : OpenStringEnum<XAmzTargetDeleteUser>
{
    private XAmzTargetDeleteUser(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteUser AwsCognitoIdentityProviderServiceDeleteUser = new(
        "AWSCognitoIdentityProviderService.DeleteUser");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceDeleteUser,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceDeleteUser => onAwsCognitoIdentityProviderServiceDeleteUser(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceDeleteUser, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityProviderServiceDeleteUser) onAwsCognitoIdentityProviderServiceDeleteUser();
        else otherwise(Value);
    }
}
