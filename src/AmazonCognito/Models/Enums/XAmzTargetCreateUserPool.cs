using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateUserPool>))]
public sealed class XAmzTargetCreateUserPool : OpenStringEnum<XAmzTargetCreateUserPool>
{
    private XAmzTargetCreateUserPool(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateUserPool AwsCognitoIdentityProviderServiceCreateUserPool = new(
        "AWSCognitoIdentityProviderService.CreateUserPool");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceCreateUserPool,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceCreateUserPool => onAwsCognitoIdentityProviderServiceCreateUserPool(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceCreateUserPool, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceCreateUserPool) onAwsCognitoIdentityProviderServiceCreateUserPool();
        else otherwise(Value);
    }
}
