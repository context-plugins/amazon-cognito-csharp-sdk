using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetIdentityPoolRoles>))]
public sealed class XAmzTargetGetIdentityPoolRoles : OpenStringEnum<XAmzTargetGetIdentityPoolRoles>
{
    private XAmzTargetGetIdentityPoolRoles(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetIdentityPoolRoles AwsCognitoIdentityServiceGetIdentityPoolRoles = new(
        "AWSCognitoIdentityService.GetIdentityPoolRoles");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityServiceGetIdentityPoolRoles,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityServiceGetIdentityPoolRoles => onAwsCognitoIdentityServiceGetIdentityPoolRoles(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityServiceGetIdentityPoolRoles, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityServiceGetIdentityPoolRoles) onAwsCognitoIdentityServiceGetIdentityPoolRoles();
        else otherwise(Value);
    }
}
