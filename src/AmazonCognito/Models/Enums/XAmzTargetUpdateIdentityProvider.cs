using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateIdentityProvider>))]
public sealed class XAmzTargetUpdateIdentityProvider : OpenStringEnum<XAmzTargetUpdateIdentityProvider>
{
    private XAmzTargetUpdateIdentityProvider(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateIdentityProvider AwsCognitoIdentityProviderServiceUpdateIdentityProvider = new(
        "AWSCognitoIdentityProviderService.UpdateIdentityProvider");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceUpdateIdentityProvider,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceUpdateIdentityProvider => onAwsCognitoIdentityProviderServiceUpdateIdentityProvider(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceUpdateIdentityProvider, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceUpdateIdentityProvider) onAwsCognitoIdentityProviderServiceUpdateIdentityProvider();
        else otherwise(Value);
    }
}
