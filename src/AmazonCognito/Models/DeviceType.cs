using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record DeviceType
{
    /// <summary>
    /// The device key, for example us-west-2_EXAMPLE-a1b2c3d4-5678-90ab-cdef-EXAMPLE22222.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceKey")]
    public string? DeviceKey { get; init; }

    /// <summary>
    /// Metadata about a user's device, like name and last-access source IP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceAttributes")]
    public IReadOnlyList<AttributeType>? DeviceAttributes { get; init; }

    /// <summary>
    /// The date and time when the item was created. Amazon Cognito returns this timestamp in UNIX epoch time format. Your SDK might render the output in a human-readable format like ISO 8601 or a Java Date object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceCreateDate")]
    public DateTimeOffset? DeviceCreateDate { get; init; }

    /// <summary>
    /// The date and time when the item was modified. Amazon Cognito returns this timestamp in UNIX epoch time format. Your SDK might render the output in a human-readable format like ISO 8601 or a Java Date object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceLastModifiedDate")]
    public DateTimeOffset? DeviceLastModifiedDate { get; init; }

    /// <summary>
    /// The date when the user last signed in with the device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceLastAuthenticatedDate")]
    public DateTimeOffset? DeviceLastAuthenticatedDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeviceType? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DeviceKey.ValueEquals(other.DeviceKey)
            && DeviceAttributes.ValueEquals(other.DeviceAttributes)
            && DeviceCreateDate.ValueEquals(other.DeviceCreateDate)
            && DeviceLastModifiedDate.ValueEquals(other.DeviceLastModifiedDate)
            && DeviceLastAuthenticatedDate.ValueEquals(other.DeviceLastAuthenticatedDate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DeviceKey);
        hash.AddValue(DeviceAttributes);
        hash.AddValue(DeviceCreateDate);
        hash.AddValue(DeviceLastModifiedDate);
        hash.AddValue(DeviceLastAuthenticatedDate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
