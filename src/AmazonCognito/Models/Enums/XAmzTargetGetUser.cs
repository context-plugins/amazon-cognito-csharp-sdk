using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetUser>))]
public sealed class XAmzTargetGetUser : OpenStringEnum<XAmzTargetGetUser>
{
    private XAmzTargetGetUser(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetUser AwsCognitoIdentityProviderServiceGetUser = new(
        "AWSCognitoIdentityProviderService.GetUser");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceGetUser,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsCognitoIdentityProviderServiceGetUser => onAwsCognitoIdentityProviderServiceGetUser(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceGetUser, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityProviderServiceGetUser) onAwsCognitoIdentityProviderServiceGetUser();
        else otherwise(Value);
    }
}
