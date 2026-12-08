using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSetLogDeliveryConfiguration>))]
public sealed class XAmzTargetSetLogDeliveryConfiguration : OpenStringEnum<XAmzTargetSetLogDeliveryConfiguration>
{
    private XAmzTargetSetLogDeliveryConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSetLogDeliveryConfiguration AwsCognitoIdentityProviderServiceSetLogDeliveryConfiguration = new(
        "AWSCognitoIdentityProviderService.SetLogDeliveryConfiguration");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceSetLogDeliveryConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceSetLogDeliveryConfiguration => onAwsCognitoIdentityProviderServiceSetLogDeliveryConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceSetLogDeliveryConfiguration, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceSetLogDeliveryConfiguration) onAwsCognitoIdentityProviderServiceSetLogDeliveryConfiguration();
        else otherwise(Value);
    }
}
