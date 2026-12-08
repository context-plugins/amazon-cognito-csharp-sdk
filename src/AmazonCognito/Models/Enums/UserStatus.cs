using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The user status. This can be one of the following: UNCONFIRMED: User has been created but not confirmed. CONFIRMED: User has been confirmed. EXTERNAL_PROVIDER: User signed in with a third-party IdP. RESET_REQUIRED: User is confirmed, but the user must request a code and reset their password before they can sign in. FORCE_CHANGE_PASSWORD: The user is confirmed and the user can sign in using a temporary password, but on first sign-in, the user must change their password to a new value before doing anything else. The statuses ARCHIVED, UNKNOWN, and COMPROMISED are no longer used.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UserStatus>))]
public sealed class UserStatus : OpenStringEnum<UserStatus>
{
    private UserStatus(string value) : base(value)
    {
    }

    public static readonly UserStatus Unconfirmed = new("UNCONFIRMED");

    public static readonly UserStatus Confirmed = new("CONFIRMED");

    public static readonly UserStatus Archived = new("ARCHIVED");

    public static readonly UserStatus Compromised = new("COMPROMISED");

    public static readonly UserStatus Unknown = new("UNKNOWN");

    public static readonly UserStatus ResetRequired = new("RESET_REQUIRED");

    public static readonly UserStatus ForceChangePassword = new("FORCE_CHANGE_PASSWORD");

    public static readonly UserStatus ExternalProvider = new("EXTERNAL_PROVIDER");

    public TResult Match<TResult>(Func<TResult> onUnconfirmed,
        Func<TResult> onConfirmed,
        Func<TResult> onArchived,
        Func<TResult> onCompromised,
        Func<TResult> onUnknown,
        Func<TResult> onResetRequired,
        Func<TResult> onForceChangePassword,
        Func<TResult> onExternalProvider,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unconfirmed => onUnconfirmed(),
            _ when this == Confirmed => onConfirmed(),
            _ when this == Archived => onArchived(),
            _ when this == Compromised => onCompromised(),
            _ when this == Unknown => onUnknown(),
            _ when this == ResetRequired => onResetRequired(),
            _ when this == ForceChangePassword => onForceChangePassword(),
            _ when this == ExternalProvider => onExternalProvider(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnconfirmed,
        Action onConfirmed,
        Action onArchived,
        Action onCompromised,
        Action onUnknown,
        Action onResetRequired,
        Action onForceChangePassword,
        Action onExternalProvider,
        Action<string> otherwise)
    {
        if (this == Unconfirmed) onUnconfirmed();
        else if (this == Confirmed) onConfirmed();
        else if (this == Archived) onArchived();
        else if (this == Compromised) onCompromised();
        else if (this == Unknown) onUnknown();
        else if (this == ResetRequired) onResetRequired();
        else if (this == ForceChangePassword) onForceChangePassword();
        else if (this == ExternalProvider) onExternalProvider();
        else otherwise(Value);
    }
}
