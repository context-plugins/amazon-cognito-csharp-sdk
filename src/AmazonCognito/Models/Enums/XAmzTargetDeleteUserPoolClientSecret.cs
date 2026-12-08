using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteUserPoolClientSecret>))]
public sealed class XAmzTargetDeleteUserPoolClientSecret : OpenStringEnum<XAmzTargetDeleteUserPoolClientSecret>
{
    private XAmzTargetDeleteUserPoolClientSecret(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteUserPoolClientSecret AwsCognitoIdentityProviderServiceDeleteUserPoolClientSecret = new(
        "AWSCognitoIdentityProviderService.DeleteUserPoolClientSecret");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceDeleteUserPoolClientSecret,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceDeleteUserPoolClientSecret => onAwsCognitoIdentityProviderServiceDeleteUserPoolClientSecret(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceDeleteUserPoolClientSecret, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceDeleteUserPoolClientSecret) onAwsCognitoIdentityProviderServiceDeleteUserPoolClientSecret();
        else otherwise(Value);
    }
}
