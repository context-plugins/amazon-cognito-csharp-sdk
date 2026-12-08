using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateUserPoolDomain>))]
public sealed class XAmzTargetCreateUserPoolDomain : OpenStringEnum<XAmzTargetCreateUserPoolDomain>
{
    private XAmzTargetCreateUserPoolDomain(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateUserPoolDomain AwsCognitoIdentityProviderServiceCreateUserPoolDomain = new(
        "AWSCognitoIdentityProviderService.CreateUserPoolDomain");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceCreateUserPoolDomain,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceCreateUserPoolDomain => onAwsCognitoIdentityProviderServiceCreateUserPoolDomain(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceCreateUserPoolDomain, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceCreateUserPoolDomain) onAwsCognitoIdentityProviderServiceCreateUserPoolDomain();
        else otherwise(Value);
    }
}
