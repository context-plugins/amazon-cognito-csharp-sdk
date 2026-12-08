using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteUserPoolClient>))]
public sealed class XAmzTargetDeleteUserPoolClient : OpenStringEnum<XAmzTargetDeleteUserPoolClient>
{
    private XAmzTargetDeleteUserPoolClient(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteUserPoolClient AwsCognitoIdentityProviderServiceDeleteUserPoolClient = new(
        "AWSCognitoIdentityProviderService.DeleteUserPoolClient");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceDeleteUserPoolClient,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceDeleteUserPoolClient => onAwsCognitoIdentityProviderServiceDeleteUserPoolClient(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceDeleteUserPoolClient, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceDeleteUserPoolClient) onAwsCognitoIdentityProviderServiceDeleteUserPoolClient();
        else otherwise(Value);
    }
}
