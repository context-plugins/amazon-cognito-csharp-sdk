using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateUserPoolClient>))]
public sealed class XAmzTargetUpdateUserPoolClient : OpenStringEnum<XAmzTargetUpdateUserPoolClient>
{
    private XAmzTargetUpdateUserPoolClient(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateUserPoolClient AwsCognitoIdentityProviderServiceUpdateUserPoolClient = new(
        "AWSCognitoIdentityProviderService.UpdateUserPoolClient");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceUpdateUserPoolClient,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceUpdateUserPoolClient => onAwsCognitoIdentityProviderServiceUpdateUserPoolClient(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceUpdateUserPoolClient, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceUpdateUserPoolClient) onAwsCognitoIdentityProviderServiceUpdateUserPoolClient();
        else otherwise(Value);
    }
}
