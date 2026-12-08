using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record UpdateManagedLoginBrandingRequest
{
    /// <summary>
    /// The ID of the user pool that contains the managed login branding style that you want to update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserPoolId")]
    public string? UserPoolId { get; init; }

    /// <summary>
    /// The ID of the managed login branding style that you want to update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManagedLoginBrandingId")]
    public string? ManagedLoginBrandingId { get; init; }

    /// <summary>
    /// When true, applies the default branding style options. This option reverts to default style options that are managed by Amazon Cognito. You can modify them later in the branding editor. When you specify true for this option, you must also omit values for Settings and Assets in the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseCognitoProvidedValues")]
    public bool? UseCognitoProvidedValues { get; init; }

    /// <summary>
    /// A JSON file, encoded as a Document type, with the the settings that you want to apply to your style. The following components are not currently implemented and reserved for future use: signUp instructions sessionTimerDisplay languageSelector (for localization, see Managed login localization)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Settings")]
    public IReadOnlyDictionary<string, JsonElement>? Settings
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// An array of image files that you want to apply to roles like backgrounds, logos, and icons. Each object must also indicate whether it is for dark mode, light mode, or browser-adaptive mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Assets")]
    public IReadOnlyList<AssetType>? Assets { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateManagedLoginBrandingRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UserPoolId.ValueEquals(other.UserPoolId)
            && ManagedLoginBrandingId.ValueEquals(other.ManagedLoginBrandingId)
            && UseCognitoProvidedValues.ValueEquals(other.UseCognitoProvidedValues)
            && Settings.ValueEquals(other.Settings)
            && Assets.ValueEquals(other.Assets)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(UserPoolId);
        hash.AddValue(ManagedLoginBrandingId);
        hash.AddValue(UseCognitoProvidedValues);
        hash.AddValue(Settings);
        hash.AddValue(Assets);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
