using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record ListUserImportJobsResponse
{
    /// <summary>
    /// An array of user import jobs from the requested user pool. For each, the response includes logging destination, status, and the Amazon S3 pre-signed URL for CSV upload.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserImportJobs")]
    public IReadOnlyList<UserImportJobType>? UserImportJobs { get; init; }

    /// <summary>
    /// The identifier that Amazon Cognito returned with the previous request to this operation. When you include a pagination token in your request, Amazon Cognito returns the next set of items in the list. By use of this token, you can paginate through the full list of items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaginationToken")]
    public string? PaginationToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListUserImportJobsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UserImportJobs.ValueEquals(other.UserImportJobs)
            && PaginationToken.ValueEquals(other.PaginationToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(UserImportJobs);
        hash.AddValue(PaginationToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
