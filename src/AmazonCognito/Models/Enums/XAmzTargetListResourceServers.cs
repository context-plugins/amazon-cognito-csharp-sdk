using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListResourceServers>))]
public sealed class XAmzTargetListResourceServers : OpenStringEnum<XAmzTargetListResourceServers>
{
    private XAmzTargetListResourceServers(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListResourceServers AwsCognitoIdentityProviderServiceListResourceServers = new(
        "AWSCognitoIdentityProviderService.ListResourceServers");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceListResourceServers,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceListResourceServers => onAwsCognitoIdentityProviderServiceListResourceServers(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceListResourceServers, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceListResourceServers) onAwsCognitoIdentityProviderServiceListResourceServers();
        else otherwise(Value);
    }
}
