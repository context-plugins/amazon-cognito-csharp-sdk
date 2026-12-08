using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// This parameter is reserved for future use and currently accepts only one value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Enforcement>))]
public sealed class Enforcement : OpenStringEnum<Enforcement>
{
    private Enforcement(string value) : base(value)
    {
    }

    public static readonly Enforcement None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onNone, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action<string> otherwise)
    {
        if (this == None) onNone();
        else otherwise(Value);
    }
}
