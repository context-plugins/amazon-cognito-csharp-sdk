using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// An operation, either replace or remove.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Op>))]
public sealed class Op : OpenStringEnum<Op>
{
    private Op(string value) : base(value)
    {
    }

    public static readonly Op Replace = new("replace");

    public static readonly Op Remove = new("remove");

    public TResult Match<TResult>(Func<TResult> onReplace, Func<TResult> onRemove, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Replace => onReplace(),
            _ when this == Remove => onRemove(),
            _ => otherwise(Value)
        };

    public void Match(Action onReplace, Action onRemove, Action<string> otherwise)
    {
        if (this == Replace) onReplace();
        else if (this == Remove) onRemove();
        else otherwise(Value);
    }
}
