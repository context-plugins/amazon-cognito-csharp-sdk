using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeUserPool>))]
public sealed class XAmzTargetDescribeUserPool : OpenStringEnum<XAmzTargetDescribeUserPool>
{
    private XAmzTargetDescribeUserPool(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeUserPool AwsCognitoIdentityProviderServiceDescribeUserPool = new(
        "AWSCognitoIdentityProviderService.DescribeUserPool");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceDescribeUserPool,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceDescribeUserPool => onAwsCognitoIdentityProviderServiceDescribeUserPool(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceDescribeUserPool, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceDescribeUserPool) onAwsCognitoIdentityProviderServiceDescribeUserPool();
        else otherwise(Value);
    }
}
