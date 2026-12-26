#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Exa.JsonConverters
{
    /// <inheritdoc />
    public class EventJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Exa.Event>
    {
        /// <inheritdoc />
        public override global::Exa.Event Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.EventDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.EventDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.EventDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Exa.WebsetCreatedEvent? websetCreated = default;
            if (discriminator?.Type == global::Exa.EventDiscriminatorType.WebsetCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.WebsetCreatedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.WebsetCreatedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.WebsetCreatedEvent)}");
                websetCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.WebsetDeletedEvent? websetDeleted = default;
            if (discriminator?.Type == global::Exa.EventDiscriminatorType.WebsetDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.WebsetDeletedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.WebsetDeletedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.WebsetDeletedEvent)}");
                websetDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.WebsetIdleEvent? websetIdle = default;
            if (discriminator?.Type == global::Exa.EventDiscriminatorType.WebsetIdle)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.WebsetIdleEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.WebsetIdleEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.WebsetIdleEvent)}");
                websetIdle = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.WebsetPausedEvent? websetPaused = default;
            if (discriminator?.Type == global::Exa.EventDiscriminatorType.WebsetPaused)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.WebsetPausedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.WebsetPausedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.WebsetPausedEvent)}");
                websetPaused = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.WebsetItemCreatedEvent? websetItemCreated = default;
            if (discriminator?.Type == global::Exa.EventDiscriminatorType.WebsetItemCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.WebsetItemCreatedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.WebsetItemCreatedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.WebsetItemCreatedEvent)}");
                websetItemCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.WebsetItemEnrichedEvent? websetItemEnriched = default;
            if (discriminator?.Type == global::Exa.EventDiscriminatorType.WebsetItemEnriched)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.WebsetItemEnrichedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.WebsetItemEnrichedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.WebsetItemEnrichedEvent)}");
                websetItemEnriched = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.WebsetSearchCreatedEvent? websetSearchCreated = default;
            if (discriminator?.Type == global::Exa.EventDiscriminatorType.WebsetSearchCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.WebsetSearchCreatedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.WebsetSearchCreatedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.WebsetSearchCreatedEvent)}");
                websetSearchCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.WebsetSearchUpdatedEvent? websetSearchUpdated = default;
            if (discriminator?.Type == global::Exa.EventDiscriminatorType.WebsetSearchUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.WebsetSearchUpdatedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.WebsetSearchUpdatedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.WebsetSearchUpdatedEvent)}");
                websetSearchUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.WebsetSearchCanceledEvent? websetSearchCanceled = default;
            if (discriminator?.Type == global::Exa.EventDiscriminatorType.WebsetSearchCanceled)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.WebsetSearchCanceledEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.WebsetSearchCanceledEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.WebsetSearchCanceledEvent)}");
                websetSearchCanceled = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.WebsetSearchCompletedEvent? websetSearchCompleted = default;
            if (discriminator?.Type == global::Exa.EventDiscriminatorType.WebsetSearchCompleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.WebsetSearchCompletedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.WebsetSearchCompletedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.WebsetSearchCompletedEvent)}");
                websetSearchCompleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.ImportCreatedEvent? importCreated = default;
            if (discriminator?.Type == global::Exa.EventDiscriminatorType.ImportCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.ImportCreatedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.ImportCreatedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.ImportCreatedEvent)}");
                importCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.ImportCompletedEvent? importCompleted = default;
            if (discriminator?.Type == global::Exa.EventDiscriminatorType.ImportCompleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.ImportCompletedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.ImportCompletedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.ImportCompletedEvent)}");
                importCompleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.MonitorCreatedEvent? monitorCreated = default;
            if (discriminator?.Type == global::Exa.EventDiscriminatorType.MonitorCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorCreatedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorCreatedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.MonitorCreatedEvent)}");
                monitorCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.MonitorUpdatedEvent? monitorUpdated = default;
            if (discriminator?.Type == global::Exa.EventDiscriminatorType.MonitorUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorUpdatedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorUpdatedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.MonitorUpdatedEvent)}");
                monitorUpdated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.MonitorDeletedEvent? monitorDeleted = default;
            if (discriminator?.Type == global::Exa.EventDiscriminatorType.MonitorDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorDeletedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorDeletedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.MonitorDeletedEvent)}");
                monitorDeleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.MonitorRunCreatedEvent? monitorRunCreated = default;
            if (discriminator?.Type == global::Exa.EventDiscriminatorType.MonitorRunCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorRunCreatedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorRunCreatedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.MonitorRunCreatedEvent)}");
                monitorRunCreated = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.MonitorRunCompletedEvent? monitorRunCompleted = default;
            if (discriminator?.Type == global::Exa.EventDiscriminatorType.MonitorRunCompleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorRunCompletedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorRunCompletedEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.MonitorRunCompletedEvent)}");
                monitorRunCompleted = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Exa.Event(
                discriminator?.Type,
                websetCreated,

                websetDeleted,

                websetIdle,

                websetPaused,

                websetItemCreated,

                websetItemEnriched,

                websetSearchCreated,

                websetSearchUpdated,

                websetSearchCanceled,

                websetSearchCompleted,

                importCreated,

                importCompleted,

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
            global::Exa.Event value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsWebsetCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.WebsetCreatedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.WebsetCreatedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.WebsetCreatedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickWebsetCreated(), typeInfo);
            }
            else if (value.IsWebsetDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.WebsetDeletedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.WebsetDeletedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.WebsetDeletedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickWebsetDeleted(), typeInfo);
            }
            else if (value.IsWebsetIdle)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.WebsetIdleEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.WebsetIdleEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.WebsetIdleEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickWebsetIdle(), typeInfo);
            }
            else if (value.IsWebsetPaused)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.WebsetPausedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.WebsetPausedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.WebsetPausedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickWebsetPaused(), typeInfo);
            }
            else if (value.IsWebsetItemCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.WebsetItemCreatedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.WebsetItemCreatedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.WebsetItemCreatedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickWebsetItemCreated(), typeInfo);
            }
            else if (value.IsWebsetItemEnriched)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.WebsetItemEnrichedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.WebsetItemEnrichedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.WebsetItemEnrichedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickWebsetItemEnriched(), typeInfo);
            }
            else if (value.IsWebsetSearchCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.WebsetSearchCreatedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.WebsetSearchCreatedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.WebsetSearchCreatedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickWebsetSearchCreated(), typeInfo);
            }
            else if (value.IsWebsetSearchUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.WebsetSearchUpdatedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.WebsetSearchUpdatedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.WebsetSearchUpdatedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickWebsetSearchUpdated(), typeInfo);
            }
            else if (value.IsWebsetSearchCanceled)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.WebsetSearchCanceledEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.WebsetSearchCanceledEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.WebsetSearchCanceledEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickWebsetSearchCanceled(), typeInfo);
            }
            else if (value.IsWebsetSearchCompleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.WebsetSearchCompletedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.WebsetSearchCompletedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.WebsetSearchCompletedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickWebsetSearchCompleted(), typeInfo);
            }
            else if (value.IsImportCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.ImportCreatedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.ImportCreatedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.ImportCreatedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickImportCreated(), typeInfo);
            }
            else if (value.IsImportCompleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.ImportCompletedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.ImportCompletedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.ImportCompletedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickImportCompleted(), typeInfo);
            }
            else if (value.IsMonitorCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorCreatedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorCreatedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.MonitorCreatedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMonitorCreated(), typeInfo);
            }
            else if (value.IsMonitorUpdated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorUpdatedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorUpdatedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.MonitorUpdatedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMonitorUpdated(), typeInfo);
            }
            else if (value.IsMonitorDeleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorDeletedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorDeletedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.MonitorDeletedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMonitorDeleted(), typeInfo);
            }
            else if (value.IsMonitorRunCreated)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorRunCreatedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorRunCreatedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.MonitorRunCreatedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMonitorRunCreated(), typeInfo);
            }
            else if (value.IsMonitorRunCompleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.MonitorRunCompletedEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.MonitorRunCompletedEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.MonitorRunCompletedEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMonitorRunCompleted(), typeInfo);
            }
        }
    }
}