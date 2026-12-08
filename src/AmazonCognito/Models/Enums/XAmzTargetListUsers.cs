using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListUsers>))]
public sealed class XAmzTargetListUsers : OpenStringEnum<XAmzTargetListUsers>
{
    private XAmzTargetListUsers(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListUsers AwsCognitoIdentityProviderServiceListUsers = new(
        "AWSCognitoIdentityProviderService.ListUsers");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceListUsers,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsCognitoIdentityProviderServiceListUsers => onAwsCognitoIdentityProviderServiceListUsers(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceListUsers, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityProviderServiceListUsers) onAwsCognitoIdentityProviderServiceListUsers();
        else otherwise(Value);
    }
}
