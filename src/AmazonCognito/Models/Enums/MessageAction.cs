using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// Set to RESEND to resend the invitation message to a user that already exists, and to reset the temporary-password duration with a new temporary password. Set to SUPPRESS to suppress sending the message. You can specify only one value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MessageAction>))]
public sealed class MessageAction : OpenStringEnum<MessageAction>
{
    private MessageAction(string value) : base(value)
    {
    }

    public static readonly MessageAction Resend = new("RESEND");

    public static readonly MessageAction Suppress = new("SUPPRESS");

    public TResult Match<TResult>(Func<TResult> onResend, Func<TResult> onSuppress, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Resend => onResend(),
            _ when this == Suppress => onSuppress(),
            _ => otherwise(Value)
        };

    public void Match(Action onResend, Action onSuppress, Action<string> otherwise)
    {
        if (this == Resend) onResend();
        else if (this == Suppress) onSuppress();
        else otherwise(Value);
    }
}
