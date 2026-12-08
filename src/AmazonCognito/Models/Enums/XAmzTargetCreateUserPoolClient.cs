using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateUserPoolClient>))]
public sealed class XAmzTargetCreateUserPoolClient : OpenStringEnum<XAmzTargetCreateUserPoolClient>
{
    private XAmzTargetCreateUserPoolClient(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateUserPoolClient AwsCognitoIdentityProviderServiceCreateUserPoolClient = new(
        "AWSCognitoIdentityProviderService.CreateUserPoolClient");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceCreateUserPoolClient,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceCreateUserPoolClient => onAwsCognitoIdentityProviderServiceCreateUserPoolClient(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceCreateUserPoolClient, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceCreateUserPoolClient) onAwsCognitoIdentityProviderServiceCreateUserPoolClient();
        else otherwise(Value);
    }
}
