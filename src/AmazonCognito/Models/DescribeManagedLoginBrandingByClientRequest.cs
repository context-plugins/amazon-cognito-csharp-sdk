using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record DescribeManagedLoginBrandingByClientRequest
{
    /// <summary>
    /// The ID of the user pool that contains the app client where you want more information about the managed login branding style.
    /// </summary>
    [JsonPropertyName("UserPoolId")]
    public required string UserPoolId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The app client that's assigned to the branding style that you want more information about.
    /// </summary>
    [JsonPropertyName("ClientId")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When true, returns values for branding options that are unchanged from Amazon Cognito defaults. When false or when you omit this parameter, returns only values that you customized in your branding style.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReturnMergedResources")]
    public bool? ReturnMergedResources { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
