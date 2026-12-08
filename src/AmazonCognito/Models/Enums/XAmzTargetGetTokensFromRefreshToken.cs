using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetTokensFromRefreshToken>))]
public sealed class XAmzTargetGetTokensFromRefreshToken : OpenStringEnum<XAmzTargetGetTokensFromRefreshToken>
{
    private XAmzTargetGetTokensFromRefreshToken(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetTokensFromRefreshToken AwsCognitoIdentityProviderServiceGetTokensFromRefreshToken = new(
        "AWSCognitoIdentityProviderService.GetTokensFromRefreshToken");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceGetTokensFromRefreshToken,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceGetTokensFromRefreshToken => onAwsCognitoIdentityProviderServiceGetTokensFromRefreshToken(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceGetTokensFromRefreshToken, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceGetTokensFromRefreshToken) onAwsCognitoIdentityProviderServiceGetTokensFromRefreshToken();
        else otherwise(Value);
    }
}
