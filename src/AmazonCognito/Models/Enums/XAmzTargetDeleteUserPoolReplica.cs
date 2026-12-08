using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteUserPoolReplica>))]
public sealed class XAmzTargetDeleteUserPoolReplica : OpenStringEnum<XAmzTargetDeleteUserPoolReplica>
{
    private XAmzTargetDeleteUserPoolReplica(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteUserPoolReplica AwsCognitoIdentityProviderServiceDeleteUserPoolReplica = new(
        "AWSCognitoIdentityProviderService.DeleteUserPoolReplica");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceDeleteUserPoolReplica,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceDeleteUserPoolReplica => onAwsCognitoIdentityProviderServiceDeleteUserPoolReplica(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceDeleteUserPoolReplica, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceDeleteUserPoolReplica) onAwsCognitoIdentityProviderServiceDeleteUserPoolReplica();
        else otherwise(Value);
    }
}
