using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetOpenIdTokenForDeveloperIdentity>))]
public sealed class XAmzTargetGetOpenIdTokenForDeveloperIdentity : OpenStringEnum<XAmzTargetGetOpenIdTokenForDeveloperIdentity>
{
    private XAmzTargetGetOpenIdTokenForDeveloperIdentity(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetOpenIdTokenForDeveloperIdentity AwsCognitoIdentityServiceGetOpenIdTokenForDeveloperIdentity = new(
        "AWSCognitoIdentityService.GetOpenIdTokenForDeveloperIdentity");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityServiceGetOpenIdTokenForDeveloperIdentity,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityServiceGetOpenIdTokenForDeveloperIdentity => onAwsCognitoIdentityServiceGetOpenIdTokenForDeveloperIdentity(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityServiceGetOpenIdTokenForDeveloperIdentity, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityServiceGetOpenIdTokenForDeveloperIdentity) onAwsCognitoIdentityServiceGetOpenIdTokenForDeveloperIdentity();
        else otherwise(Value);
    }
}
