using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListIdentities>))]
public sealed class XAmzTargetListIdentities : OpenStringEnum<XAmzTargetListIdentities>
{
    private XAmzTargetListIdentities(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListIdentities AwsCognitoIdentityServiceListIdentities = new(
        "AWSCognitoIdentityService.ListIdentities");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityServiceListIdentities,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsCognitoIdentityServiceListIdentities => onAwsCognitoIdentityServiceListIdentities(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityServiceListIdentities, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityServiceListIdentities) onAwsCognitoIdentityServiceListIdentities();
        else otherwise(Value);
    }
}
