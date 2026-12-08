using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The configuration of verification emails to contain a clickable link or a verification code. For link, your template body must contain link text in the format {##Click here##}. "Click here" in the example is a customizable string. For code, your template body must contain a code placeholder in the format {####}.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DefaultEmailOption>))]
public sealed class DefaultEmailOption : OpenStringEnum<DefaultEmailOption>
{
    private DefaultEmailOption(string value) : base(value)
    {
    }

    public static readonly DefaultEmailOption ConfirmWithLink = new("CONFIRM_WITH_LINK");

    public static readonly DefaultEmailOption ConfirmWithCode = new("CONFIRM_WITH_CODE");

    public TResult Match<TResult>(Func<TResult> onConfirmWithLink,
        Func<TResult> onConfirmWithCode,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ConfirmWithLink => onConfirmWithLink(),
            _ when this == ConfirmWithCode => onConfirmWithCode(),
            _ => otherwise(Value)
        };

    public void Match(Action onConfirmWithLink, Action onConfirmWithCode, Action<string> otherwise)
    {
        if (this == ConfirmWithLink) onConfirmWithLink();
        else if (this == ConfirmWithCode) onConfirmWithCode();
        else otherwise(Value);
    }
}
