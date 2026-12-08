using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// Status of the last bulk publish operation, valid values are: NOT_STARTED - No bulk publish has been requested for this identity pool IN_PROGRESS - Data is being published to the configured stream SUCCEEDED - All data for the identity pool has been published to the configured stream FAILED - Some portion of the data has failed to publish, check FailureMessage for the cause.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BulkPublishStatus>))]
public sealed class BulkPublishStatus : OpenStringEnum<BulkPublishStatus>
{
    private BulkPublishStatus(string value) : base(value)
    {
    }

    public static readonly BulkPublishStatus NotStarted = new("NOT_STARTED");

    public static readonly BulkPublishStatus InProgress = new("IN_PROGRESS");

    public static readonly BulkPublishStatus Failed = new("FAILED");

    public static readonly BulkPublishStatus Succeeded = new("SUCCEEDED");

    public TResult Match<TResult>(Func<TResult> onNotStarted,
        Func<TResult> onInProgress,
        Func<TResult> onFailed,
        Func<TResult> onSucceeded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotStarted => onNotStarted(),
            _ when this == InProgress => onInProgress(),
            _ when this == Failed => onFailed(),
            _ when this == Succeeded => onSucceeded(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotStarted,
        Action onInProgress,
        Action onFailed,
        Action onSucceeded,
        Action<string> otherwise)
    {
        if (this == NotStarted) onNotStarted();
        else if (this == InProgress) onInProgress();
        else if (this == Failed) onFailed();
        else if (this == Succeeded) onSucceeded();
        else otherwise(Value);
    }
}
