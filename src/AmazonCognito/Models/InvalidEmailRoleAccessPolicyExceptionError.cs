using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record InvalidEmailRoleAccessPolicyExceptionError
{
    /// <summary>
    /// The message returned when you have an unverified email address or the identity policy isn't set on an email address that Amazon Cognito can access.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
