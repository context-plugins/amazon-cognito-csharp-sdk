using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record ContextDataType
{
    /// <summary>
    /// The source IP address of your user's device.
    /// </summary>
    [JsonPropertyName("IpAddress")]
    public required string IpAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of your application's service endpoint.
    /// </summary>
    [JsonPropertyName("ServerName")]
    public required string ServerName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The path of your application's service endpoint.
    /// </summary>
    [JsonPropertyName("ServerPath")]
    public required string ServerPath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The HTTP headers from your user's authentication request.
    /// </summary>
    [JsonPropertyName("HttpHeaders")]
    public required IReadOnlyList<HttpHeader> HttpHeaders
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Encoded device-fingerprint details that your app collected with the Amazon Cognito context data collection library. For more information, see Adding user device and session data to API requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncodedData")]
    public string? EncodedData { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContextDataType? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IpAddress.ValueEquals(other.IpAddress)
            && ServerName.ValueEquals(other.ServerName)
            && ServerPath.ValueEquals(other.ServerPath)
            && HttpHeaders.ValueEquals(other.HttpHeaders)
            && EncodedData.ValueEquals(other.EncodedData)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IpAddress);
        hash.AddValue(ServerName);
        hash.AddValue(ServerPath);
        hash.AddValue(HttpHeaders);
        hash.AddValue(EncodedData);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
