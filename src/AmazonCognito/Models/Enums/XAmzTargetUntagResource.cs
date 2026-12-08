using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagResource>))]
public sealed class XAmzTargetUntagResource : OpenStringEnum<XAmzTargetUntagResource>
{
    private XAmzTargetUntagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagResource AwsCognitoIdentityProviderServiceUntagResource = new(
        "AWSCognitoIdentityProviderService.UntagResource");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceUntagResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceUntagResource => onAwsCognitoIdentityProviderServiceUntagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceUntagResource, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityProviderServiceUntagResource) onAwsCognitoIdentityProviderServiceUntagResource();
        else otherwise(Value);
    }
}
