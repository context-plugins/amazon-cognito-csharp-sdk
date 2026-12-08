using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The delivery medium to send the MFA code. You can use this parameter to set only the SMS delivery medium value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeliveryMedium>))]
public sealed class DeliveryMedium : OpenStringEnum<DeliveryMedium>
{
    private DeliveryMedium(string value) : base(value)
    {
    }

    public static readonly DeliveryMedium Sms = new("SMS");

    public static readonly DeliveryMedium Email = new("EMAIL");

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
