using System.Text.Json.Serialization;

namespace LiPi.Logging;

/// <summary>
/// Cloud platform that the service is running on or integrating with.
/// Used to segment metrics, route log sinks, and filter dashboards
/// in multi-cloud deployments.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum CloudProvider
{
    /// <summary>Amazon Web Services.</summary>
    Aws = 0,

    /// <summary>Microsoft Azure.</summary>
    Azure = 1,

    /// <summary>On-premises or non-cloud infrastructure.</summary>
    OnPremises = 2
}