#nullable enable

namespace Exa.JsonConverters
{
    /// <inheritdoc />
    public sealed class UpdateUrlMonitorParametersWebhookEventNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Exa.UpdateUrlMonitorParametersWebhookEvent?>
    {
        /// <inheritdoc />
        public override global::Exa.UpdateUrlMonitorParametersWebhookEvent? Read(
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
                        return global::Exa.UpdateUrlMonitorParametersWebhookEventExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Exa.UpdateUrlMonitorParametersWebhookEvent)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Exa.UpdateUrlMonitorParametersWebhookEvent?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Exa.UpdateUrlMonitorParametersWebhookEvent? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Exa.UpdateUrlMonitorParametersWebhookEventExtensions.ToValueString(value.Value));
            }
        }
    }
}
