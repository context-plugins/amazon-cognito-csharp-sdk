using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListIdentityPools>))]
public sealed class XAmzTargetListIdentityPools : OpenStringEnum<XAmzTargetListIdentityPools>
{
    private XAmzTargetListIdentityPools(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListIdentityPools AwsCognitoIdentityServiceListIdentityPools = new(
        "AWSCognitoIdentityService.ListIdentityPools");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityServiceListIdentityPools,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsCognitoIdentityServiceListIdentityPools => onAwsCognitoIdentityServiceListIdentityPools(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityServiceListIdentityPools, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityServiceListIdentityPools) onAwsCognitoIdentityServiceListIdentityPools();
        else otherwise(Value);
    }
}
