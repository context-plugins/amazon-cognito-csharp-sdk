using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteWebAuthnCredential>))]
public sealed class XAmzTargetDeleteWebAuthnCredential : OpenStringEnum<XAmzTargetDeleteWebAuthnCredential>
{
    private XAmzTargetDeleteWebAuthnCredential(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteWebAuthnCredential AwsCognitoIdentityProviderServiceDeleteWebAuthnCredential = new(
        "AWSCognitoIdentityProviderService.DeleteWebAuthnCredential");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceDeleteWebAuthnCredential,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceDeleteWebAuthnCredential => onAwsCognitoIdentityProviderServiceDeleteWebAuthnCredential(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceDeleteWebAuthnCredential, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceDeleteWebAuthnCredential) onAwsCognitoIdentityProviderServiceDeleteWebAuthnCredential();
        else otherwise(Value);
    }
}
