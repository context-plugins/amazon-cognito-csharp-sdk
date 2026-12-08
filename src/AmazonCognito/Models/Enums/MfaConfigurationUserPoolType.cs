using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// Can be one of the following values: OFF - MFA tokens aren't required and can't be specified during user registration. ON - MFA tokens are required for all user registrations. You can only specify required when you're initially creating a user pool. OPTIONAL - Users have the option when registering to create an MFA token.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MfaConfigurationUserPoolType>))]
public sealed class MfaConfigurationUserPoolType : OpenStringEnum<MfaConfigurationUserPoolType>
{
    private MfaConfigurationUserPoolType(string value) : base(value)
    {
    }

    public static readonly MfaConfigurationUserPoolType Off = new("OFF");

    public static readonly MfaConfigurationUserPoolType On = new("ON");

    public static readonly MfaConfigurationUserPoolType Optional = new("OPTIONAL");

    public TResult Match<TResult>(Func<TResult> onOff,
        Func<TResult> onOn,
        Func<TResult> onOptional,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Off => onOff(),
            _ when this == On => onOn(),
            _ when this == Optional => onOptional(),
            _ => otherwise(Value)
        };

    public void Match(Action onOff, Action onOn, Action onOptional, Action<string> otherwise)
    {
        if (this == Off) onOff();
        else if (this == On) onOn();
        else if (this == Optional) onOptional();
        else otherwise(Value);
    }
}
