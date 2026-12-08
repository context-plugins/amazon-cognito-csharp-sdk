using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminListUserSessions>))]
public sealed class XAmzTargetAdminListUserSessions : OpenStringEnum<XAmzTargetAdminListUserSessions>
{
    private XAmzTargetAdminListUserSessions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminListUserSessions AwsCognitoIdentityProviderServiceAdminListUserSessions = new(
        "AWSCognitoIdentityProviderService.AdminListUserSessions");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminListUserSessions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminListUserSessions => onAwsCognitoIdentityProviderServiceAdminListUserSessions(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminListUserSessions, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminListUserSessions) onAwsCognitoIdentityProviderServiceAdminListUserSessions();
        else otherwise(Value);
    }
}
