using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUnlinkIdentity>))]
public sealed class XAmzTargetUnlinkIdentity : OpenStringEnum<XAmzTargetUnlinkIdentity>
{
    private XAmzTargetUnlinkIdentity(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUnlinkIdentity AwsCognitoIdentityServiceUnlinkIdentity = new(
        "AWSCognitoIdentityService.UnlinkIdentity");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityServiceUnlinkIdentity,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsCognitoIdentityServiceUnlinkIdentity => onAwsCognitoIdentityServiceUnlinkIdentity(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityServiceUnlinkIdentity, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityServiceUnlinkIdentity) onAwsCognitoIdentityServiceUnlinkIdentity();
        else otherwise(Value);
    }
}
