using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// To enable device authentication with the specified device, set to remembered.To disable, set to not_remembered.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeviceRememberedStatus>))]
public sealed class DeviceRememberedStatus : OpenStringEnum<DeviceRememberedStatus>
{
    private DeviceRememberedStatus(string value) : base(value)
    {
    }

    public static readonly DeviceRememberedStatus Remembered = new("remembered");

    public static readonly DeviceRememberedStatus NotRemembered = new("not_remembered");

    public TResult Match<TResult>(Func<TResult> onRemembered,
        Func<TResult> onNotRemembered,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Remembered => onRemembered(),
            _ when this == NotRemembered => onNotRemembered(),
            _ => otherwise(Value)
        };

    public void Match(Action onRemembered, Action onNotRemembered, Action<string> otherwise)
    {
        if (this == Remembered) onRemembered();
        else if (this == NotRemembered) onNotRemembered();
        else otherwise(Value);
    }
}
