#nullable enable

namespace FishAudio.JsonConverters
{
    /// <inheritdoc />
    public sealed class AgentsIntegrationsConnectionsUpdateCredentialsResponseStatusNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus?>
    {
        /// <inheritdoc />
        public override global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus? Read(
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
                        return global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponseStatusExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponseStatus? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::FishAudio.AgentsIntegrationsConnectionsUpdateCredentialsResponseStatusExtensions.ToValueString(value.Value));
            }
        }
    }
}
