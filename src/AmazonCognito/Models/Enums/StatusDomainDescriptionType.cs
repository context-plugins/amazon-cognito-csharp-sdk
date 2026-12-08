using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The domain status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusDomainDescriptionType>))]
public sealed class StatusDomainDescriptionType : OpenStringEnum<StatusDomainDescriptionType>
{
    private StatusDomainDescriptionType(string value) : base(value)
    {
    }

    public static readonly StatusDomainDescriptionType Creating = new("CREATING");

    public static readonly StatusDomainDescriptionType Deleting = new("DELETING");

    public static readonly StatusDomainDescriptionType Updating = new("UPDATING");

    public static readonly StatusDomainDescriptionType Active = new("ACTIVE");

    public static readonly StatusDomainDescriptionType Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onDeleting,
        Func<TResult> onUpdating,
        Func<TResult> onActive,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Deleting => onDeleting(),
            _ when this == Updating => onUpdating(),
            _ when this == Active => onActive(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onDeleting,
        Action onUpdating,
        Action onActive,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Deleting) onDeleting();
        else if (this == Updating) onUpdating();
        else if (this == Active) onActive();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
