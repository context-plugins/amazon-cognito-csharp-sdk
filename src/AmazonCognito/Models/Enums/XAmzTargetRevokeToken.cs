using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRevokeToken>))]
public sealed class XAmzTargetRevokeToken : OpenStringEnum<XAmzTargetRevokeToken>
{
    private XAmzTargetRevokeToken(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRevokeToken AwsCognitoIdentityProviderServiceRevokeToken = new(
        "AWSCognitoIdentityProviderService.RevokeToken");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceRevokeToken,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceRevokeToken => onAwsCognitoIdentityProviderServiceRevokeToken(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceRevokeToken, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityProviderServiceRevokeToken) onAwsCognitoIdentityProviderServiceRevokeToken();
        else otherwise(Value);
    }
}
