#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct AvatarVariant17 : global::System.IEquatable<AvatarVariant17>
    {
        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.PublicAgentCreatePayloadAvatarVariant1DiscriminatorType? Type { get; }

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::FishAudio.AgentOrbAvatar? Orb { get; init; }
#else
        public global::FishAudio.AgentOrbAvatar? Orb { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Orb))]
#endif
        public bool IsOrb => Orb != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickOrb(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::FishAudio.AgentOrbAvatar? value)
        {
            value = Orb;
            return IsOrb;
        }

        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentOrbAvatar PickOrb() => Orb is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Orb' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::FishAudio.AgentImageAvatar? Image { get; init; }
#else
        public global::FishAudio.AgentImageAvatar? Image { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Image))]
#endif
        public bool IsImage => Image != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickImage(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::FishAudio.AgentImageAvatar? value)
        {
            value = Image;
            return IsImage;
        }

        /// <summary>
        ///
        /// </summary>
        public global::FishAudio.AgentImageAvatar PickImage() => Image is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Image' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator AvatarVariant17(global::FishAudio.AgentOrbAvatar value) => new AvatarVariant17((global::FishAudio.AgentOrbAvatar?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::FishAudio.AgentOrbAvatar?(AvatarVariant17 @this) => @this.Orb;

        /// <summary>
        ///
        /// </summary>
        public AvatarVariant17(global::FishAudio.AgentOrbAvatar? value)
        {
            Orb = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AvatarVariant17 FromOrb(global::FishAudio.AgentOrbAvatar? value) => new AvatarVariant17(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AvatarVariant17(global::FishAudio.AgentImageAvatar value) => new AvatarVariant17((global::FishAudio.AgentImageAvatar?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::FishAudio.AgentImageAvatar?(AvatarVariant17 @this) => @this.Image;

        /// <summary>
        ///
        /// </summary>
        public AvatarVariant17(global::FishAudio.AgentImageAvatar? value)
        {
            Image = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AvatarVariant17 FromImage(global::FishAudio.AgentImageAvatar? value) => new AvatarVariant17(value);

        /// <summary>
        ///
        /// </summary>
        public AvatarVariant17(
            global::FishAudio.PublicAgentCreatePayloadAvatarVariant1DiscriminatorType? type,
            global::FishAudio.AgentOrbAvatar? orb,
            global::FishAudio.AgentImageAvatar? image
            )
        {
            Type = type;

            Orb = orb;
            Image = image;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Image as object ??
            Orb as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Orb?.ToString() ??
            Image?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsOrb && !IsImage || !IsOrb && IsImage;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::FishAudio.AgentOrbAvatar, TResult>? orb = null,
            global::System.Func<global::FishAudio.AgentImageAvatar, TResult>? image = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Orb is { } __value0 && orb != null)
            {
                return orb(__value0);
            }
            else if (Image is { } __value1 && image != null)
            {
                return image(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::FishAudio.AgentOrbAvatar>? orb = null,

            global::System.Action<global::FishAudio.AgentImageAvatar>? image = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Orb is { } __value0)
            {
                orb?.Invoke(__value0);
            }
            else if (Image is { } __value1)
            {
                image?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::FishAudio.AgentOrbAvatar>? orb = null,
            global::System.Action<global::FishAudio.AgentImageAvatar>? image = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Orb is { } __value0)
            {
                orb?.Invoke(__value0);
            }
            else if (Image is { } __value1)
            {
                image?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Orb,
                typeof(global::FishAudio.AgentOrbAvatar),
                Image,
                typeof(global::FishAudio.AgentImageAvatar),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(AvatarVariant17 other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::FishAudio.AgentOrbAvatar?>.Default.Equals(Orb, other.Orb) &&
                global::System.Collections.Generic.EqualityComparer<global::FishAudio.AgentImageAvatar?>.Default.Equals(Image, other.Image)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(AvatarVariant17 obj1, AvatarVariant17 obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<AvatarVariant17>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(AvatarVariant17 obj1, AvatarVariant17 obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is AvatarVariant17 o && Equals(o);
        }
    }
}
