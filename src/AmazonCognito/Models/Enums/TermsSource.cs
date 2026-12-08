using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// This parameter is reserved for future use and currently accepts only one value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TermsSource>))]
public sealed class TermsSource : OpenStringEnum<TermsSource>
{
    private TermsSource(string value) : base(value)
    {
    }

    public static readonly TermsSource Link = new("LINK");

    public TResult Match<TResult>(Func<TResult> onLink, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Link => onLink(),
            _ => otherwise(Value)
        };

    public void Match(Action onLink, Action<string> otherwise)
    {
        if (this == Link) onLink();
        else otherwise(Value);
    }
}
