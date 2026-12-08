using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSetUserPoolClientSessionConfiguration>))]
public sealed class XAmzTargetSetUserPoolClientSessionConfiguration : OpenStringEnum<XAmzTargetSetUserPoolClientSessionConfiguration>
{
    private XAmzTargetSetUserPoolClientSessionConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSetUserPoolClientSessionConfiguration AwsCognitoIdentityProviderServiceSetUserPoolClientSessionConfiguration = new(
        "AWSCognitoIdentityProviderService.SetUserPoolClientSessionConfiguration");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceSetUserPoolClientSessionConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceSetUserPoolClientSessionConfiguration => onAwsCognitoIdentityProviderServiceSetUserPoolClientSessionConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceSetUserPoolClientSessionConfiguration,
        Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceSetUserPoolClientSessionConfiguration) onAwsCognitoIdentityProviderServiceSetUserPoolClientSessionConfiguration();
        else otherwise(Value);
    }
}
