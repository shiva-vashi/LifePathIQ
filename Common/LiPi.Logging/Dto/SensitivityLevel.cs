using System.Text.Json.Serialization;

namespace LiPi.Logging;

/// <summary>
/// Data-sensitivity classification for the log entry payload.
/// Drives log-sink routing, encryption, and retention policies
/// in regulated industries.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum SensitivityLevel
{
    /// <summary>No sensitive data — standard retention and routing.</summary>
    None = 0,

    /// <summary>Personally Identifiable Information (name, email, address, etc.).</summary>
    Pii = 1,

    /// <summary>Protected Health Information — HIPAA-regulated (healthcare).</summary>
    Phi = 2,

    /// <summary>Payment Card Industry data — PCI-DSS-regulated (e-commerce, finance).</summary>
    Pci = 3,

    /// <summary>Customer Proprietary Network Information — FCC-regulated (telecom).</summary>
    Cpni = 4
}