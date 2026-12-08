using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCognitoIdentityProviderUserPoolReplicaApi>))]
public sealed class XAmzTargetAmazonCognitoIdentityProviderUserPoolReplicaApi : OpenStringEnum<XAmzTargetAmazonCognitoIdentityProviderUserPoolReplicaApi>
{
    private XAmzTargetAmazonCognitoIdentityProviderUserPoolReplicaApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCognitoIdentityProviderUserPoolReplicaApi AwsCognitoIdentityProviderServiceCreateUserPoolReplica = new(
        "AWSCognitoIdentityProviderService.CreateUserPoolReplica");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceCreateUserPoolReplica,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceCreateUserPoolReplica => onAwsCognitoIdentityProviderServiceCreateUserPoolReplica(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceCreateUserPoolReplica, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceCreateUserPoolReplica) onAwsCognitoIdentityProviderServiceCreateUserPoolReplica();
        else otherwise(Value);
    }
}
