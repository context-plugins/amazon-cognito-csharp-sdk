using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetOpenIdToken>))]
public sealed class XAmzTargetGetOpenIdToken : OpenStringEnum<XAmzTargetGetOpenIdToken>
{
    private XAmzTargetGetOpenIdToken(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetOpenIdToken AwsCognitoIdentityServiceGetOpenIdToken = new(
        "AWSCognitoIdentityService.GetOpenIdToken");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityServiceGetOpenIdToken,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsCognitoIdentityServiceGetOpenIdToken => onAwsCognitoIdentityServiceGetOpenIdToken(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityServiceGetOpenIdToken, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityServiceGetOpenIdToken) onAwsCognitoIdentityServiceGetOpenIdToken();
        else otherwise(Value);
    }
}
