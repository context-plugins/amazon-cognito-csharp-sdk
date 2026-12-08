using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The event response.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventResponse>))]
public sealed class EventResponse : OpenStringEnum<EventResponse>
{
    private EventResponse(string value) : base(value)
    {
    }

    public static readonly EventResponse Pass = new("Pass");

    public static readonly EventResponse Fail = new("Fail");

    public static readonly EventResponse InProgress = new("InProgress");

    public TResult Match<TResult>(Func<TResult> onPass,
        Func<TResult> onFail,
        Func<TResult> onInProgress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pass => onPass(),
            _ when this == Fail => onFail(),
            _ when this == InProgress => onInProgress(),
            _ => otherwise(Value)
        };

    public void Match(Action onPass, Action onFail, Action onInProgress, Action<string> otherwise)
    {
        if (this == Pass) onPass();
        else if (this == Fail) onFail();
        else if (this == InProgress) onInProgress();
        else otherwise(Value);
    }
}
