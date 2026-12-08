using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetUserPoolClientSessionConfiguration>))]
public sealed class XAmzTargetGetUserPoolClientSessionConfiguration : OpenStringEnum<XAmzTargetGetUserPoolClientSessionConfiguration>
{
    private XAmzTargetGetUserPoolClientSessionConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetUserPoolClientSessionConfiguration AwsCognitoIdentityProviderServiceGetUserPoolClientSessionConfiguration = new(
        "AWSCognitoIdentityProviderService.GetUserPoolClientSessionConfiguration");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceGetUserPoolClientSessionConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceGetUserPoolClientSessionConfiguration => onAwsCognitoIdentityProviderServiceGetUserPoolClientSessionConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceGetUserPoolClientSessionConfiguration,
        Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceGetUserPoolClientSessionConfiguration) onAwsCognitoIdentityProviderServiceGetUserPoolClientSessionConfiguration();
        else otherwise(Value);
    }
}
