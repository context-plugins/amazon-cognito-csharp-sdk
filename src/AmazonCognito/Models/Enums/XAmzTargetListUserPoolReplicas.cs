using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListUserPoolReplicas>))]
public sealed class XAmzTargetListUserPoolReplicas : OpenStringEnum<XAmzTargetListUserPoolReplicas>
{
    private XAmzTargetListUserPoolReplicas(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListUserPoolReplicas AwsCognitoIdentityProviderServiceListUserPoolReplicas = new(
        "AWSCognitoIdentityProviderService.ListUserPoolReplicas");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceListUserPoolReplicas,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceListUserPoolReplicas => onAwsCognitoIdentityProviderServiceListUserPoolReplicas(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceListUserPoolReplicas, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceListUserPoolReplicas) onAwsCognitoIdentityProviderServiceListUserPoolReplicas();
        else otherwise(Value);
    }
}
