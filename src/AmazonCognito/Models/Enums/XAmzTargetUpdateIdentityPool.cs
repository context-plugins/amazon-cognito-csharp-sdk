using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateIdentityPool>))]
public sealed class XAmzTargetUpdateIdentityPool : OpenStringEnum<XAmzTargetUpdateIdentityPool>
{
    private XAmzTargetUpdateIdentityPool(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateIdentityPool AwsCognitoIdentityServiceUpdateIdentityPool = new(
        "AWSCognitoIdentityService.UpdateIdentityPool");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityServiceUpdateIdentityPool,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityServiceUpdateIdentityPool => onAwsCognitoIdentityServiceUpdateIdentityPool(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityServiceUpdateIdentityPool, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityServiceUpdateIdentityPool) onAwsCognitoIdentityServiceUpdateIdentityPool();
        else otherwise(Value);
    }
}
