using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateUserPoolDomain>))]
public sealed class XAmzTargetUpdateUserPoolDomain : OpenStringEnum<XAmzTargetUpdateUserPoolDomain>
{
    private XAmzTargetUpdateUserPoolDomain(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateUserPoolDomain AwsCognitoIdentityProviderServiceUpdateUserPoolDomain = new(
        "AWSCognitoIdentityProviderService.UpdateUserPoolDomain");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceUpdateUserPoolDomain,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceUpdateUserPoolDomain => onAwsCognitoIdentityProviderServiceUpdateUserPoolDomain(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceUpdateUserPoolDomain, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceUpdateUserPoolDomain) onAwsCognitoIdentityProviderServiceUpdateUserPoolDomain();
        else otherwise(Value);
    }
}
