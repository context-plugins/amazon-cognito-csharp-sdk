using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetClientToken>))]
public sealed class XAmzTargetGetClientToken : OpenStringEnum<XAmzTargetGetClientToken>
{
    private XAmzTargetGetClientToken(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetClientToken AwsCognitoIdentityProviderServiceGetClientToken = new(
        "AWSCognitoIdentityProviderService.GetClientToken");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceGetClientToken,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceGetClientToken => onAwsCognitoIdentityProviderServiceGetClientToken(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceGetClientToken, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceGetClientToken) onAwsCognitoIdentityProviderServiceGetClientToken();
        else otherwise(Value);
    }
}
