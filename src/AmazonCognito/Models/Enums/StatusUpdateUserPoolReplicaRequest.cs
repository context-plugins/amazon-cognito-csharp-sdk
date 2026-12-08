using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The status to set for the replica. Valid values are ACTIVE and INACTIVE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusUpdateUserPoolReplicaRequest>))]
public sealed class StatusUpdateUserPoolReplicaRequest : OpenStringEnum<StatusUpdateUserPoolReplicaRequest>
{
    private StatusUpdateUserPoolReplicaRequest(string value) : base(value)
    {
    }

    public static readonly StatusUpdateUserPoolReplicaRequest Active = new("ACTIVE");

    public static readonly StatusUpdateUserPoolReplicaRequest Inactive = new("INACTIVE");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onInactive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
