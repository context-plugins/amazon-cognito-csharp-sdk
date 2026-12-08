using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSetUserPoolSessionConfiguration>))]
public sealed class XAmzTargetSetUserPoolSessionConfiguration : OpenStringEnum<XAmzTargetSetUserPoolSessionConfiguration>
{
    private XAmzTargetSetUserPoolSessionConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSetUserPoolSessionConfiguration AwsCognitoIdentityProviderServiceSetUserPoolSessionConfiguration = new(
        "AWSCognitoIdentityProviderService.SetUserPoolSessionConfiguration");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceSetUserPoolSessionConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceSetUserPoolSessionConfiguration => onAwsCognitoIdentityProviderServiceSetUserPoolSessionConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceSetUserPoolSessionConfiguration,
        Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceSetUserPoolSessionConfiguration) onAwsCognitoIdentityProviderServiceSetUserPoolSessionConfiguration();
        else otherwise(Value);
    }
}
