using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminRemoveUserFromGroup>))]
public sealed class XAmzTargetAdminRemoveUserFromGroup : OpenStringEnum<XAmzTargetAdminRemoveUserFromGroup>
{
    private XAmzTargetAdminRemoveUserFromGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminRemoveUserFromGroup AwsCognitoIdentityProviderServiceAdminRemoveUserFromGroup = new(
        "AWSCognitoIdentityProviderService.AdminRemoveUserFromGroup");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminRemoveUserFromGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminRemoveUserFromGroup => onAwsCognitoIdentityProviderServiceAdminRemoveUserFromGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminRemoveUserFromGroup, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminRemoveUserFromGroup) onAwsCognitoIdentityProviderServiceAdminRemoveUserFromGroup();
        else otherwise(Value);
    }
}
