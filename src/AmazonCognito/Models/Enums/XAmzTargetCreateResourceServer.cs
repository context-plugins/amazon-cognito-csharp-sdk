using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateResourceServer>))]
public sealed class XAmzTargetCreateResourceServer : OpenStringEnum<XAmzTargetCreateResourceServer>
{
    private XAmzTargetCreateResourceServer(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateResourceServer AwsCognitoIdentityProviderServiceCreateResourceServer = new(
        "AWSCognitoIdentityProviderService.CreateResourceServer");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceCreateResourceServer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceCreateResourceServer => onAwsCognitoIdentityProviderServiceCreateResourceServer(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceCreateResourceServer, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceCreateResourceServer) onAwsCognitoIdentityProviderServiceCreateResourceServer();
        else otherwise(Value);
    }
}
