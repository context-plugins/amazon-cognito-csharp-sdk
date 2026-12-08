using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateGroup>))]
public sealed class XAmzTargetCreateGroup : OpenStringEnum<XAmzTargetCreateGroup>
{
    private XAmzTargetCreateGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateGroup AwsCognitoIdentityProviderServiceCreateGroup = new(
        "AWSCognitoIdentityProviderService.CreateGroup");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceCreateGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceCreateGroup => onAwsCognitoIdentityProviderServiceCreateGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceCreateGroup, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityProviderServiceCreateGroup) onAwsCognitoIdentityProviderServiceCreateGroup();
        else otherwise(Value);
    }
}
