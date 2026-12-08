using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetId>))]
public sealed class XAmzTargetGetId : OpenStringEnum<XAmzTargetGetId>
{
    private XAmzTargetGetId(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetId AwsCognitoIdentityServiceGetId = new("AWSCognitoIdentityService.GetId");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityServiceGetId, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsCognitoIdentityServiceGetId => onAwsCognitoIdentityServiceGetId(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityServiceGetId, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityServiceGetId) onAwsCognitoIdentityServiceGetId();
        else otherwise(Value);
    }
}
