using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The user's status. Can be one of the following: UNCONFIRMED - User has been created but not confirmed. CONFIRMED - User has been confirmed. UNKNOWN - User status isn't known. RESET_REQUIRED - User is confirmed, but the user must request a code and reset their password before they can sign in. FORCE_CHANGE_PASSWORD - The user is confirmed and the user can sign in using a temporary password, but on first sign-in, the user must change their password to a new value before doing anything else. EXTERNAL_PROVIDER - The user signed in with a third-party identity provider.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UserStatusAdminGetUserResponse>))]
public sealed class UserStatusAdminGetUserResponse : OpenStringEnum<UserStatusAdminGetUserResponse>
{
    private UserStatusAdminGetUserResponse(string value) : base(value)
    {
    }

    public static readonly UserStatusAdminGetUserResponse Unconfirmed = new("UNCONFIRMED");

    public static readonly UserStatusAdminGetUserResponse Confirmed = new("CONFIRMED");

    public static readonly UserStatusAdminGetUserResponse Archived = new("ARCHIVED");

    public static readonly UserStatusAdminGetUserResponse Compromised = new("COMPROMISED");

    public static readonly UserStatusAdminGetUserResponse Unknown = new("UNKNOWN");

    public static readonly UserStatusAdminGetUserResponse ResetRequired = new("RESET_REQUIRED");

    public static readonly UserStatusAdminGetUserResponse ForceChangePassword = new("FORCE_CHANGE_PASSWORD");

    public static readonly UserStatusAdminGetUserResponse ExternalProvider = new("EXTERNAL_PROVIDER");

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
