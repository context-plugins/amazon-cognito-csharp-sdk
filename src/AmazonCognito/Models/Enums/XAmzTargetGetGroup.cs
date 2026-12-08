using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetGroup>))]
public sealed class XAmzTargetGetGroup : OpenStringEnum<XAmzTargetGetGroup>
{
    private XAmzTargetGetGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetGroup AwsCognitoIdentityProviderServiceGetGroup = new(
        "AWSCognitoIdentityProviderService.GetGroup");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceGetGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsCognitoIdentityProviderServiceGetGroup => onAwsCognitoIdentityProviderServiceGetGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceGetGroup, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityProviderServiceGetGroup) onAwsCognitoIdentityProviderServiceGetGroup();
        else otherwise(Value);
    }
}
