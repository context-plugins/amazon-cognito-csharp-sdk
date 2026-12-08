using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateIdentityProvider>))]
public sealed class XAmzTargetCreateIdentityProvider : OpenStringEnum<XAmzTargetCreateIdentityProvider>
{
    private XAmzTargetCreateIdentityProvider(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateIdentityProvider AwsCognitoIdentityProviderServiceCreateIdentityProvider = new(
        "AWSCognitoIdentityProviderService.CreateIdentityProvider");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceCreateIdentityProvider,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceCreateIdentityProvider => onAwsCognitoIdentityProviderServiceCreateIdentityProvider(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceCreateIdentityProvider, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceCreateIdentityProvider) onAwsCognitoIdentityProviderServiceCreateIdentityProvider();
        else otherwise(Value);
    }
}
