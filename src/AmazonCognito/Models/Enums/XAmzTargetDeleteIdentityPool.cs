using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteIdentityPool>))]
public sealed class XAmzTargetDeleteIdentityPool : OpenStringEnum<XAmzTargetDeleteIdentityPool>
{
    private XAmzTargetDeleteIdentityPool(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteIdentityPool AwsCognitoIdentityServiceDeleteIdentityPool = new(
        "AWSCognitoIdentityService.DeleteIdentityPool");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityServiceDeleteIdentityPool,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityServiceDeleteIdentityPool => onAwsCognitoIdentityServiceDeleteIdentityPool(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityServiceDeleteIdentityPool, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityServiceDeleteIdentityPool) onAwsCognitoIdentityServiceDeleteIdentityPool();
        else otherwise(Value);
    }
}
