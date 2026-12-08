using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the GetTokensFromRefreshToken operation.
/// </summary>
public sealed record GetTokensFromRefreshTokenOperationRequest
{
    public required XAmzTargetGetTokensFromRefreshToken XAmzTarget { get; init; }
}
