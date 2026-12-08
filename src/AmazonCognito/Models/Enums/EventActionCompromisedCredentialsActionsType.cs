using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The action that Amazon Cognito takes when it detects compromised credentials.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventActionCompromisedCredentialsActionsType>))]
public sealed class EventActionCompromisedCredentialsActionsType : OpenStringEnum<EventActionCompromisedCredentialsActionsType>
{
    private EventActionCompromisedCredentialsActionsType(string value) : base(value)
    {
    }

    public static readonly EventActionCompromisedCredentialsActionsType Block = new("BLOCK");

    public static readonly EventActionCompromisedCredentialsActionsType NoAction = new("NO_ACTION");

    public TResult Match<TResult>(Func<TResult> onBlock, Func<TResult> onNoAction, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Block => onBlock(),
            _ when this == NoAction => onNoAction(),
            _ => otherwise(Value)
        };

    public void Match(Action onBlock, Action onNoAction, Action<string> otherwise)
    {
        if (this == Block) onBlock();
        else if (this == NoAction) onNoAction();
        else otherwise(Value);
    }
}
