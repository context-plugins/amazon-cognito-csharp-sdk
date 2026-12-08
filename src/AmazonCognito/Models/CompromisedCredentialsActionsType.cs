using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;
using AmazonCognito.Models.Enums;

namespace AmazonCognito.Models;

public record CompromisedCredentialsActionsType
{
    /// <summary>
    /// The action that Amazon Cognito takes when it detects compromised credentials.
    /// </summary>
    [JsonPropertyName("EventAction")]
    public required EventActionCompromisedCredentialsActionsType EventAction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
