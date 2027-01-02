
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DoNotCallNumbersPayload
    {
        /// <summary>
        /// Numbers in E.164, e.g. +14155550123. Spaces, dashes, dots and parentheses are ignored.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("phone_numbers")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> PhoneNumbers { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DoNotCallNumbersPayload" /> class.
        /// </summary>
        /// <param name="phoneNumbers">
        /// Numbers in E.164, e.g. +14155550123. Spaces, dashes, dots and parentheses are ignored.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DoNotCallNumbersPayload(
            global::System.Collections.Generic.IList<string> phoneNumbers)
        {
            this.PhoneNumbers = phoneNumbers ?? throw new global::System.ArgumentNullException(nameof(phoneNumbers));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DoNotCallNumbersPayload" /> class.
        /// </summary>
        public DoNotCallNumbersPayload()
        {
        }

    }
}