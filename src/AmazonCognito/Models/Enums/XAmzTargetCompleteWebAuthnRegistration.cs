using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCompleteWebAuthnRegistration>))]
public sealed class XAmzTargetCompleteWebAuthnRegistration : OpenStringEnum<XAmzTargetCompleteWebAuthnRegistration>
{
    private XAmzTargetCompleteWebAuthnRegistration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCompleteWebAuthnRegistration AwsCognitoIdentityProviderServiceCompleteWebAuthnRegistration = new(
        "AWSCognitoIdentityProviderService.CompleteWebAuthnRegistration");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceCompleteWebAuthnRegistration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceCompleteWebAuthnRegistration => onAwsCognitoIdentityProviderServiceCompleteWebAuthnRegistration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceCompleteWebAuthnRegistration, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceCompleteWebAuthnRegistration) onAwsCognitoIdentityProviderServiceCompleteWebAuthnRegistration();
        else otherwise(Value);
    }
}
