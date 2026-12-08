using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record StartWebAuthnRegistrationResponse
{
    /// <summary>
    /// The information that a user can provide in their request to register with their passkey provider.
    /// </summary>
    [JsonPropertyName("CredentialCreationOptions")]
    public required IReadOnlyDictionary<string, JsonElement> CredentialCreationOptions
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StartWebAuthnRegistrationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CredentialCreationOptions.ValueEquals(other.CredentialCreationOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CredentialCreationOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
