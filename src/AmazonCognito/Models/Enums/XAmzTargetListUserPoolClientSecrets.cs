using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListUserPoolClientSecrets>))]
public sealed class XAmzTargetListUserPoolClientSecrets : OpenStringEnum<XAmzTargetListUserPoolClientSecrets>
{
    private XAmzTargetListUserPoolClientSecrets(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListUserPoolClientSecrets AwsCognitoIdentityProviderServiceListUserPoolClientSecrets = new(
        "AWSCognitoIdentityProviderService.ListUserPoolClientSecrets");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceListUserPoolClientSecrets,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceListUserPoolClientSecrets => onAwsCognitoIdentityProviderServiceListUserPoolClientSecrets(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceListUserPoolClientSecrets, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceListUserPoolClientSecrets) onAwsCognitoIdentityProviderServiceListUserPoolClientSecrets();
        else otherwise(Value);
    }
}
