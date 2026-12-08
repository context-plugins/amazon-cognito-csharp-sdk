using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeResourceServer>))]
public sealed class XAmzTargetDescribeResourceServer : OpenStringEnum<XAmzTargetDescribeResourceServer>
{
    private XAmzTargetDescribeResourceServer(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeResourceServer AwsCognitoIdentityProviderServiceDescribeResourceServer = new(
        "AWSCognitoIdentityProviderService.DescribeResourceServer");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceDescribeResourceServer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceDescribeResourceServer => onAwsCognitoIdentityProviderServiceDescribeResourceServer(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceDescribeResourceServer, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceDescribeResourceServer) onAwsCognitoIdentityProviderServiceDescribeResourceServer();
        else otherwise(Value);
    }
}
