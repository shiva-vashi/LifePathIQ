using System.Text.Json.Serialization;

namespace LiPi.Logging;

/// <summary>
/// Communication channel — used for both inbound (<see cref="LoggingRequest.SourceType"/>)
/// and outbound (<see cref="LoggingRequest.TargetType"/>) directions.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum TargetType
{
    /// <summary>Email channel.</summary>
    Email = 0,

    /// <summary>SMS (Short Message Service) channel.</summary>
    Sms = 1,

    /// <summary>Physical postal mail channel.</summary>
    Postal = 2,

    /// <summary>Interactive Voice Response (automated) channel.</summary>
    Ivr = 3,

    /// <summary>Mobile app push notification channel.</summary>
    AppPush = 4,

    /// <summary>MMS (Multimedia Messaging Service) channel.</summary>
    Mms = 5,

    /// <summary>In-app notification (social network, mobile app).</summary>
    InAppNotification = 6,

    /// <summary>Real-time WebSocket channel.</summary>
    WebSocket = 7,

    /// <summary>Live phone/voice call (agent or customer-initiated).</summary>
    Phone = 8
}