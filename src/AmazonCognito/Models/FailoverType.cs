using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record FailoverType
{
    /// <summary>
    /// The secondary Amazon Web Services Region to use for failover when the primary region becomes unavailable.
    /// </summary>
    [JsonPropertyName("SecondaryRegion")]
    public required string SecondaryRegion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the Amazon Web Services Route53 healthcheck that controls routing. If the healthcheck is healthy, traffic will be routed to the primary replica, and if the healthcheck is unhealthy, traffic will be routed to the secondary region.
    /// </summary>
    [JsonPropertyName("PrimaryRoute53HealthCheckId")]
    public required string PrimaryRoute53HealthCheckId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
