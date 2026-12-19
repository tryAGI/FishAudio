#nullable enable

namespace FishAudio.JsonConverters
{
    /// <inheritdoc />
    public sealed class CampaignCreatePayloadVoicemailMessageOnJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::FishAudio.CampaignCreatePayloadVoicemailMessageOn>
    {
        /// <inheritdoc />
        public override global::FishAudio.CampaignCreatePayloadVoicemailMessageOn Read(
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
                        return global::FishAudio.CampaignCreatePayloadVoicemailMessageOnExtensions.ToEnum(stringValue) ?? throw new global::System.Text.Json.JsonException($"Unknown value '{stringValue}' for global::FishAudio.CampaignCreatePayloadVoicemailMessageOn.");
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::FishAudio.CampaignCreatePayloadVoicemailMessageOn)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::FishAudio.CampaignCreatePayloadVoicemailMessageOn);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::FishAudio.CampaignCreatePayloadVoicemailMessageOn value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            writer.WriteStringValue(global::FishAudio.CampaignCreatePayloadVoicemailMessageOnExtensions.ToValueString(value));
        }
    }
}
