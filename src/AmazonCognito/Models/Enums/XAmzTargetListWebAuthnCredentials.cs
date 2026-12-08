using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListWebAuthnCredentials>))]
public sealed class XAmzTargetListWebAuthnCredentials : OpenStringEnum<XAmzTargetListWebAuthnCredentials>
{
    private XAmzTargetListWebAuthnCredentials(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListWebAuthnCredentials AwsCognitoIdentityProviderServiceListWebAuthnCredentials = new(
        "AWSCognitoIdentityProviderService.ListWebAuthnCredentials");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceListWebAuthnCredentials,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceListWebAuthnCredentials => onAwsCognitoIdentityProviderServiceListWebAuthnCredentials(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceListWebAuthnCredentials, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceListWebAuthnCredentials) onAwsCognitoIdentityProviderServiceListWebAuthnCredentials();
        else otherwise(Value);
    }
}
