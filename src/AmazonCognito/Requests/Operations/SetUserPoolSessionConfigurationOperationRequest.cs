using AmazonCognito.Models.Enums;

namespace AmazonCognito.Requests.Operations;

/// <summary>
/// The inputs of the SetUserPoolSessionConfiguration operation.
/// </summary>
public sealed record SetUserPoolSessionConfigurationOperationRequest
{
    public required XAmzTargetSetUserPoolSessionConfiguration XAmzTarget { get; init; }
}
