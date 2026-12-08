using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteIdentities>))]
public sealed class XAmzTargetDeleteIdentities : OpenStringEnum<XAmzTargetDeleteIdentities>
{
    private XAmzTargetDeleteIdentities(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteIdentities AwsCognitoIdentityServiceDeleteIdentities = new(
        "AWSCognitoIdentityService.DeleteIdentities");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityServiceDeleteIdentities,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsCognitoIdentityServiceDeleteIdentities => onAwsCognitoIdentityServiceDeleteIdentities(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityServiceDeleteIdentities, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityServiceDeleteIdentities) onAwsCognitoIdentityServiceDeleteIdentities();
        else otherwise(Value);
    }
}
