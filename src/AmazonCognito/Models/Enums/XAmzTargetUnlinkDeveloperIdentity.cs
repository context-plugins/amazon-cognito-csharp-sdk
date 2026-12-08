using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUnlinkDeveloperIdentity>))]
public sealed class XAmzTargetUnlinkDeveloperIdentity : OpenStringEnum<XAmzTargetUnlinkDeveloperIdentity>
{
    private XAmzTargetUnlinkDeveloperIdentity(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUnlinkDeveloperIdentity AwsCognitoIdentityServiceUnlinkDeveloperIdentity = new(
        "AWSCognitoIdentityService.UnlinkDeveloperIdentity");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityServiceUnlinkDeveloperIdentity,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityServiceUnlinkDeveloperIdentity => onAwsCognitoIdentityServiceUnlinkDeveloperIdentity(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityServiceUnlinkDeveloperIdentity, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityServiceUnlinkDeveloperIdentity) onAwsCognitoIdentityServiceUnlinkDeveloperIdentity();
        else otherwise(Value);
    }
}
