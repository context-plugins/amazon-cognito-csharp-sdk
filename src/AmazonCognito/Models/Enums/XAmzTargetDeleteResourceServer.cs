using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteResourceServer>))]
public sealed class XAmzTargetDeleteResourceServer : OpenStringEnum<XAmzTargetDeleteResourceServer>
{
    private XAmzTargetDeleteResourceServer(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteResourceServer AwsCognitoIdentityProviderServiceDeleteResourceServer = new(
        "AWSCognitoIdentityProviderService.DeleteResourceServer");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceDeleteResourceServer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceDeleteResourceServer => onAwsCognitoIdentityProviderServiceDeleteResourceServer(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceDeleteResourceServer, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceDeleteResourceServer) onAwsCognitoIdentityProviderServiceDeleteResourceServer();
        else otherwise(Value);
    }
}
