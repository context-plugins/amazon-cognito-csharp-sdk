using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetCredentialsForIdentity>))]
public sealed class XAmzTargetGetCredentialsForIdentity : OpenStringEnum<XAmzTargetGetCredentialsForIdentity>
{
    private XAmzTargetGetCredentialsForIdentity(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetCredentialsForIdentity AwsCognitoIdentityServiceGetCredentialsForIdentity = new(
        "AWSCognitoIdentityService.GetCredentialsForIdentity");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityServiceGetCredentialsForIdentity,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityServiceGetCredentialsForIdentity => onAwsCognitoIdentityServiceGetCredentialsForIdentity(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityServiceGetCredentialsForIdentity, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityServiceGetCredentialsForIdentity) onAwsCognitoIdentityServiceGetCredentialsForIdentity();
        else otherwise(Value);
    }
}
