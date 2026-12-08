using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetLogDeliveryConfiguration>))]
public sealed class XAmzTargetGetLogDeliveryConfiguration : OpenStringEnum<XAmzTargetGetLogDeliveryConfiguration>
{
    private XAmzTargetGetLogDeliveryConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetLogDeliveryConfiguration AwsCognitoIdentityProviderServiceGetLogDeliveryConfiguration = new(
        "AWSCognitoIdentityProviderService.GetLogDeliveryConfiguration");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceGetLogDeliveryConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceGetLogDeliveryConfiguration => onAwsCognitoIdentityProviderServiceGetLogDeliveryConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceGetLogDeliveryConfiguration, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceGetLogDeliveryConfiguration) onAwsCognitoIdentityProviderServiceGetLogDeliveryConfiguration();
        else otherwise(Value);
    }
}
