using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// Displays the state of multi-factor authentication (MFA) as on, off, or optional. When ON, all users must set up MFA before they can sign in. When OPTIONAL, your application must make a client-side determination of whether a user wants to register an MFA device. For user pools with adaptive authentication with threat protection, choose OPTIONAL. When MfaConfiguration is OPTIONAL, managed login doesn't automatically prompt users to set up MFA. Amazon Cognito generates MFA prompts in API responses and in managed login for users who have chosen and configured a preferred MFA factor.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MfaConfigurationGetUserPoolMfaConfigResponse>))]
public sealed class MfaConfigurationGetUserPoolMfaConfigResponse : OpenStringEnum<MfaConfigurationGetUserPoolMfaConfigResponse>
{
    private MfaConfigurationGetUserPoolMfaConfigResponse(string value) : base(value)
    {
    }

    public static readonly MfaConfigurationGetUserPoolMfaConfigResponse Off = new("OFF");

    public static readonly MfaConfigurationGetUserPoolMfaConfigResponse On = new("ON");

    public static readonly MfaConfigurationGetUserPoolMfaConfigResponse Optional = new("OPTIONAL");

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
