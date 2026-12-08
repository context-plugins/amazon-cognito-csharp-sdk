using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeIdentity>))]
public sealed class XAmzTargetDescribeIdentity : OpenStringEnum<XAmzTargetDescribeIdentity>
{
    private XAmzTargetDescribeIdentity(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeIdentity AwsCognitoIdentityServiceDescribeIdentity = new(
        "AWSCognitoIdentityService.DescribeIdentity");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityServiceDescribeIdentity,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsCognitoIdentityServiceDescribeIdentity => onAwsCognitoIdentityServiceDescribeIdentity(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityServiceDescribeIdentity, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityServiceDescribeIdentity) onAwsCognitoIdentityServiceDescribeIdentity();
        else otherwise(Value);
    }
}
