using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The method that Amazon Cognito used to send the code.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeliveryMediumCodeDeliveryDetailsType>))]
public sealed class DeliveryMediumCodeDeliveryDetailsType : OpenStringEnum<DeliveryMediumCodeDeliveryDetailsType>
{
    private DeliveryMediumCodeDeliveryDetailsType(string value) : base(value)
    {
    }

    public static readonly DeliveryMediumCodeDeliveryDetailsType Sms = new("SMS");

    public static readonly DeliveryMediumCodeDeliveryDetailsType Email = new("EMAIL");

    public TResult Match<TResult>(Func<TResult> onSms, Func<TResult> onEmail, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sms => onSms(),
            _ when this == Email => onEmail(),
            _ => otherwise(Value)
        };

    public void Match(Action onSms, Action onEmail, Action<string> otherwise)
    {
        if (this == Sms) onSms();
        else if (this == Email) onEmail();
        else otherwise(Value);
    }
}
