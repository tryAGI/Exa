#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Exa.JsonConverters
{
    /// <inheritdoc />
    public class DecisionAnswerOutputJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Exa.DecisionAnswerOutput>
    {
        /// <inheritdoc />
        public override global::Exa.DecisionAnswerOutput Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.DecisionAnswerOutputDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.DecisionAnswerOutputDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.DecisionAnswerOutputDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Exa.DecisionNoulAnswerOutput? noul = default;
            if (discriminator?.Type == global::Exa.DecisionAnswerOutputDiscriminatorType.Noul)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.DecisionNoulAnswerOutput), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.DecisionNoulAnswerOutput> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.DecisionNoulAnswerOutput)}");
                noul = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.DecisionChoiceAnswerOutput? choice = default;
            if (discriminator?.Type == global::Exa.DecisionAnswerOutputDiscriminatorType.Choice)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.DecisionChoiceAnswerOutput), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.DecisionChoiceAnswerOutput> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.DecisionChoiceAnswerOutput)}");
                choice = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.DecisionScoreAnswerOutput? score = default;
            if (discriminator?.Type == global::Exa.DecisionAnswerOutputDiscriminatorType.Score)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.DecisionScoreAnswerOutput), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.DecisionScoreAnswerOutput> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.DecisionScoreAnswerOutput)}");
                score = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.DecisionRefusalOutput? refusal = default;
            if (discriminator?.Type == global::Exa.DecisionAnswerOutputDiscriminatorType.Refusal)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.DecisionRefusalOutput), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.DecisionRefusalOutput> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.DecisionRefusalOutput)}");
                refusal = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Exa.DecisionAnswerOutput(
                discriminator?.Type,
                noul,

                choice,

                score,

                refusal
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Exa.DecisionAnswerOutput value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsNoul)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.DecisionNoulAnswerOutput), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.DecisionNoulAnswerOutput?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.DecisionNoulAnswerOutput).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickNoul(), typeInfo);
            }
            else if (value.IsChoice)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.DecisionChoiceAnswerOutput), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.DecisionChoiceAnswerOutput?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.DecisionChoiceAnswerOutput).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickChoice(), typeInfo);
            }
            else if (value.IsScore)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.DecisionScoreAnswerOutput), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.DecisionScoreAnswerOutput?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.DecisionScoreAnswerOutput).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickScore(), typeInfo);
            }
            else if (value.IsRefusal)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.DecisionRefusalOutput), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.DecisionRefusalOutput?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.DecisionRefusalOutput).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickRefusal(), typeInfo);
            }
        }
    }
}