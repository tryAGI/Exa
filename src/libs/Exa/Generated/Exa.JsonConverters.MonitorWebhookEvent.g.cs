#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Exa.JsonConverters
{
    /// <inheritdoc />
    public class MonitorWebhookEventJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Exa.MonitorWebhookEvent>
    {
        /// <inheritdoc />
        public override global::Exa.MonitorWebhookEvent Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorWebhookEventDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorWebhookEventDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.MonitorWebhookEventDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Exa.MonitorWebhookEventMonitorCreatedWebhookEvent? monitorCreated = default;
            if (discriminator?.Type == global::Exa.MonitorWebhookEventDiscriminatorType.MonitorCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorWebhookEventMonitorCreatedWebhookEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorWebhookEventMonitorCreatedWebhookEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.MonitorWebhookEventMonitorCreatedWebhookEvent)}");
                monitorCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.MonitorWebhookEventMonitorUpdatedWebhookEvent? monitorUpdated = default;
            if (discriminator?.Type == global::Exa.MonitorWebhookEventDiscriminatorType.MonitorUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorWebhookEventMonitorUpdatedWebhookEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorWebhookEventMonitorUpdatedWebhookEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.MonitorWebhookEventMonitorUpdatedWebhookEvent)}");
                monitorUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.MonitorWebhookEventMonitorDeletedWebhookEvent? monitorDeleted = default;
            if (discriminator?.Type == global::Exa.MonitorWebhookEventDiscriminatorType.MonitorDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorWebhookEventMonitorDeletedWebhookEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorWebhookEventMonitorDeletedWebhookEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.MonitorWebhookEventMonitorDeletedWebhookEvent)}");
                monitorDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.MonitorWebhookEventMonitorRunCreatedWebhookEvent? monitorRunCreated = default;
            if (discriminator?.Type == global::Exa.MonitorWebhookEventDiscriminatorType.MonitorRunCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorWebhookEventMonitorRunCreatedWebhookEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorWebhookEventMonitorRunCreatedWebhookEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.MonitorWebhookEventMonitorRunCreatedWebhookEvent)}");
                monitorRunCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.MonitorWebhookEventMonitorRunCompletedWebhookEvent? monitorRunCompleted = default;
            if (discriminator?.Type == global::Exa.MonitorWebhookEventDiscriminatorType.MonitorRunCompleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorWebhookEventMonitorRunCompletedWebhookEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorWebhookEventMonitorRunCompletedWebhookEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.MonitorWebhookEventMonitorRunCompletedWebhookEvent)}");
                monitorRunCompleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Exa.MonitorWebhookEvent(
                discriminator?.Type,
                monitorCreated,

                monitorUpdated,

                monitorDeleted,

                monitorRunCreated,

                monitorRunCompleted
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Exa.MonitorWebhookEvent value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsMonitorCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorWebhookEventMonitorCreatedWebhookEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorWebhookEventMonitorCreatedWebhookEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.MonitorWebhookEventMonitorCreatedWebhookEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMonitorCreated(), typeInfo);
            }
            else if (value.IsMonitorUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorWebhookEventMonitorUpdatedWebhookEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorWebhookEventMonitorUpdatedWebhookEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.MonitorWebhookEventMonitorUpdatedWebhookEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMonitorUpdated(), typeInfo);
            }
            else if (value.IsMonitorDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorWebhookEventMonitorDeletedWebhookEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorWebhookEventMonitorDeletedWebhookEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.MonitorWebhookEventMonitorDeletedWebhookEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMonitorDeleted(), typeInfo);
            }
            else if (value.IsMonitorRunCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorWebhookEventMonitorRunCreatedWebhookEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorWebhookEventMonitorRunCreatedWebhookEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.MonitorWebhookEventMonitorRunCreatedWebhookEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMonitorRunCreated(), typeInfo);
            }
            else if (value.IsMonitorRunCompleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorWebhookEventMonitorRunCompletedWebhookEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorWebhookEventMonitorRunCompletedWebhookEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.MonitorWebhookEventMonitorRunCompletedWebhookEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMonitorRunCompleted(), typeInfo);
            }
        }
    }
}