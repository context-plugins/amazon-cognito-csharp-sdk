using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeIdentityPool>))]
public sealed class XAmzTargetDescribeIdentityPool : OpenStringEnum<XAmzTargetDescribeIdentityPool>
{
    private XAmzTargetDescribeIdentityPool(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeIdentityPool AwsCognitoIdentityServiceDescribeIdentityPool = new(
        "AWSCognitoIdentityService.DescribeIdentityPool");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityServiceDescribeIdentityPool,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityServiceDescribeIdentityPool => onAwsCognitoIdentityServiceDescribeIdentityPool(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityServiceDescribeIdentityPool, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityServiceDescribeIdentityPool) onAwsCognitoIdentityServiceDescribeIdentityPool();
        else otherwise(Value);
    }
}
