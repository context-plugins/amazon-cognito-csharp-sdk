using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListUserPoolClients>))]
public sealed class XAmzTargetListUserPoolClients : OpenStringEnum<XAmzTargetListUserPoolClients>
{
    private XAmzTargetListUserPoolClients(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListUserPoolClients AwsCognitoIdentityProviderServiceListUserPoolClients = new(
        "AWSCognitoIdentityProviderService.ListUserPoolClients");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceListUserPoolClients,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceListUserPoolClients => onAwsCognitoIdentityProviderServiceListUserPoolClients(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceListUserPoolClients, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceListUserPoolClients) onAwsCognitoIdentityProviderServiceListUserPoolClients();
        else otherwise(Value);
    }
}
