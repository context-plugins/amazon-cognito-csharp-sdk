using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record ListRecordsResponse
{
    /// <summary>
    /// A list of all records.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Records")]
    public IReadOnlyList<Record>? Records { get; init; }

    /// <summary>
    /// A pagination token for obtaining the next page of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// Total number of records.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Count")]
    public int? Count { get; init; }

    /// <summary>
    /// Server sync count for this dataset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatasetSyncCount")]
    public int? DatasetSyncCount { get; init; }

    /// <summary>
    /// The user/device that made the last change to this record.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedBy")]
    public string? LastModifiedBy { get; init; }

    /// <summary>
    /// Names of merged datasets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MergedDatasetNames")]
    public IReadOnlyList<string>? MergedDatasetNames { get; init; }

    /// <summary>
    /// Indicates whether the dataset exists.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatasetExists")]
    public bool? DatasetExists { get; init; }

    /// <summary>
    /// A boolean value specifying whether to delete the dataset locally.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatasetDeletedAfterRequestedSyncCount")]
    public bool? DatasetDeletedAfterRequestedSyncCount { get; init; }

    /// <summary>
    /// A token containing a session ID, identity ID, and expiration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SyncSessionToken")]
    public string? SyncSessionToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListRecordsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Records.ValueEquals(other.Records)
            && NextToken.ValueEquals(other.NextToken)
            && Count.ValueEquals(other.Count)
            && DatasetSyncCount.ValueEquals(other.DatasetSyncCount)
            && LastModifiedBy.ValueEquals(other.LastModifiedBy)
            && MergedDatasetNames.ValueEquals(other.MergedDatasetNames)
            && DatasetExists.ValueEquals(other.DatasetExists)
            && DatasetDeletedAfterRequestedSyncCount.ValueEquals(other.DatasetDeletedAfterRequestedSyncCount)
            && SyncSessionToken.ValueEquals(other.SyncSessionToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Records);
        hash.AddValue(NextToken);
        hash.AddValue(Count);
        hash.AddValue(DatasetSyncCount);
        hash.AddValue(LastModifiedBy);
        hash.AddValue(MergedDatasetNames);
        hash.AddValue(DatasetExists);
        hash.AddValue(DatasetDeletedAfterRequestedSyncCount);
        hash.AddValue(SyncSessionToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
