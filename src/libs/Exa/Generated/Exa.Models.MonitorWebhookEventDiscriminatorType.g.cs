
#nullable enable

namespace Exa
{
    /// <summary>
    ///
    /// </summary>
    public enum MonitorWebhookEventDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        MonitorCreated,
        /// <summary>
        ///
        /// </summary>
        MonitorDeleted,
        /// <summary>
        ///
        /// </summary>
        MonitorRunCompleted,
        /// <summary>
        ///
        /// </summary>
        MonitorRunCreated,
        /// <summary>
        ///
        /// </summary>
        MonitorUpdated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class MonitorWebhookEventDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this MonitorWebhookEventDiscriminatorType value)
        {
            return value switch
            {
                MonitorWebhookEventDiscriminatorType.MonitorCreated => "monitor.created",
                MonitorWebhookEventDiscriminatorType.MonitorDeleted => "monitor.deleted",
                MonitorWebhookEventDiscriminatorType.MonitorRunCompleted => "monitor.run.completed",
                MonitorWebhookEventDiscriminatorType.MonitorRunCreated => "monitor.run.created",
                MonitorWebhookEventDiscriminatorType.MonitorUpdated => "monitor.updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static MonitorWebhookEventDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "monitor.created" => MonitorWebhookEventDiscriminatorType.MonitorCreated,
                "monitor.deleted" => MonitorWebhookEventDiscriminatorType.MonitorDeleted,
                "monitor.run.completed" => MonitorWebhookEventDiscriminatorType.MonitorRunCompleted,
                "monitor.run.created" => MonitorWebhookEventDiscriminatorType.MonitorRunCreated,
                "monitor.updated" => MonitorWebhookEventDiscriminatorType.MonitorUpdated,
                _ => null,
            };
        }
    }
}