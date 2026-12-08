using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The data format of the values for your attribute. When you choose an AttributeDataType, Amazon Cognito validates the input against the data type. A custom attribute value in your user's ID token is always a string, for example "custom:isMember" : "true" or "custom:YearsAsMember" : "12".
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttributeDataType>))]
public sealed class AttributeDataType : OpenStringEnum<AttributeDataType>
{
    private AttributeDataType(string value) : base(value)
    {
    }

    public static readonly AttributeDataType String = new("String");

    public static readonly AttributeDataType Number = new("Number");

    public static readonly AttributeDataType DateTime = new("DateTime");

    public static readonly AttributeDataType Boolean = new("Boolean");

    public TResult Match<TResult>(Func<TResult> onString,
        Func<TResult> onNumber,
        Func<TResult> onDateTime,
        Func<TResult> onBoolean,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == String => onString(),
            _ when this == Number => onNumber(),
            _ when this == DateTime => onDateTime(),
            _ when this == Boolean => onBoolean(),
            _ => otherwise(Value)
        };

    public void Match(Action onString, Action onNumber, Action onDateTime, Action onBoolean, Action<string> otherwise)
    {
        if (this == String) onString();
        else if (this == Number) onNumber();
        else if (this == DateTime) onDateTime();
        else if (this == Boolean) onBoolean();
        else otherwise(Value);
    }
}
