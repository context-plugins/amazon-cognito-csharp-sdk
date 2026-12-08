using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The status of the user import job. One of the following: Created - The job was created but not started. Pending - A transition state. You have started the job, but it has not begun importing users yet. InProgress - The job has started, and users are being imported. Stopping - You have stopped the job, but the job has not stopped importing users yet. Stopped - You have stopped the job, and the job has stopped importing users. Succeeded - The job has completed successfully. Failed - The job has stopped due to an error. Expired - You created a job, but did not start the job within 24-48 hours. Al
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Created = new("Created");

    public static readonly Status Pending = new("Pending");

    public static readonly Status InProgress = new("InProgress");

    public static readonly Status Stopping = new("Stopping");

    public static readonly Status Expired = new("Expired");

    public static readonly Status Stopped = new("Stopped");

    public static readonly Status Failed = new("Failed");

    public static readonly Status Succeeded = new("Succeeded");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onPending,
        Func<TResult> onInProgress,
        Func<TResult> onStopping,
        Func<TResult> onExpired,
        Func<TResult> onStopped,
        Func<TResult> onFailed,
        Func<TResult> onSucceeded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == Pending => onPending(),
            _ when this == InProgress => onInProgress(),
            _ when this == Stopping => onStopping(),
            _ when this == Expired => onExpired(),
            _ when this == Stopped => onStopped(),
            _ when this == Failed => onFailed(),
            _ when this == Succeeded => onSucceeded(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated,
        Action onPending,
        Action onInProgress,
        Action onStopping,
        Action onExpired,
        Action onStopped,
        Action onFailed,
        Action onSucceeded,
        Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == Pending) onPending();
        else if (this == InProgress) onInProgress();
        else if (this == Stopping) onStopping();
        else if (this == Expired) onExpired();
        else if (this == Stopped) onStopped();
        else if (this == Failed) onFailed();
        else if (this == Succeeded) onSucceeded();
        else otherwise(Value);
    }
}
