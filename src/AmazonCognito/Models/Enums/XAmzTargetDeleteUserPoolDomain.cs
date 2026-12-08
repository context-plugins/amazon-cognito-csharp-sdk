using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteUserPoolDomain>))]
public sealed class XAmzTargetDeleteUserPoolDomain : OpenStringEnum<XAmzTargetDeleteUserPoolDomain>
{
    private XAmzTargetDeleteUserPoolDomain(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteUserPoolDomain AwsCognitoIdentityProviderServiceDeleteUserPoolDomain = new(
        "AWSCognitoIdentityProviderService.DeleteUserPoolDomain");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceDeleteUserPoolDomain,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceDeleteUserPoolDomain => onAwsCognitoIdentityProviderServiceDeleteUserPoolDomain(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceDeleteUserPoolDomain, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceDeleteUserPoolDomain) onAwsCognitoIdentityProviderServiceDeleteUserPoolDomain();
        else otherwise(Value);
    }
}
