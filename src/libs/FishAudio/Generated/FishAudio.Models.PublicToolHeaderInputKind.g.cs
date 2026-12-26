
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Default Value: custom
    /// </summary>
    public enum PublicToolHeaderInputKind
    {
        /// <summary>
        ///
        /// </summary>
        AuthorizationBasic,
        /// <summary>
        ///
        /// </summary>
        AuthorizationBearer,
        /// <summary>
        ///
        /// </summary>
        Custom,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PublicToolHeaderInputKindExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicToolHeaderInputKind value)
        {
            return value switch
            {
                PublicToolHeaderInputKind.AuthorizationBasic => "authorization_basic",
                PublicToolHeaderInputKind.AuthorizationBearer => "authorization_bearer",
                PublicToolHeaderInputKind.Custom => "custom",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicToolHeaderInputKind? ToEnum(string value)
        {
            return value switch
            {
                "authorization_basic" => PublicToolHeaderInputKind.AuthorizationBasic,
                "authorization_bearer" => PublicToolHeaderInputKind.AuthorizationBearer,
                "custom" => PublicToolHeaderInputKind.Custom,
                _ => null,
            };
        }
    }
}