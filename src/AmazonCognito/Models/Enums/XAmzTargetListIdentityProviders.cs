using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListIdentityProviders>))]
public sealed class XAmzTargetListIdentityProviders : OpenStringEnum<XAmzTargetListIdentityProviders>
{
    private XAmzTargetListIdentityProviders(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListIdentityProviders AwsCognitoIdentityProviderServiceListIdentityProviders = new(
        "AWSCognitoIdentityProviderService.ListIdentityProviders");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceListIdentityProviders,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceListIdentityProviders => onAwsCognitoIdentityProviderServiceListIdentityProviders(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceListIdentityProviders, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceListIdentityProviders) onAwsCognitoIdentityProviderServiceListIdentityProviders();
        else otherwise(Value);
    }
}
