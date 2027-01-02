
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public enum CallingWindowDay
    {
        /// <summary>
        ///
        /// </summary>
        Fri,
        /// <summary>
        ///
        /// </summary>
        Mon,
        /// <summary>
        ///
        /// </summary>
        Sat,
        /// <summary>
        ///
        /// </summary>
        Sun,
        /// <summary>
        ///
        /// </summary>
        Thu,
        /// <summary>
        ///
        /// </summary>
        Tue,
        /// <summary>
        ///
        /// </summary>
        Wed,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CallingWindowDayExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CallingWindowDay value)
        {
            return value switch
            {
                CallingWindowDay.Fri => "fri",
                CallingWindowDay.Mon => "mon",
                CallingWindowDay.Sat => "sat",
                CallingWindowDay.Sun => "sun",
                CallingWindowDay.Thu => "thu",
                CallingWindowDay.Tue => "tue",
                CallingWindowDay.Wed => "wed",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CallingWindowDay? ToEnum(string value)
        {
            return value switch
            {
                "fri" => CallingWindowDay.Fri,
                "mon" => CallingWindowDay.Mon,
                "sat" => CallingWindowDay.Sat,
                "sun" => CallingWindowDay.Sun,
                "thu" => CallingWindowDay.Thu,
                "tue" => CallingWindowDay.Tue,
                "wed" => CallingWindowDay.Wed,
                _ => null,
            };
        }
    }
}