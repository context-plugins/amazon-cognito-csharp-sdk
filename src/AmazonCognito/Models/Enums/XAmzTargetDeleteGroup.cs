using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteGroup>))]
public sealed class XAmzTargetDeleteGroup : OpenStringEnum<XAmzTargetDeleteGroup>
{
    private XAmzTargetDeleteGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteGroup AwsCognitoIdentityProviderServiceDeleteGroup = new(
        "AWSCognitoIdentityProviderService.DeleteGroup");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceDeleteGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceDeleteGroup => onAwsCognitoIdentityProviderServiceDeleteGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceDeleteGroup, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityProviderServiceDeleteGroup) onAwsCognitoIdentityProviderServiceDeleteGroup();
        else otherwise(Value);
    }
}
