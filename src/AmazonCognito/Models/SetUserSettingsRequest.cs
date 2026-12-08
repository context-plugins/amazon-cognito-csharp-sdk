using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record SetUserSettingsRequest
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
    /// You can use this parameter only to set an SMS configuration that uses SMS for delivery.
    /// </summary>
    [JsonPropertyName("MFAOptions")]
    public required IReadOnlyList<MfaOptionType> MfaOptions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SetUserSettingsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccessToken.ValueEquals(other.AccessToken)
            && MfaOptions.ValueEquals(other.MfaOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccessToken);
        hash.AddValue(MfaOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
