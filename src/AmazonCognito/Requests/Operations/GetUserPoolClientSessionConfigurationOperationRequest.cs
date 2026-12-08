using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the GetUserPoolClientSessionConfiguration operation.
/// </summary>
public sealed record GetUserPoolClientSessionConfigurationOperationRequest
{
    public required XAmzTargetGetUserPoolClientSessionConfiguration XAmzTarget { get; init; }
}
