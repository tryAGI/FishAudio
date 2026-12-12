
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// `error` means the credentials stopped working (for example the access token was revoked); `status_detail` says why. Connecting another number of the same WABA with fresh credentials brings it back to `active`.
    /// </summary>
    public enum AgentsWhatsappAccountsGetResponseStatus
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
    public static class AgentsWhatsappAccountsGetResponseStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AgentsWhatsappAccountsGetResponseStatus value)
        {
            return value switch
            {
                AgentsWhatsappAccountsGetResponseStatus.Active => "active",
                AgentsWhatsappAccountsGetResponseStatus.Error => "error",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AgentsWhatsappAccountsGetResponseStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => AgentsWhatsappAccountsGetResponseStatus.Active,
                "error" => AgentsWhatsappAccountsGetResponseStatus.Error,
                _ => null,
            };
        }
    }
}