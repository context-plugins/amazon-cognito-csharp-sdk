using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The type of challenge that your previous authentication request returned in the parameter ChallengeName, for example SMS_MFA.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChallengeNameChallengeResponseType>))]
public sealed class ChallengeNameChallengeResponseType : OpenStringEnum<ChallengeNameChallengeResponseType>
{
    private ChallengeNameChallengeResponseType(string value) : base(value)
    {
    }

    public static readonly ChallengeNameChallengeResponseType Password = new("Password");

    public static readonly ChallengeNameChallengeResponseType Mfa = new("Mfa");

    public TResult Match<TResult>(Func<TResult> onPassword, Func<TResult> onMfa, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Password => onPassword(),
            _ when this == Mfa => onMfa(),
            _ => otherwise(Value)
        };

    public void Match(Action onPassword, Action onMfa, Action<string> otherwise)
    {
        if (this == Password) onPassword();
        else if (this == Mfa) onMfa();
        else otherwise(Value);
    }
}
