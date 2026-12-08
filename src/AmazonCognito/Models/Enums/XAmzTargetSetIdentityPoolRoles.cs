using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSetIdentityPoolRoles>))]
public sealed class XAmzTargetSetIdentityPoolRoles : OpenStringEnum<XAmzTargetSetIdentityPoolRoles>
{
    private XAmzTargetSetIdentityPoolRoles(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSetIdentityPoolRoles AwsCognitoIdentityServiceSetIdentityPoolRoles = new(
        "AWSCognitoIdentityService.SetIdentityPoolRoles");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityServiceSetIdentityPoolRoles,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityServiceSetIdentityPoolRoles => onAwsCognitoIdentityServiceSetIdentityPoolRoles(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityServiceSetIdentityPoolRoles, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityServiceSetIdentityPoolRoles) onAwsCognitoIdentityServiceSetIdentityPoolRoles();
        else otherwise(Value);
    }
}
