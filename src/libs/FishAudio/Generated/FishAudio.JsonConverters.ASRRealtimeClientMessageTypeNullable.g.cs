#nullable enable

namespace FishAudio.JsonConverters
{
    /// <inheritdoc />
    public sealed class ASRRealtimeClientMessageTypeNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::FishAudio.ASRRealtimeClientMessageType?>
    {
        /// <inheritdoc />
        public override global::FishAudio.ASRRealtimeClientMessageType? Read(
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
                        return global::FishAudio.ASRRealtimeClientMessageTypeExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::FishAudio.ASRRealtimeClientMessageType)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::FishAudio.ASRRealtimeClientMessageType?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::FishAudio.ASRRealtimeClientMessageType? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::FishAudio.ASRRealtimeClientMessageTypeExtensions.ToValueString(value.Value));
            }
        }
    }
}
