using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSetPrincipalTagAttributeMap>))]
public sealed class XAmzTargetSetPrincipalTagAttributeMap : OpenStringEnum<XAmzTargetSetPrincipalTagAttributeMap>
{
    private XAmzTargetSetPrincipalTagAttributeMap(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSetPrincipalTagAttributeMap AwsCognitoIdentityServiceSetPrincipalTagAttributeMap = new(
        "AWSCognitoIdentityService.SetPrincipalTagAttributeMap");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityServiceSetPrincipalTagAttributeMap,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityServiceSetPrincipalTagAttributeMap => onAwsCognitoIdentityServiceSetPrincipalTagAttributeMap(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityServiceSetPrincipalTagAttributeMap, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityServiceSetPrincipalTagAttributeMap) onAwsCognitoIdentityServiceSetPrincipalTagAttributeMap();
        else otherwise(Value);
    }
}
