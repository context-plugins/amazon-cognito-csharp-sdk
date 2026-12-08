using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record ConfirmDeviceRequest
{
    /// <summary>
    /// A valid access token that Amazon Cognito issued to the currently signed-in user. Must include a scope claim for aws.cognito.signin.user.admin.
    /// </summary>
    [JsonPropertyName("AccessToken")]
    public required string AccessToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier, or device key, of the device that you want to update the status for.
    /// </summary>
    [JsonPropertyName("DeviceKey")]
    public required string DeviceKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceSecretVerifierConfig")]
    public DeviceSecretVerifierConfigType? DeviceSecretVerifierConfig { get; init; }

    /// <summary>
    /// A friendly name for the device, for example MyMobilePhone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceName")]
    public string? DeviceName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
