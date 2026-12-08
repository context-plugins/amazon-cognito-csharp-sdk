using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetPrincipalTagAttributeMap>))]
public sealed class XAmzTargetGetPrincipalTagAttributeMap : OpenStringEnum<XAmzTargetGetPrincipalTagAttributeMap>
{
    private XAmzTargetGetPrincipalTagAttributeMap(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetPrincipalTagAttributeMap AwsCognitoIdentityServiceGetPrincipalTagAttributeMap = new(
        "AWSCognitoIdentityService.GetPrincipalTagAttributeMap");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityServiceGetPrincipalTagAttributeMap,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityServiceGetPrincipalTagAttributeMap => onAwsCognitoIdentityServiceGetPrincipalTagAttributeMap(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityServiceGetPrincipalTagAttributeMap, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityServiceGetPrincipalTagAttributeMap) onAwsCognitoIdentityServiceGetPrincipalTagAttributeMap();
        else otherwise(Value);
    }
}
