using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListUsersInGroup>))]
public sealed class XAmzTargetListUsersInGroup : OpenStringEnum<XAmzTargetListUsersInGroup>
{
    private XAmzTargetListUsersInGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListUsersInGroup AwsCognitoIdentityProviderServiceListUsersInGroup = new(
        "AWSCognitoIdentityProviderService.ListUsersInGroup");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceListUsersInGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceListUsersInGroup => onAwsCognitoIdentityProviderServiceListUsersInGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceListUsersInGroup, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceListUsersInGroup) onAwsCognitoIdentityProviderServiceListUsersInGroup();
        else otherwise(Value);
    }
}
