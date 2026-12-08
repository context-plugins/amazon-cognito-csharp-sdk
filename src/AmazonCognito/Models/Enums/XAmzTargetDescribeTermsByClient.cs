using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeTermsByClient>))]
public sealed class XAmzTargetDescribeTermsByClient : OpenStringEnum<XAmzTargetDescribeTermsByClient>
{
    private XAmzTargetDescribeTermsByClient(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeTermsByClient AwsCognitoIdentityProviderServiceDescribeTermsByClient = new(
        "AWSCognitoIdentityProviderService.DescribeTermsByClient");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceDescribeTermsByClient,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceDescribeTermsByClient => onAwsCognitoIdentityProviderServiceDescribeTermsByClient(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceDescribeTermsByClient, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceDescribeTermsByClient) onAwsCognitoIdentityProviderServiceDescribeTermsByClient();
        else otherwise(Value);
    }
}
