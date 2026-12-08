using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// Amazon Cognito can accept or reject the code that you provide. This response parameter indicates the success of TOTP verification. Some reasons that this operation might return an error are clock skew on the user's device and excessive retries.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusVerifySoftwareTokenResponse>))]
public sealed class StatusVerifySoftwareTokenResponse : OpenStringEnum<StatusVerifySoftwareTokenResponse>
{
    private StatusVerifySoftwareTokenResponse(string value) : base(value)
    {
    }

    public static readonly StatusVerifySoftwareTokenResponse Success = new("SUCCESS");

    public static readonly StatusVerifySoftwareTokenResponse Error = new("ERROR");

    public TResult Match<TResult>(Func<TResult> onSuccess, Func<TResult> onError, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Success => onSuccess(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onSuccess, Action onError, Action<string> otherwise)
    {
        if (this == Success) onSuccess();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
