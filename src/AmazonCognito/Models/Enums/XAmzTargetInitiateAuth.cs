using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetInitiateAuth>))]
public sealed class XAmzTargetInitiateAuth : OpenStringEnum<XAmzTargetInitiateAuth>
{
    private XAmzTargetInitiateAuth(string value) : base(value)
    {
    }

    public static readonly XAmzTargetInitiateAuth AwsCognitoIdentityProviderServiceInitiateAuth = new(
        "AWSCognitoIdentityProviderService.InitiateAuth");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceInitiateAuth,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceInitiateAuth => onAwsCognitoIdentityProviderServiceInitiateAuth(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceInitiateAuth, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityProviderServiceInitiateAuth) onAwsCognitoIdentityProviderServiceInitiateAuth();
        else otherwise(Value);
    }
}
