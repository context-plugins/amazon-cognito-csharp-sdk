using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateIdentityPool>))]
public sealed class XAmzTargetCreateIdentityPool : OpenStringEnum<XAmzTargetCreateIdentityPool>
{
    private XAmzTargetCreateIdentityPool(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateIdentityPool AwsCognitoIdentityServiceCreateIdentityPool = new(
        "AWSCognitoIdentityService.CreateIdentityPool");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityServiceCreateIdentityPool,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityServiceCreateIdentityPool => onAwsCognitoIdentityServiceCreateIdentityPool(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityServiceCreateIdentityPool, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityServiceCreateIdentityPool) onAwsCognitoIdentityServiceCreateIdentityPool();
        else otherwise(Value);
    }
}
