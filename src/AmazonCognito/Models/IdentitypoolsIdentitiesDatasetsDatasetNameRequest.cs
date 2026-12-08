using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record IdentitypoolsIdentitiesDatasetsDatasetNameRequest
{
    /// <summary>
    /// The unique ID generated for this device by Cognito.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceId")]
    public string? DeviceId { get; init; }

    /// <summary>
    /// A list of patch operations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecordPatches")]
    public IReadOnlyList<RecordPatch>? RecordPatches { get; init; }

    /// <summary>
    /// The SyncSessionToken returned by a previous call to ListRecords for this dataset and identity.
    /// </summary>
    [JsonPropertyName("SyncSessionToken")]
    public required string SyncSessionToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IdentitypoolsIdentitiesDatasetsDatasetNameRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DeviceId.ValueEquals(other.DeviceId)
            && RecordPatches.ValueEquals(other.RecordPatches)
            && SyncSessionToken.ValueEquals(other.SyncSessionToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DeviceId);
        hash.AddValue(RecordPatches);
        hash.AddValue(SyncSessionToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
