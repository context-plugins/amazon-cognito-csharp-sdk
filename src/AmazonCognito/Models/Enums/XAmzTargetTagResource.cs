using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagResource>))]
public sealed class XAmzTargetTagResource : OpenStringEnum<XAmzTargetTagResource>
{
    private XAmzTargetTagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagResource AwsCognitoIdentityProviderServiceTagResource = new(
        "AWSCognitoIdentityProviderService.TagResource");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceTagResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceTagResource => onAwsCognitoIdentityProviderServiceTagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceTagResource, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityProviderServiceTagResource) onAwsCognitoIdentityProviderServiceTagResource();
        else otherwise(Value);
    }
}
