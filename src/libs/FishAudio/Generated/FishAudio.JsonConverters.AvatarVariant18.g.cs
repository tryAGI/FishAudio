#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace FishAudio.JsonConverters
{
    /// <inheritdoc />
    public class AvatarVariant18JsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::FishAudio.AvatarVariant18>
    {
        /// <inheritdoc />
        public override global::FishAudio.AvatarVariant18 Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::FishAudio.PublicAgentUpdatePayloadAvatarVariant1Discriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::FishAudio.PublicAgentUpdatePayloadAvatarVariant1Discriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::FishAudio.PublicAgentUpdatePayloadAvatarVariant1Discriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::FishAudio.AgentOrbAvatar? orb = default;
            if (discriminator?.Type == global::FishAudio.PublicAgentUpdatePayloadAvatarVariant1DiscriminatorType.Orb)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::FishAudio.AgentOrbAvatar), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::FishAudio.AgentOrbAvatar> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::FishAudio.AgentOrbAvatar)}");
                orb = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::FishAudio.AgentImageAvatar? image = default;
            if (discriminator?.Type == global::FishAudio.PublicAgentUpdatePayloadAvatarVariant1DiscriminatorType.Image)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::FishAudio.AgentImageAvatar), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::FishAudio.AgentImageAvatar> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::FishAudio.AgentImageAvatar)}");
                image = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::FishAudio.AvatarVariant18(
                discriminator?.Type,
                orb,

                image
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::FishAudio.AvatarVariant18 value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsOrb)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::FishAudio.AgentOrbAvatar), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::FishAudio.AgentOrbAvatar?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::FishAudio.AgentOrbAvatar).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickOrb(), typeInfo);
            }
            else if (value.IsImage)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::FishAudio.AgentImageAvatar), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::FishAudio.AgentImageAvatar?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::FishAudio.AgentImageAvatar).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickImage(), typeInfo);
            }
        }
    }
}