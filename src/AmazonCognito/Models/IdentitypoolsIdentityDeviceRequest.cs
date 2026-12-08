using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;
using AmazonCognito.Models.Enums;

namespace AmazonCognito.Models;

public record IdentitypoolsIdentityDeviceRequest
{
    /// <summary>
    /// The SNS platform type (e.g. GCM, SDM, APNS, APNS_SANDBOX).
    /// </summary>
    [JsonPropertyName("Platform")]
    public required Platform Platform
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The push token.
    /// </summary>
    [JsonPropertyName("Token")]
    public required string Token
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
