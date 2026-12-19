#nullable enable

namespace Exa.JsonConverters
{
    /// <inheritdoc />
    public sealed class UpdateUrlMonitorTargetsParametersStatusNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Exa.UpdateUrlMonitorTargetsParametersStatus?>
    {
        /// <inheritdoc />
        public override global::Exa.UpdateUrlMonitorTargetsParametersStatus? Read(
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
                        return global::Exa.UpdateUrlMonitorTargetsParametersStatusExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Exa.UpdateUrlMonitorTargetsParametersStatus)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Exa.UpdateUrlMonitorTargetsParametersStatus?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Exa.UpdateUrlMonitorTargetsParametersStatus? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Exa.UpdateUrlMonitorTargetsParametersStatusExtensions.ToValueString(value.Value));
            }
        }
    }
}
