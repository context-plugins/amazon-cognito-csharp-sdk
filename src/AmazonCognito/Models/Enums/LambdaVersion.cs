using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The user pool trigger version of the request that Amazon Cognito sends to your Lambda function. Higher-numbered versions add fields that support new features.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LambdaVersion>))]
public sealed class LambdaVersion : OpenStringEnum<LambdaVersion>
{
    private LambdaVersion(string value) : base(value)
    {
    }

    public static readonly LambdaVersion V10 = new("V1_0");

    public static readonly LambdaVersion V20 = new("V2_0");

    public static readonly LambdaVersion V30 = new("V3_0");

    public TResult Match<TResult>(Func<TResult> onV10,
        Func<TResult> onV20,
        Func<TResult> onV30,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == V10 => onV10(),
            _ when this == V20 => onV20(),
            _ when this == V30 => onV30(),
            _ => otherwise(Value)
        };

    public void Match(Action onV10, Action onV20, Action onV30, Action<string> otherwise)
    {
        if (this == V10) onV10();
        else if (this == V20) onV20();
        else if (this == V30) onV30();
        else otherwise(Value);
    }
}
