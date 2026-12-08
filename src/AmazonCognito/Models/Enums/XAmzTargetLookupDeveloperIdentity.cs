using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetLookupDeveloperIdentity>))]
public sealed class XAmzTargetLookupDeveloperIdentity : OpenStringEnum<XAmzTargetLookupDeveloperIdentity>
{
    private XAmzTargetLookupDeveloperIdentity(string value) : base(value)
    {
    }

    public static readonly XAmzTargetLookupDeveloperIdentity AwsCognitoIdentityServiceLookupDeveloperIdentity = new(
        "AWSCognitoIdentityService.LookupDeveloperIdentity");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityServiceLookupDeveloperIdentity,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityServiceLookupDeveloperIdentity => onAwsCognitoIdentityServiceLookupDeveloperIdentity(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityServiceLookupDeveloperIdentity, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityServiceLookupDeveloperIdentity) onAwsCognitoIdentityServiceLookupDeveloperIdentity();
        else otherwise(Value);
    }
}
