using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EventFilter>))]
public sealed class EventFilter : OpenStringEnum<EventFilter>
{
    private EventFilter(string value) : base(value)
    {
    }

    public static readonly EventFilter SignIn = new("SIGN_IN");

    public static readonly EventFilter PasswordChange = new("PASSWORD_CHANGE");

    public static readonly EventFilter SignUp = new("SIGN_UP");

    public TResult Match<TResult>(Func<TResult> onSignIn,
        Func<TResult> onPasswordChange,
        Func<TResult> onSignUp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SignIn => onSignIn(),
            _ when this == PasswordChange => onPasswordChange(),
            _ when this == SignUp => onSignUp(),
            _ => otherwise(Value)
        };

    public void Match(Action onSignIn, Action onPasswordChange, Action onSignUp, Action<string> otherwise)
    {
        if (this == SignIn) onSignIn();
        else if (this == PasswordChange) onPasswordChange();
        else if (this == SignUp) onSignUp();
        else otherwise(Value);
    }
}
