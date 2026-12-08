using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetMergeDeveloperIdentities>))]
public sealed class XAmzTargetMergeDeveloperIdentities : OpenStringEnum<XAmzTargetMergeDeveloperIdentities>
{
    private XAmzTargetMergeDeveloperIdentities(string value) : base(value)
    {
    }

    public static readonly XAmzTargetMergeDeveloperIdentities AwsCognitoIdentityServiceMergeDeveloperIdentities = new(
        "AWSCognitoIdentityService.MergeDeveloperIdentities");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityServiceMergeDeveloperIdentities,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityServiceMergeDeveloperIdentities => onAwsCognitoIdentityServiceMergeDeveloperIdentities(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityServiceMergeDeveloperIdentities, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityServiceMergeDeveloperIdentities) onAwsCognitoIdentityServiceMergeDeveloperIdentities();
        else otherwise(Value);
    }
}
