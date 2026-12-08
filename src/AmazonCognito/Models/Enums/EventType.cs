using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The type of authentication event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventType>))]
public sealed class EventType : OpenStringEnum<EventType>
{
    private EventType(string value) : base(value)
    {
    }

    public static readonly EventType SignIn = new("SignIn");

    public static readonly EventType SignUp = new("SignUp");

    public static readonly EventType ForgotPassword = new("ForgotPassword");

    public static readonly EventType PasswordChange = new("PasswordChange");

    public static readonly EventType ResendCode = new("ResendCode");

    public TResult Match<TResult>(Func<TResult> onSignIn,
        Func<TResult> onSignUp,
        Func<TResult> onForgotPassword,
        Func<TResult> onPasswordChange,
        Func<TResult> onResendCode,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SignIn => onSignIn(),
            _ when this == SignUp => onSignUp(),
            _ when this == ForgotPassword => onForgotPassword(),
            _ when this == PasswordChange => onPasswordChange(),
            _ when this == ResendCode => onResendCode(),
            _ => otherwise(Value)
        };

    public void Match(Action onSignIn,
        Action onSignUp,
        Action onForgotPassword,
        Action onPasswordChange,
        Action onResendCode,
        Action<string> otherwise)
    {
        if (this == SignIn) onSignIn();
        else if (this == SignUp) onSignUp();
        else if (this == ForgotPassword) onForgotPassword();
        else if (this == PasswordChange) onPasswordChange();
        else if (this == ResendCode) onResendCode();
        else otherwise(Value);
    }
}
