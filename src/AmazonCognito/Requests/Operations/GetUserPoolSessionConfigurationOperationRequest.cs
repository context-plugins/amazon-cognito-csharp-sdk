using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the GetUserPoolSessionConfiguration operation.
/// </summary>
public sealed record GetUserPoolSessionConfigurationOperationRequest
{
    public required XAmzTargetGetUserPoolSessionConfiguration XAmzTarget { get; init; }
}
