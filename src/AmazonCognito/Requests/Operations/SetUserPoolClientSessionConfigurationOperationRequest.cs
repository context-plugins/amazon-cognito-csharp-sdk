using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the SetUserPoolClientSessionConfiguration operation.
/// </summary>
public sealed record SetUserPoolClientSessionConfigurationOperationRequest
{
    public required XAmzTargetSetUserPoolClientSessionConfiguration XAmzTarget { get; init; }
}
