using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateUserPoolReplica>))]
public sealed class XAmzTargetUpdateUserPoolReplica : OpenStringEnum<XAmzTargetUpdateUserPoolReplica>
{
    private XAmzTargetUpdateUserPoolReplica(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateUserPoolReplica AwsCognitoIdentityProviderServiceUpdateUserPoolReplica = new(
        "AWSCognitoIdentityProviderService.UpdateUserPoolReplica");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceUpdateUserPoolReplica,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceUpdateUserPoolReplica => onAwsCognitoIdentityProviderServiceUpdateUserPoolReplica(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceUpdateUserPoolReplica, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceUpdateUserPoolReplica) onAwsCognitoIdentityProviderServiceUpdateUserPoolReplica();
        else otherwise(Value);
    }
}
