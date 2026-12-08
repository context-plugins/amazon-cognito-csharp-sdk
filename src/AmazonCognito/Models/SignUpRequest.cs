using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record SignUpRequest
{
    /// <summary>
    /// The ID of the app client where the user wants to sign up.
    /// </summary>
    [JsonPropertyName("ClientId")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A keyed-hash message authentication code (HMAC) calculated using the secret key of a user pool client and username plus the client ID in the message. For more information about SecretHash, see Computing secret hash values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecretHash")]
    public string? SecretHash { get; init; }

    /// <summary>
    /// The username of the user that you want to sign up. The value of this parameter is typically a username, but can be any alias attribute in your user pool.
    /// </summary>
    [JsonPropertyName("Username")]
    public required string Username
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The user's proposed password. The password must comply with the password requirements of your user pool. Users can sign up without a password when your user pool supports passwordless sign-in with email or SMS OTPs. To create a user with no password, omit this parameter or submit a blank value. You can only create a passwordless user when passwordless sign-in is available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Password")]
    public string? Password { get; init; }

    /// <summary>
    /// An array of name-value pairs representing user attributes. For custom attributes, include a custom: prefix in the attribute name, for example custom:department.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserAttributes")]
    public IReadOnlyList<AttributeType>? UserAttributes { get; init; }

    /// <summary>
    /// Temporary user attributes that contribute to the outcomes of your pre sign-up Lambda trigger. This set of key-value pairs are for custom validation of information that you collect from your users but don't need to retain. Your Lambda function can analyze this additional data and act on it. Your function can automatically confirm and verify select users or perform external API operations like logging user attributes and validation data to Amazon CloudWatch Logs. For more information about the pre sign-up Lambda trigger, see Pre sign-up Lambda trigger.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidationData")]
    public IReadOnlyList<AttributeType>? ValidationData { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnalyticsMetadata")]
    public AnalyticsMetadataType? AnalyticsMetadata { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserContextData")]
    public UserContextDataType? UserContextData { get; init; }

    /// <summary>
    /// A map of custom key-value pairs that you can provide as input for any custom workflows that this action triggers. You create custom workflows by assigning Lambda functions to user pool triggers. When Amazon Cognito invokes any of these functions, it passes a JSON payload, which the function receives as input. This payload contains a clientMetadata attribute that provides the data that you assigned to the ClientMetadata parameter in your request. In your function code, you can process the clientMetadata value to enhance your workflow for your specific needs. To review the Lambda trigger types t
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientMetadata")]
    public IReadOnlyDictionary<string, string>? ClientMetadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SignUpRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientId.ValueEquals(other.ClientId)
            && SecretHash.ValueEquals(other.SecretHash)
            && Username.ValueEquals(other.Username)
            && Password.ValueEquals(other.Password)
            && UserAttributes.ValueEquals(other.UserAttributes)
            && ValidationData.ValueEquals(other.ValidationData)
            && AnalyticsMetadata.ValueEquals(other.AnalyticsMetadata)
            && UserContextData.ValueEquals(other.UserContextData)
            && ClientMetadata.ValueEquals(other.ClientMetadata)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientId);
        hash.AddValue(SecretHash);
        hash.AddValue(Username);
        hash.AddValue(Password);
        hash.AddValue(UserAttributes);
        hash.AddValue(ValidationData);
        hash.AddValue(AnalyticsMetadata);
        hash.AddValue(UserContextData);
        hash.AddValue(ClientMetadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
