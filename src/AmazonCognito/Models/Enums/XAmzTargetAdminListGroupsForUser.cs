using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminListGroupsForUser>))]
public sealed class XAmzTargetAdminListGroupsForUser : OpenStringEnum<XAmzTargetAdminListGroupsForUser>
{
    private XAmzTargetAdminListGroupsForUser(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminListGroupsForUser AwsCognitoIdentityProviderServiceAdminListGroupsForUser = new(
        "AWSCognitoIdentityProviderService.AdminListGroupsForUser");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminListGroupsForUser,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminListGroupsForUser => onAwsCognitoIdentityProviderServiceAdminListGroupsForUser(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminListGroupsForUser, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminListGroupsForUser) onAwsCognitoIdentityProviderServiceAdminListGroupsForUser();
        else otherwise(Value);
    }
}
