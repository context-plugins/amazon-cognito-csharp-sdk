using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// Sets whether passkeys can be used as multi-factor authentication (MFA). When set to MULTI_FACTOR_WITH_USER_VERIFICATION, passkey authentication with user verification satisfies MFA requirements. When set to SINGLE_FACTOR or not set, passkeys are a single authentication factor. To activate this setting, your user pool must be in the Essentials tier or higher.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FactorConfiguration>))]
public sealed class FactorConfiguration : OpenStringEnum<FactorConfiguration>
{
    private FactorConfiguration(string value) : base(value)
    {
    }

    public static readonly FactorConfiguration SingleFactor = new("SINGLE_FACTOR");

    public static readonly FactorConfiguration MultiFactorWithUserVerification = new(
        "MULTI_FACTOR_WITH_USER_VERIFICATION");

    public TResult Match<TResult>(Func<TResult> onSingleFactor,
        Func<TResult> onMultiFactorWithUserVerification,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SingleFactor => onSingleFactor(),
            _ when this == MultiFactorWithUserVerification => onMultiFactorWithUserVerification(),
            _ => otherwise(Value)
        };

    public void Match(Action onSingleFactor, Action onMultiFactorWithUserVerification, Action<string> otherwise)
    {
        if (this == SingleFactor) onSingleFactor();
        else if (this == MultiFactorWithUserVerification) onMultiFactorWithUserVerification();
        else otherwise(Value);
    }
}
