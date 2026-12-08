using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteIdentityProvider>))]
public sealed class XAmzTargetDeleteIdentityProvider : OpenStringEnum<XAmzTargetDeleteIdentityProvider>
{
    private XAmzTargetDeleteIdentityProvider(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteIdentityProvider AwsCognitoIdentityProviderServiceDeleteIdentityProvider = new(
        "AWSCognitoIdentityProviderService.DeleteIdentityProvider");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceDeleteIdentityProvider,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceDeleteIdentityProvider => onAwsCognitoIdentityProviderServiceDeleteIdentityProvider(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceDeleteIdentityProvider, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceDeleteIdentityProvider) onAwsCognitoIdentityProviderServiceDeleteIdentityProvider();
        else otherwise(Value);
    }
}
