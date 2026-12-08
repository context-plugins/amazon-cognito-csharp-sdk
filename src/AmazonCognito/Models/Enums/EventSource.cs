using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The source of events that your user pool sends for logging. To send error-level logs about user notification activity, set to userNotification. To send info-level logs about threat-protection user activity in user pools with the Plus feature plan, set to userAuthEvents.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventSource>))]
public sealed class EventSource : OpenStringEnum<EventSource>
{
    private EventSource(string value) : base(value)
    {
    }

    public static readonly EventSource UserNotification = new("userNotification");

    public static readonly EventSource UserAuthEvents = new("userAuthEvents");

    public TResult Match<TResult>(Func<TResult> onUserNotification,
        Func<TResult> onUserAuthEvents,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UserNotification => onUserNotification(),
            _ when this == UserAuthEvents => onUserAuthEvents(),
            _ => otherwise(Value)
        };

    public void Match(Action onUserNotification, Action onUserAuthEvents, Action<string> otherwise)
    {
        if (this == UserNotification) onUserNotification();
        else if (this == UserAuthEvents) onUserAuthEvents();
        else otherwise(Value);
    }
}
