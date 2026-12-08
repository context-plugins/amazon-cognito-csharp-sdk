using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteUserPool>))]
public sealed class XAmzTargetDeleteUserPool : OpenStringEnum<XAmzTargetDeleteUserPool>
{
    private XAmzTargetDeleteUserPool(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteUserPool AwsCognitoIdentityProviderServiceDeleteUserPool = new(
        "AWSCognitoIdentityProviderService.DeleteUserPool");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceDeleteUserPool,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceDeleteUserPool => onAwsCognitoIdentityProviderServiceDeleteUserPool(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceDeleteUserPool, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceDeleteUserPool) onAwsCognitoIdentityProviderServiceDeleteUserPool();
        else otherwise(Value);
    }
}
