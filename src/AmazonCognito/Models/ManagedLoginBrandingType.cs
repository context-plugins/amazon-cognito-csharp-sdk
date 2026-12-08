using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record ManagedLoginBrandingType
{
    /// <summary>
    /// The ID of the managed login branding style.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManagedLoginBrandingId")]
    public string? ManagedLoginBrandingId { get; init; }

    /// <summary>
    /// The user pool where the branding style is assigned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserPoolId")]
    public string? UserPoolId { get; init; }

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

    /// <summary>
    /// The date and time when the item was created. Amazon Cognito returns this timestamp in UNIX epoch time format. Your SDK might render the output in a human-readable format like ISO 8601 or a Java Date object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationDate")]
    public DateTimeOffset? CreationDate { get; init; }

    /// <summary>
    /// The date and time when the item was modified. Amazon Cognito returns this timestamp in UNIX epoch time format. Your SDK might render the output in a human-readable format like ISO 8601 or a Java Date object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ManagedLoginBrandingType? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ManagedLoginBrandingId.ValueEquals(other.ManagedLoginBrandingId)
            && UserPoolId.ValueEquals(other.UserPoolId)
            && UseCognitoProvidedValues.ValueEquals(other.UseCognitoProvidedValues)
            && Settings.ValueEquals(other.Settings)
            && Assets.ValueEquals(other.Assets)
            && CreationDate.ValueEquals(other.CreationDate)
            && LastModifiedDate.ValueEquals(other.LastModifiedDate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ManagedLoginBrandingId);
        hash.AddValue(UserPoolId);
        hash.AddValue(UseCognitoProvidedValues);
        hash.AddValue(Settings);
        hash.AddValue(Assets);
        hash.AddValue(CreationDate);
        hash.AddValue(LastModifiedDate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
