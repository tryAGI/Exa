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

            global::Exa.MonitorCreatedWebhookEvent? monitorCreated = default;
            if (discriminator?.Type == global::Exa.MonitorWebhookEventDiscriminatorType.MonitorCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorCreatedWebhookEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorCreatedWebhookEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.MonitorCreatedWebhookEvent)}");
                monitorCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.MonitorUpdatedWebhookEvent? monitorUpdated = default;
            if (discriminator?.Type == global::Exa.MonitorWebhookEventDiscriminatorType.MonitorUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorUpdatedWebhookEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorUpdatedWebhookEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.MonitorUpdatedWebhookEvent)}");
                monitorUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.MonitorDeletedWebhookEvent? monitorDeleted = default;
            if (discriminator?.Type == global::Exa.MonitorWebhookEventDiscriminatorType.MonitorDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorDeletedWebhookEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorDeletedWebhookEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.MonitorDeletedWebhookEvent)}");
                monitorDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.MonitorRunCreatedWebhookEvent? monitorRunCreated = default;
            if (discriminator?.Type == global::Exa.MonitorWebhookEventDiscriminatorType.MonitorRunCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorRunCreatedWebhookEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorRunCreatedWebhookEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.MonitorRunCreatedWebhookEvent)}");
                monitorRunCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.MonitorRunCompletedWebhookEvent? monitorRunCompleted = default;
            if (discriminator?.Type == global::Exa.MonitorWebhookEventDiscriminatorType.MonitorRunCompleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorRunCompletedWebhookEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorRunCompletedWebhookEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.MonitorRunCompletedWebhookEvent)}");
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
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorCreatedWebhookEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorCreatedWebhookEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.MonitorCreatedWebhookEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMonitorCreated(), typeInfo);
            }
            else if (value.IsMonitorUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorUpdatedWebhookEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorUpdatedWebhookEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.MonitorUpdatedWebhookEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMonitorUpdated(), typeInfo);
            }
            else if (value.IsMonitorDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorDeletedWebhookEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorDeletedWebhookEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.MonitorDeletedWebhookEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMonitorDeleted(), typeInfo);
            }
            else if (value.IsMonitorRunCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorRunCreatedWebhookEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorRunCreatedWebhookEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.MonitorRunCreatedWebhookEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMonitorRunCreated(), typeInfo);
            }
            else if (value.IsMonitorRunCompleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorRunCompletedWebhookEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorRunCompletedWebhookEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.MonitorRunCompletedWebhookEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMonitorRunCompleted(), typeInfo);
            }
        }
    }
}