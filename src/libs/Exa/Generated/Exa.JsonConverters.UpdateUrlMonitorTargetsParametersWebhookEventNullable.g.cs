#nullable enable

namespace Exa.JsonConverters
{
    /// <inheritdoc />
    public sealed class UpdateUrlMonitorTargetsParametersWebhookEventNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Exa.UpdateUrlMonitorTargetsParametersWebhookEvent?>
    {
        /// <inheritdoc />
        public override global::Exa.UpdateUrlMonitorTargetsParametersWebhookEvent? Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::Exa.UpdateUrlMonitorTargetsParametersWebhookEventExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Exa.UpdateUrlMonitorTargetsParametersWebhookEvent)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Exa.UpdateUrlMonitorTargetsParametersWebhookEvent?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Exa.UpdateUrlMonitorTargetsParametersWebhookEvent? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Exa.UpdateUrlMonitorTargetsParametersWebhookEventExtensions.ToValueString(value.Value));
            }
        }
    }
}
