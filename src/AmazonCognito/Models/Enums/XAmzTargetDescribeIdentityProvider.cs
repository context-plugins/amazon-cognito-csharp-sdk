using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeIdentityProvider>))]
public sealed class XAmzTargetDescribeIdentityProvider : OpenStringEnum<XAmzTargetDescribeIdentityProvider>
{
    private XAmzTargetDescribeIdentityProvider(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeIdentityProvider AwsCognitoIdentityProviderServiceDescribeIdentityProvider = new(
        "AWSCognitoIdentityProviderService.DescribeIdentityProvider");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceDescribeIdentityProvider,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceDescribeIdentityProvider => onAwsCognitoIdentityProviderServiceDescribeIdentityProvider(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceDescribeIdentityProvider, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceDescribeIdentityProvider) onAwsCognitoIdentityProviderServiceDescribeIdentityProvider();
        else otherwise(Value);
    }
}
