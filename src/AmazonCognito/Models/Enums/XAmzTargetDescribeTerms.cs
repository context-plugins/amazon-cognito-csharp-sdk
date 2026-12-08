using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeTerms>))]
public sealed class XAmzTargetDescribeTerms : OpenStringEnum<XAmzTargetDescribeTerms>
{
    private XAmzTargetDescribeTerms(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeTerms AwsCognitoIdentityProviderServiceDescribeTerms = new(
        "AWSCognitoIdentityProviderService.DescribeTerms");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceDescribeTerms,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceDescribeTerms => onAwsCognitoIdentityProviderServiceDescribeTerms(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceDescribeTerms, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityProviderServiceDescribeTerms) onAwsCognitoIdentityProviderServiceDescribeTerms();
        else otherwise(Value);
    }
}
