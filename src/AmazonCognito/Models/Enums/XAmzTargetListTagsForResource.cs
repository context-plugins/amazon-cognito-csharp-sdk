using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTagsForResource>))]
public sealed class XAmzTargetListTagsForResource : OpenStringEnum<XAmzTargetListTagsForResource>
{
    private XAmzTargetListTagsForResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTagsForResource AwsCognitoIdentityProviderServiceListTagsForResource = new(
        "AWSCognitoIdentityProviderService.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceListTagsForResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceListTagsForResource => onAwsCognitoIdentityProviderServiceListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceListTagsForResource, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceListTagsForResource) onAwsCognitoIdentityProviderServiceListTagsForResource();
        else otherwise(Value);
    }
}
