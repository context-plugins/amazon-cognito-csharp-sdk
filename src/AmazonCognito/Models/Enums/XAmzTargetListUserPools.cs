using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListUserPools>))]
public sealed class XAmzTargetListUserPools : OpenStringEnum<XAmzTargetListUserPools>
{
    private XAmzTargetListUserPools(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListUserPools AwsCognitoIdentityProviderServiceListUserPools = new(
        "AWSCognitoIdentityProviderService.ListUserPools");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceListUserPools,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceListUserPools => onAwsCognitoIdentityProviderServiceListUserPools(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceListUserPools, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityProviderServiceListUserPools) onAwsCognitoIdentityProviderServiceListUserPools();
        else otherwise(Value);
    }
}
