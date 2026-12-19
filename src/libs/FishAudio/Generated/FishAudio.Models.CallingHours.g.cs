
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CallingHours
    {
        /// <summary>
        /// The campaign's time zone, an IANA name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timezone")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Timezone { get; set; }

        /// <summary>
        /// Which clock each contact's calling hours are read on. `infer`: the contact's own `timezone`, else the zones its number can be in, else the campaign's. `provided`: the contact's own `timezone`, else the campaign's. `campaign`: the campaign's for everyone.<br/>
        /// Default Value: infer
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("contact_timezone")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.CallingHoursContactTimezoneJsonConverter))]
        public global::FishAudio.CallingHoursContactTimezone? ContactTimezone { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("windows")]
        public global::System.Collections.Generic.IList<global::FishAudio.CallingWindow>? Windows { get; set; }

        /// <summary>
        /// Dates no call is placed on, each written YYYY-MM-DD and read on the same clock as the windows.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("excluded_dates")]
        public global::System.Collections.Generic.IList<global::System.DateTime>? ExcludedDates { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CallingHours" /> class.
        /// </summary>
        /// <param name="timezone">
        /// The campaign's time zone, an IANA name.
        /// </param>
        /// <param name="contactTimezone">
        /// Which clock each contact's calling hours are read on. `infer`: the contact's own `timezone`, else the zones its number can be in, else the campaign's. `provided`: the contact's own `timezone`, else the campaign's. `campaign`: the campaign's for everyone.<br/>
        /// Default Value: infer
        /// </param>
        /// <param name="windows"></param>
        /// <param name="excludedDates">
        /// Dates no call is placed on, each written YYYY-MM-DD and read on the same clock as the windows.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CallingHours(
            string timezone,
            global::FishAudio.CallingHoursContactTimezone? contactTimezone,
            global::System.Collections.Generic.IList<global::FishAudio.CallingWindow>? windows,
            global::System.Collections.Generic.IList<global::System.DateTime>? excludedDates)
        {
            this.Timezone = timezone ?? throw new global::System.ArgumentNullException(nameof(timezone));
            this.ContactTimezone = contactTimezone;
            this.Windows = windows;
            this.ExcludedDates = excludedDates;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CallingHours" /> class.
        /// </summary>
        public CallingHours()
        {
        }

    }
}