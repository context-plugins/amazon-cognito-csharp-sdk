using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCognitoIdentityProviderUserPoolClientSecretApi>))]
public sealed class XAmzTargetAmazonCognitoIdentityProviderUserPoolClientSecretApi : OpenStringEnum<XAmzTargetAmazonCognitoIdentityProviderUserPoolClientSecretApi>
{
    private XAmzTargetAmazonCognitoIdentityProviderUserPoolClientSecretApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCognitoIdentityProviderUserPoolClientSecretApi AwsCognitoIdentityProviderServiceAddUserPoolClientSecret = new(
        "AWSCognitoIdentityProviderService.AddUserPoolClientSecret");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAddUserPoolClientSecret,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAddUserPoolClientSecret => onAwsCognitoIdentityProviderServiceAddUserPoolClientSecret(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAddUserPoolClientSecret, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAddUserPoolClientSecret) onAwsCognitoIdentityProviderServiceAddUserPoolClientSecret();
        else otherwise(Value);
    }
}
