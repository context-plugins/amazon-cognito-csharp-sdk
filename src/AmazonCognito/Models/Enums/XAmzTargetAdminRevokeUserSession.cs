using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminRevokeUserSession>))]
public sealed class XAmzTargetAdminRevokeUserSession : OpenStringEnum<XAmzTargetAdminRevokeUserSession>
{
    private XAmzTargetAdminRevokeUserSession(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminRevokeUserSession AwsCognitoIdentityProviderServiceAdminRevokeUserSession = new(
        "AWSCognitoIdentityProviderService.AdminRevokeUserSession");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminRevokeUserSession,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminRevokeUserSession => onAwsCognitoIdentityProviderServiceAdminRevokeUserSession(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminRevokeUserSession, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminRevokeUserSession) onAwsCognitoIdentityProviderServiceAdminRevokeUserSession();
        else otherwise(Value);
    }
}
