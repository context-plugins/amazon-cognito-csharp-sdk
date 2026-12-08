using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminAddUserToGroup>))]
public sealed class XAmzTargetAdminAddUserToGroup : OpenStringEnum<XAmzTargetAdminAddUserToGroup>
{
    private XAmzTargetAdminAddUserToGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminAddUserToGroup AwsCognitoIdentityProviderServiceAdminAddUserToGroup = new(
        "AWSCognitoIdentityProviderService.AdminAddUserToGroup");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminAddUserToGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminAddUserToGroup => onAwsCognitoIdentityProviderServiceAdminAddUserToGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminAddUserToGroup, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminAddUserToGroup) onAwsCognitoIdentityProviderServiceAdminAddUserToGroup();
        else otherwise(Value);
    }
}
