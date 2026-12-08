using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetUserPoolSessionConfiguration>))]
public sealed class XAmzTargetGetUserPoolSessionConfiguration : OpenStringEnum<XAmzTargetGetUserPoolSessionConfiguration>
{
    private XAmzTargetGetUserPoolSessionConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetUserPoolSessionConfiguration AwsCognitoIdentityProviderServiceGetUserPoolSessionConfiguration = new(
        "AWSCognitoIdentityProviderService.GetUserPoolSessionConfiguration");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceGetUserPoolSessionConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceGetUserPoolSessionConfiguration => onAwsCognitoIdentityProviderServiceGetUserPoolSessionConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceGetUserPoolSessionConfiguration,
        Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceGetUserPoolSessionConfiguration) onAwsCognitoIdentityProviderServiceGetUserPoolSessionConfiguration();
        else otherwise(Value);
    }
}
