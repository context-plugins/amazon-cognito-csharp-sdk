using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeUserPoolClient>))]
public sealed class XAmzTargetDescribeUserPoolClient : OpenStringEnum<XAmzTargetDescribeUserPoolClient>
{
    private XAmzTargetDescribeUserPoolClient(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeUserPoolClient AwsCognitoIdentityProviderServiceDescribeUserPoolClient = new(
        "AWSCognitoIdentityProviderService.DescribeUserPoolClient");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceDescribeUserPoolClient,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceDescribeUserPoolClient => onAwsCognitoIdentityProviderServiceDescribeUserPoolClient(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceDescribeUserPoolClient, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceDescribeUserPoolClient) onAwsCognitoIdentityProviderServiceDescribeUserPoolClient();
        else otherwise(Value);
    }
}
