using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeUserPoolDomain>))]
public sealed class XAmzTargetDescribeUserPoolDomain : OpenStringEnum<XAmzTargetDescribeUserPoolDomain>
{
    private XAmzTargetDescribeUserPoolDomain(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeUserPoolDomain AwsCognitoIdentityProviderServiceDescribeUserPoolDomain = new(
        "AWSCognitoIdentityProviderService.DescribeUserPoolDomain");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceDescribeUserPoolDomain,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceDescribeUserPoolDomain => onAwsCognitoIdentityProviderServiceDescribeUserPoolDomain(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceDescribeUserPoolDomain, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceDescribeUserPoolDomain) onAwsCognitoIdentityProviderServiceDescribeUserPoolDomain();
        else otherwise(Value);
    }
}
