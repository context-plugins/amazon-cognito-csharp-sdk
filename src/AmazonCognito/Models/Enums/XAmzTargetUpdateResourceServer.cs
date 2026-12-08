using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateResourceServer>))]
public sealed class XAmzTargetUpdateResourceServer : OpenStringEnum<XAmzTargetUpdateResourceServer>
{
    private XAmzTargetUpdateResourceServer(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateResourceServer AwsCognitoIdentityProviderServiceUpdateResourceServer = new(
        "AWSCognitoIdentityProviderService.UpdateResourceServer");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceUpdateResourceServer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceUpdateResourceServer => onAwsCognitoIdentityProviderServiceUpdateResourceServer(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceUpdateResourceServer, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceUpdateResourceServer) onAwsCognitoIdentityProviderServiceUpdateResourceServer();
        else otherwise(Value);
    }
}
