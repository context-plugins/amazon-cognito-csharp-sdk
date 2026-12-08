using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record ListUserPoolClientSecretsRequest
{
    /// <summary>
    /// The ID of the user pool that contains the app client.
    /// </summary>
    [JsonPropertyName("UserPoolId")]
    public required string UserPoolId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the app client whose secrets you want to list.
    /// </summary>
    [JsonPropertyName("ClientId")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// This API operation returns a limited number of results. The pagination token is an identifier that you can present in an additional API request with the same parameters. When you include the pagination token, Amazon Cognito returns the next set of items after the current list. Subsequent requests return a new pagination token. By use of this token, you can paginate through the full list of items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
