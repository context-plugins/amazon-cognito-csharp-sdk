using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record CreateManagedLoginBrandingRequest
{
    /// <summary>
    /// The ID of the user pool where you want to create a new branding style.
    /// </summary>
    [JsonPropertyName("UserPoolId")]
    public required string UserPoolId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The app client that you want to create the branding style for. Each style is linked to an app client until you delete it.
    /// </summary>
    [JsonPropertyName("ClientId")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When true, applies the default branding style options. These default options are managed by Amazon Cognito. You can modify them later in the branding editor. When you specify true for this option, you must also omit values for Settings and Assets in the request.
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
    /// An array of image files that you want to apply to functions like backgrounds, logos, and icons. Each object must also indicate whether it is for dark mode, light mode, or browser-adaptive mode.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Assets")]
    public IReadOnlyList<AssetType>? Assets { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateManagedLoginBrandingRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UserPoolId.ValueEquals(other.UserPoolId)
            && ClientId.ValueEquals(other.ClientId)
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
        hash.AddValue(ClientId);
        hash.AddValue(UseCognitoProvidedValues);
        hash.AddValue(Settings);
        hash.AddValue(Assets);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
