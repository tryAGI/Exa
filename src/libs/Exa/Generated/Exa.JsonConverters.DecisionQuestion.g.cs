#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Exa.JsonConverters
{
    /// <inheritdoc />
    public class DecisionQuestionJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Exa.DecisionQuestion>
    {
        /// <inheritdoc />
        public override global::Exa.DecisionQuestion Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.DecisionQuestionDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.DecisionQuestionDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.DecisionQuestionDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Exa.DecisionNoulQuestion? noul = default;
            if (discriminator?.Type == global::Exa.DecisionQuestionDiscriminatorType.Noul)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.DecisionNoulQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.DecisionNoulQuestion> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.DecisionNoulQuestion)}");
                noul = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.DecisionChoiceQuestion? choice = default;
            if (discriminator?.Type == global::Exa.DecisionQuestionDiscriminatorType.Choice)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.DecisionChoiceQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.DecisionChoiceQuestion> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.DecisionChoiceQuestion)}");
                choice = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Exa.DecisionScoreQuestion? score = default;
            if (discriminator?.Type == global::Exa.DecisionQuestionDiscriminatorType.Score)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.DecisionScoreQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.DecisionScoreQuestion> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Exa.DecisionScoreQuestion)}");
                score = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Exa.DecisionQuestion(
                discriminator?.Type,
                noul,

                choice,

                score
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Exa.DecisionQuestion value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsNoul)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.DecisionNoulQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.DecisionNoulQuestion?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.DecisionNoulQuestion).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickNoul(), typeInfo);
            }
            else if (value.IsChoice)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.DecisionChoiceQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.DecisionChoiceQuestion?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.DecisionChoiceQuestion).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickChoice(), typeInfo);
            }
            else if (value.IsScore)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Exa.DecisionScoreQuestion), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Exa.DecisionScoreQuestion?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Exa.DecisionScoreQuestion).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickScore(), typeInfo);
            }
        }
    }
}