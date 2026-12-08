using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;
using AmazonCognito.Models.Enums;

namespace AmazonCognito.Models;

public record RecordPatch
{
    /// <summary>
    /// An operation, either replace or remove.
    /// </summary>
    [JsonPropertyName("Op")]
    public required Op Op
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The key associated with the record patch.
    /// </summary>
    [JsonPropertyName("Key")]
    public required string Key
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The value associated with the record patch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Value")]
    public string? Value { get; init; }

    /// <summary>
    /// Last known server sync count for this record. Set to 0 if unknown.
    /// </summary>
    [JsonPropertyName("SyncCount")]
    public required int SyncCount { get; init; }

    /// <summary>
    /// The last modified date of the client device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceLastModifiedDate")]
    public DateTimeOffset? DeviceLastModifiedDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
