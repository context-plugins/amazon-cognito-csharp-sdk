using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateGroup>))]
public sealed class XAmzTargetUpdateGroup : OpenStringEnum<XAmzTargetUpdateGroup>
{
    private XAmzTargetUpdateGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateGroup AwsCognitoIdentityProviderServiceUpdateGroup = new(
        "AWSCognitoIdentityProviderService.UpdateGroup");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceUpdateGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceUpdateGroup => onAwsCognitoIdentityProviderServiceUpdateGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceUpdateGroup, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityProviderServiceUpdateGroup) onAwsCognitoIdentityProviderServiceUpdateGroup();
        else otherwise(Value);
    }
}
