using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartWebAuthnRegistration>))]
public sealed class XAmzTargetStartWebAuthnRegistration : OpenStringEnum<XAmzTargetStartWebAuthnRegistration>
{
    private XAmzTargetStartWebAuthnRegistration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartWebAuthnRegistration AwsCognitoIdentityProviderServiceStartWebAuthnRegistration = new(
        "AWSCognitoIdentityProviderService.StartWebAuthnRegistration");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceStartWebAuthnRegistration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceStartWebAuthnRegistration => onAwsCognitoIdentityProviderServiceStartWebAuthnRegistration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceStartWebAuthnRegistration, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceStartWebAuthnRegistration) onAwsCognitoIdentityProviderServiceStartWebAuthnRegistration();
        else otherwise(Value);
    }
}
