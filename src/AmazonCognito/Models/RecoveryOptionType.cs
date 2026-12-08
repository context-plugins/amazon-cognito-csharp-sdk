using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;
using AmazonCognito.Models.Enums;

namespace AmazonCognito.Models;

public record RecoveryOptionType
{
    /// <summary>
    /// Your priority preference for using the specified attribute in account recovery. The highest priority is 1.
    /// </summary>
    [JsonPropertyName("Priority")]
    public required int Priority { get; init; }

    /// <summary>
    /// The recovery method that this object sets a recovery option for.
    /// </summary>
    [JsonPropertyName("Name")]
    public required Name Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
