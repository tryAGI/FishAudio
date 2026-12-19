
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// Which clock each contact's calling hours are read on. `infer`: the contact's own `timezone`, else the zones its number can be in, else the campaign's. `provided`: the contact's own `timezone`, else the campaign's. `campaign`: the campaign's for everyone.<br/>
    /// Default Value: infer
    /// </summary>
    public enum CallingHoursContactTimezone
    {
        /// <summary>
        /// the contact's own `timezone`, else the zones its number can be in, else the campaign's. `provided`: the contact's own `timezone`, else the campaign's. `campaign`: the campaign's for everyone.
        /// </summary>
        Campaign,
        /// <summary>
        /// the contact's own `timezone`, else the zones its number can be in, else the campaign's. `provided`: the contact's own `timezone`, else the campaign's. `campaign`: the campaign's for everyone.
        /// </summary>
        Infer,
        /// <summary>
        /// the contact's own `timezone`, else the zones its number can be in, else the campaign's. `provided`: the contact's own `timezone`, else the campaign's. `campaign`: the campaign's for everyone.
        /// </summary>
        Provided,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CallingHoursContactTimezoneExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CallingHoursContactTimezone value)
        {
            return value switch
            {
                CallingHoursContactTimezone.Campaign => "campaign",
                CallingHoursContactTimezone.Infer => "infer",
                CallingHoursContactTimezone.Provided => "provided",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CallingHoursContactTimezone? ToEnum(string value)
        {
            return value switch
            {
                "campaign" => CallingHoursContactTimezone.Campaign,
                "infer" => CallingHoursContactTimezone.Infer,
                "provided" => CallingHoursContactTimezone.Provided,
                _ => null,
            };
        }
    }
}