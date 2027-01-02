
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// `error` means the credentials stopped working (for example the access token was revoked); `status_detail` says why. Connecting another number of the same WABA with fresh credentials brings it back to `active`.
    /// </summary>
    public enum PublicWhatsAppAccountEntityStatus
    {
        /// <summary>
        ///
        /// </summary>
        Active,
        /// <summary>
        ///
        /// </summary>
        Error,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PublicWhatsAppAccountEntityStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PublicWhatsAppAccountEntityStatus value)
        {
            return value switch
            {
                PublicWhatsAppAccountEntityStatus.Active => "active",
                PublicWhatsAppAccountEntityStatus.Error => "error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PublicWhatsAppAccountEntityStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => PublicWhatsAppAccountEntityStatus.Active,
                "error" => PublicWhatsAppAccountEntityStatus.Error,
                _ => null,
            };
        }
    }
}