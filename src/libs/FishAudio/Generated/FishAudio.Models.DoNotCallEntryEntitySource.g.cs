
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// How the number got on the list. `call`: the person asked not to be called again during an outbound call. `manual`: added in the console. `api`: added through this API.
    /// </summary>
    public enum DoNotCallEntryEntitySource
    {
        /// <summary>
        /// the person asked not to be called again during an outbound call. `manual`: added in the console. `api`: added through this API.
        /// </summary>
        Api,
        /// <summary>
        /// the person asked not to be called again during an outbound call. `manual`: added in the console. `api`: added through this API.
        /// </summary>
        Call,
        /// <summary>
        /// the person asked not to be called again during an outbound call. `manual`: added in the console. `api`: added through this API.
        /// </summary>
        Manual,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class DoNotCallEntryEntitySourceExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this DoNotCallEntryEntitySource value)
        {
            return value switch
            {
                DoNotCallEntryEntitySource.Api => "api",
                DoNotCallEntryEntitySource.Call => "call",
                DoNotCallEntryEntitySource.Manual => "manual",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static DoNotCallEntryEntitySource? ToEnum(string value)
        {
            return value switch
            {
                "api" => DoNotCallEntryEntitySource.Api,
                "call" => DoNotCallEntryEntitySource.Call,
                "manual" => DoNotCallEntryEntitySource.Manual,
                _ => null,
            };
        }
    }
}