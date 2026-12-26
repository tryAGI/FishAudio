
#nullable enable

namespace FishAudio
{
    /// <summary>
    /// SIP destinations only: custom SIP headers sent with the transferred call, as an object of header names and values, up to 20. A name starts with `X-` followed by letters, digits and hyphens, at most 64 characters in all, or is `User-to-User`. Names are not case-sensitive and `X-Fish-` names are reserved for headers the platform adds itself. A value is 1 to 1024 printable ASCII characters (128 for `User-to-User`) and can contain dynamic variables such as `{{customer_id}}`, filled in when the session starts. When a value cannot be filled in for a call, for example because a variable has no value and no default, the destination is left out of that call. A warm transfer sends the headers on the call the agent places to the destination. A cold transfer hands them to the caller's carrier, which decides whether to pass them on.
    /// </summary>
    public sealed partial class AgentTransferDestinationPatchHeaders
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}