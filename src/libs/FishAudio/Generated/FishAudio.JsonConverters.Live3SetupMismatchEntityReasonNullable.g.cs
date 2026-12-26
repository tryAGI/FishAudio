#nullable enable

namespace FishAudio.JsonConverters
{
    /// <inheritdoc />
    public sealed class Live3SetupMismatchEntityReasonNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::FishAudio.Live3SetupMismatchEntityReason?>
    {
        /// <inheritdoc />
        public override global::FishAudio.Live3SetupMismatchEntityReason? Read(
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
                        return global::FishAudio.Live3SetupMismatchEntityReasonExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::FishAudio.Live3SetupMismatchEntityReason)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::FishAudio.Live3SetupMismatchEntityReason?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::FishAudio.Live3SetupMismatchEntityReason? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::FishAudio.Live3SetupMismatchEntityReasonExtensions.ToValueString(value.Value));
            }
        }
    }
}
