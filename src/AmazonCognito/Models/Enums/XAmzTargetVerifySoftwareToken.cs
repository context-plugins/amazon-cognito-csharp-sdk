using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetVerifySoftwareToken>))]
public sealed class XAmzTargetVerifySoftwareToken : OpenStringEnum<XAmzTargetVerifySoftwareToken>
{
    private XAmzTargetVerifySoftwareToken(string value) : base(value)
    {
    }

    public static readonly XAmzTargetVerifySoftwareToken AwsCognitoIdentityProviderServiceVerifySoftwareToken = new(
        "AWSCognitoIdentityProviderService.VerifySoftwareToken");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceVerifySoftwareToken,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceVerifySoftwareToken => onAwsCognitoIdentityProviderServiceVerifySoftwareToken(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceVerifySoftwareToken, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceVerifySoftwareToken) onAwsCognitoIdentityProviderServiceVerifySoftwareToken();
        else otherwise(Value);
    }
}
