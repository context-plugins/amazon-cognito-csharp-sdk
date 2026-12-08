using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The errorlevel selection of logs that a user pool sends for detailed activity logging. To send userNotification activity with information about message delivery, choose ERROR with CloudWatchLogsConfiguration. To send userAuthEvents activity with user logs from threat protection with the Plus feature plan, choose INFO with one of CloudWatchLogsConfiguration, FirehoseConfiguration, or S3Configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogLevelEnum>))]
public sealed class LogLevelEnum : OpenStringEnum<LogLevelEnum>
{
    private LogLevelEnum(string value) : base(value)
    {
    }

    public static readonly LogLevelEnum Error = new("ERROR");

    public static readonly LogLevelEnum Info = new("INFO");

    public TResult Match<TResult>(Func<TResult> onError, Func<TResult> onInfo, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Error => onError(),
            _ when this == Info => onInfo(),
            _ => otherwise(Value)
        };

    public void Match(Action onError, Action onInfo, Action<string> otherwise)
    {
        if (this == Error) onError();
        else if (this == Info) onInfo();
        else otherwise(Value);
    }
}
