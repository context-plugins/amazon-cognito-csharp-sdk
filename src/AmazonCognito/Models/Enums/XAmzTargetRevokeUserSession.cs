using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRevokeUserSession>))]
public sealed class XAmzTargetRevokeUserSession : OpenStringEnum<XAmzTargetRevokeUserSession>
{
    private XAmzTargetRevokeUserSession(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRevokeUserSession AwsCognitoIdentityProviderServiceRevokeUserSession = new(
        "AWSCognitoIdentityProviderService.RevokeUserSession");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceRevokeUserSession,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceRevokeUserSession => onAwsCognitoIdentityProviderServiceRevokeUserSession(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceRevokeUserSession, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceRevokeUserSession) onAwsCognitoIdentityProviderServiceRevokeUserSession();
        else otherwise(Value);
    }
}
