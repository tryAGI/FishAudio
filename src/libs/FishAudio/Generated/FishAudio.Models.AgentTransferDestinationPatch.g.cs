
#nullable enable

namespace FishAudio
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentTransferDestinationPatch
    {
        /// <summary>
        /// Default Value: phone
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AgentTransferDestinationPatchTypeJsonConverter))]
        public global::FishAudio.AgentTransferDestinationPatchType? Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("label")]
        public string? Label { get; set; }

        /// <summary>
        /// Destination in E.164, for type `phone`. Calls through a number bought on the platform can only be transferred to the supported countries. A number in another country is dialed by your own carrier, so it needs an imported SIP number: any imported number for a cold transfer, one with termination configured for a warm transfer. Without such a number in the team the write is rejected. On a call through any other number the destination is left out, and the agent cannot transfer to it.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("phone_number")]
        public string? PhoneNumber { get; set; }

        /// <summary>
        /// Destination for type `sip`: the SIP address to transfer the call to, written `sip:user@host[:port][;transport=udp|tcp|tls]`, for example `sip:support@pbx.example.com`. The host must be a public domain name or IP address, and a `sips:` URI uses TLS. The URI holds only the address, in at most 512 characters: a password, headers or any other parameter is rejected, so use `auth_username` and `auth_password` for credentials and `headers` for SIP headers. Dynamic variables are not supported in the URI.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sip_uri")]
        public string? SipUri { get; set; }

        /// <summary>
        /// Keys pressed once the destination answers, to reach an extension behind a main number or to get through a fixed phone menu, such as `204` or `ww1w204#`. Optional, for `phone` and `sip` destinations. Allowed: `0-9`, `*`, `#`, `w` (a half-second pause) and `W` (a one-second pause), at most 32 of them. A custom dynamic variable such as `{{extension}}` is filled in for each session; system variables are not supported. The value as written, variables included, is at most 100 characters and holds at most 4 variables, each occurrence of a repeated variable counted. When a session has no usable value for it (missing, empty, or not keys once filled in), a transfer to this destination is refused on that session and the agent tells the caller; with `variables.on_missing` set to `reject`, a missing value refuses the session like any other variable. Pressed on warm transfers only: a cold transfer saves it but presses nothing. With `warm_human_detection` on, and always for `direct`, the transfer counts as answered only once a person speaks after the keys: see `warm_human_detection`. Do not put sensitive values in it, because it travels with the call setup. Empty or absent means no keys.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("post_dial_digits")]
        public string? PostDialDigits { get; set; }

        /// <summary>
        /// SIP destinations only: custom SIP headers sent with the transferred call, as an object of header names and values, up to 20. A name starts with `X-` followed by letters, digits and hyphens, at most 64 characters in all, or is `User-to-User`. Names are not case-sensitive and `X-Fish-` names are reserved for headers the platform adds itself. A value is 1 to 1024 printable ASCII characters (128 for `User-to-User`) and can contain dynamic variables such as `{{customer_id}}`, filled in when the session starts. When a value cannot be filled in for a call, for example because a variable has no value and no default, the destination is left out of that call. A warm transfer sends the headers on the call the agent places to the destination. A cold transfer hands them to the caller's carrier, which decides whether to pass them on.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("headers")]
        public global::System.Collections.Generic.Dictionary<string, string>? Headers { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Default Value: cold
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AgentTransferDestinationPatchModeJsonConverter))]
        public global::FishAudio.AgentTransferDestinationPatchMode? Mode { get; set; }

        /// <summary>
        /// Default Value: confirm
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("warm_connect")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AgentTransferDestinationPatchWarmConnectJsonConverter))]
        public global::FishAudio.AgentTransferDestinationPatchWarmConnect? WarmConnect { get; set; }

        /// <summary>
        /// Single keypad character (`0`-`9`, `*`, or `#`) the person who answers can press to accept the call, or `null` (default) to turn it off; empty strings and any other value are rejected. Applies only to warm transfers whose `warm_connect` is `confirm`; kept on the destination and ignored for cold transfers, `briefing`, and `direct`. Spoken acceptance still works, and whichever happens first connects the caller, so this setting does not prevent voicemail or an automated answer from accepting by voice. With `warm_briefing_type` `prompt`, the agent tells the person which key to press or that they can say yes. With `fixed`, include the key in `warm_briefing_instructions` yourself; nothing is added to that text. Pressing the key requires the phone line to deliver keypad signals.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("warm_accept_key")]
        public string? WarmAcceptKey { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("warm_briefing_instructions")]
        public string? WarmBriefingInstructions { get; set; }

        /// <summary>
        /// How `warm_briefing_instructions` is used. Applies to warm transfers whose warm_connect is `confirm` or `briefing`, and is ignored for cold transfers and `direct`. `prompt` (the default): the instructions guide the agent, which words the briefing itself and adds what it knows about the call. `fixed`: the instructions, with `{{variable}}` placeholders filled in, are exactly what the agent says to the person who answers, with nothing added. With `briefing`, the caller is connected once it is said. With `confirm`, the agent then waits for the person's answer and can still tell them more about the call if they ask. When `warm_briefing_instructions` is empty, or only whitespace once placeholders are filled in, `fixed` works like `prompt`. With `warm_press_keys` on and `warm_human_detection` off, the agent first gets through the phone menu and says the instructions once a person answers.<br/>
        /// Default Value: prompt
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("warm_briefing_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AgentTransferDestinationPatchWarmBriefingTypeJsonConverter))]
        public global::FishAudio.AgentTransferDestinationPatchWarmBriefingType? WarmBriefingType { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("warm_briefing_speed")]
        public double? WarmBriefingSpeed { get; set; }

        /// <summary>
        /// Default Value: 30
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("warm_ring_timeout_seconds")]
        public int? WarmRingTimeoutSeconds { get; set; }

        /// <summary>
        /// Default Value: 60
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("warm_confirm_timeout_seconds")]
        public int? WarmConfirmTimeoutSeconds { get; set; }

        /// <summary>
        /// Applies to warm transfers whose warm_connect is `confirm` or `briefing`, and is ignored for cold transfers and `direct`. When true, once the destination answers, the agent stays silent until the other side speaks, then classifies the pickup. A person is briefed as usual. Voicemail or an IVR (phone menu) ends the transfer as failed. A hold queue or silence keeps the agent waiting until `warm_confirm_timeout_seconds` ends the attempt as unreachable. On `confirm` with `warm_accept_key` set, pressing that key without speaking connects immediately. With `post_dial_digits` set, the main number answers first, so the transfer counts as answered only once a person speaks after the keys: hold messages and ringing before that keep the agent silent and waiting. `warm_ring_timeout_seconds`, counted from the dial, bounds that wait and ends it as no answer; `warm_confirm_timeout_seconds` starts when the person speaks. A `direct` destination with `post_dial_digits` always waits this way, then joins the caller once the person has spoken and paused for 1.5 seconds without saying more. If the person keeps talking, the caller is joined about 3 seconds after the person is first heard, once what they said so far has been checked (up to about 3 seconds more). Voicemail or an IVR recognized while it waits fails the transfer instead. A failed transfer follows `on_failure`. Leave it off for destinations whose people are only reachable through a phone menu, because the menu stops the transfer.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("warm_human_detection")]
        public bool? WarmHumanDetection { get; set; }

        /// <summary>
        /// Beta. Key presses on the call in which the agent reaches this destination, for a number that an automated phone menu answers before a person does. Applies to warm transfers whose warm_connect is `confirm` or `briefing`, and is ignored for cold transfers and `direct`. It has no effect while warm_human_detection is true, because that setting ends the transfer when a phone menu answers. With warm_briefing_type `fixed`, the agent gets through the menu first and says `warm_briefing_instructions` word for word once a person answers, unless that text is empty or only whitespace once placeholders are filled in, in which case it words the briefing itself as with `prompt`. The time spent in the menu counts toward `warm_confirm_timeout_seconds`, so such a destination usually needs a longer one. Absent means off. The list of destinations is replaced as a whole, so a destination sent without the field has it off.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("warm_press_keys")]
        public global::FishAudio.AgentTransferPressKeysPatch? WarmPressKeys { get; set; }

        /// <summary>
        /// Compatibility option for warm transfers whose warm_connect is `confirm` or `briefing`, ignored for cold transfers and `direct`. Absent or true (recommended): on the call in which the agent briefs the destination, the agent uses the same turn-taking (response timing: `eagerness`, `response_wait_ms` and `response_max_wait_ms`), interruption (`interruption_sensitivity` and `interruption_ignore_phrases`) and language (`voice.speaking_language`) settings as on the call with the caller. False: that call keeps the older fixed behavior. Destinations that existed before this setting were set to false so their behavior did not change. Either way the destination can interrupt the agent on that call, whatever `interruptible` is set to, except while the agent says `warm_briefing_instructions` word for word under warm_briefing_type `fixed`; talking over that line does not stop it. A destination sent without the field keeps the value of the existing destination it replaces (same label, else a renamed one with the same phone number or SIP URI) and is true when it is new. Send true to switch a destination to the agent's settings.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("warm_consult_uses_agent_settings")]
        public bool? WarmConsultUsesAgentSettings { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("on_failure")]
        public global::FishAudio.AgentTransferOnFailurePatch? OnFailure { get; set; }

        /// <summary>
        /// Default Value: generated
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("announcement_mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AgentTransferDestinationPatchAnnouncementModeJsonConverter))]
        public global::FishAudio.AgentTransferDestinationPatchAnnouncementMode? AnnouncementMode { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("announcement_message")]
        public string? AnnouncementMessage { get; set; }

        /// <summary>
        /// Warm transfers only (all three `warm_connect` options), ignored for cold transfers. When true, the caller and the person at the destination both hear a built-in tone of about one second the moment the destination is connected into the caller's call. Independent of `warm_connected_announcement_mode`: both can be on, and then the tone plays first and the announcement follows. Default false: no tone. Kept when the transfer is switched to cold, and has no effect there.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("warm_connected_tone")]
        public bool? WarmConnectedTone { get; set; }

        /// <summary>
        /// Warm transfers only (all three `warm_connect` options), ignored for cold transfers. A line the agent says, in its own voice, to the caller and the person at the destination right after they are connected, played once and not interruptible, after which the agent leaves. Independent of `warm_connected_tone`: when both are on, the tone plays first and this line follows. `off` (default): no line. `generated`: the agent writes one short line in the caller's language telling both sides who they are connected with and why, starting when the transfer starts; `warm_connected_announcement_instructions` can replace what the line says. `fixed`: the agent says `warm_connected_announcement_message` word for word. The line plays only once its voice is ready, and nothing replaces it: when they connect it is checked once, and with `warm_connected_tone` on it is checked again when the tone ends, so a line that becomes ready during the tone still follows it. Not ready by then (not yet written, or its voice failed): only the tone plays if `warm_connected_tone` is on, otherwise nothing plays. A value outside these three is rejected. Kept when the transfer is switched to cold, and has no effect there.<br/>
        /// Default Value: off
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("warm_connected_announcement_mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::FishAudio.JsonConverters.AgentTransferDestinationPatchWarmConnectedAnnouncementModeJsonConverter))]
        public global::FishAudio.AgentTransferDestinationPatchWarmConnectedAnnouncementMode? WarmConnectedAnnouncementMode { get; set; }

        /// <summary>
        /// Used when `warm_connected_announcement_mode` is `generated`: optional instructions for what the line says, for example "Call them our billing team." They replace the default instructions about what to say (who the caller is connected with, about what); the rules stay the same: one short sentence, in the caller's language, no greeting or question. Empty (default) uses the default instructions. At most 500 characters (counted in UTF-16 code units; most emoji count as two), with surrounding whitespace removed. It can contain dynamic variables such as `{{team_name}}`, filled in when the session starts, and an unknown `{{system.*}}` variable is rejected. Stored apart from `warm_connected_announcement_message` and kept when the mode changes; no effect on cold transfers.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("warm_connected_announcement_instructions")]
        public string? WarmConnectedAnnouncementInstructions { get; set; }

        /// <summary>
        /// Used when `warm_connected_announcement_mode` is `fixed`: the line the agent says word for word to the caller and the destination when they are connected, at most 500 characters (counted in UTF-16 code units; most emoji count as two), with surrounding whitespace removed. It can contain dynamic variables such as `{{team_name}}`, filled in when the session starts, and an unknown `{{system.*}}` variable is rejected. A line that is empty once filled in plays nothing, as if the mode were `off`. Stored apart from `warm_connected_announcement_instructions` and kept when the mode changes; no effect on cold transfers.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("warm_connected_announcement_message")]
        public string? WarmConnectedAnnouncementMessage { get; set; }

        /// <summary>
        /// SIP destinations in `warm` mode only: the digest username the destination's SIP server asks for. The agent places the call to a warm destination itself and answers the server's 401 or 407 challenge with this username and the stored password. A response that carries it means a password is stored. A `cold` destination sent with it is rejected: a cold transfer hands the call to the caller's carrier, which dials the destination and never has the credentials. Send null or an empty string to remove the credentials. A destination sent without the field keeps the credentials of the existing destination it replaces (same label, else a renamed one with the same SIP URI) while it stays a warm SIP destination on the same host and port, and loses them otherwise.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth_username")]
        public string? AuthUsername { get; set; }

        /// <summary>
        /// Write-only digest password that goes with `auth_username`. It is stored encrypted and no response ever returns it. Omit it, or send an empty string, to keep the password already stored for a destination with the same SIP host and port and the same `auth_username`. It is required when the destination is new or its host, port or username changed. Sending the password that is already stored changes nothing. A new password takes effect on calls once the agent is published.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth_password")]
        public string? AuthPassword { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentTransferDestinationPatch" /> class.
        /// </summary>
        /// <param name="type">
        /// Default Value: phone
        /// </param>
        /// <param name="label"></param>
        /// <param name="phoneNumber">
        /// Destination in E.164, for type `phone`. Calls through a number bought on the platform can only be transferred to the supported countries. A number in another country is dialed by your own carrier, so it needs an imported SIP number: any imported number for a cold transfer, one with termination configured for a warm transfer. Without such a number in the team the write is rejected. On a call through any other number the destination is left out, and the agent cannot transfer to it.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="sipUri">
        /// Destination for type `sip`: the SIP address to transfer the call to, written `sip:user@host[:port][;transport=udp|tcp|tls]`, for example `sip:support@pbx.example.com`. The host must be a public domain name or IP address, and a `sips:` URI uses TLS. The URI holds only the address, in at most 512 characters: a password, headers or any other parameter is rejected, so use `auth_username` and `auth_password` for credentials and `headers` for SIP headers. Dynamic variables are not supported in the URI.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="postDialDigits">
        /// Keys pressed once the destination answers, to reach an extension behind a main number or to get through a fixed phone menu, such as `204` or `ww1w204#`. Optional, for `phone` and `sip` destinations. Allowed: `0-9`, `*`, `#`, `w` (a half-second pause) and `W` (a one-second pause), at most 32 of them. A custom dynamic variable such as `{{extension}}` is filled in for each session; system variables are not supported. The value as written, variables included, is at most 100 characters and holds at most 4 variables, each occurrence of a repeated variable counted. When a session has no usable value for it (missing, empty, or not keys once filled in), a transfer to this destination is refused on that session and the agent tells the caller; with `variables.on_missing` set to `reject`, a missing value refuses the session like any other variable. Pressed on warm transfers only: a cold transfer saves it but presses nothing. With `warm_human_detection` on, and always for `direct`, the transfer counts as answered only once a person speaks after the keys: see `warm_human_detection`. Do not put sensitive values in it, because it travels with the call setup. Empty or absent means no keys.
        /// </param>
        /// <param name="headers">
        /// SIP destinations only: custom SIP headers sent with the transferred call, as an object of header names and values, up to 20. A name starts with `X-` followed by letters, digits and hyphens, at most 64 characters in all, or is `User-to-User`. Names are not case-sensitive and `X-Fish-` names are reserved for headers the platform adds itself. A value is 1 to 1024 printable ASCII characters (128 for `User-to-User`) and can contain dynamic variables such as `{{customer_id}}`, filled in when the session starts. When a value cannot be filled in for a call, for example because a variable has no value and no default, the destination is left out of that call. A warm transfer sends the headers on the call the agent places to the destination. A cold transfer hands them to the caller's carrier, which decides whether to pass them on.
        /// </param>
        /// <param name="description"></param>
        /// <param name="mode">
        /// Default Value: cold
        /// </param>
        /// <param name="warmConnect">
        /// Default Value: confirm
        /// </param>
        /// <param name="warmAcceptKey">
        /// Single keypad character (`0`-`9`, `*`, or `#`) the person who answers can press to accept the call, or `null` (default) to turn it off; empty strings and any other value are rejected. Applies only to warm transfers whose `warm_connect` is `confirm`; kept on the destination and ignored for cold transfers, `briefing`, and `direct`. Spoken acceptance still works, and whichever happens first connects the caller, so this setting does not prevent voicemail or an automated answer from accepting by voice. With `warm_briefing_type` `prompt`, the agent tells the person which key to press or that they can say yes. With `fixed`, include the key in `warm_briefing_instructions` yourself; nothing is added to that text. Pressing the key requires the phone line to deliver keypad signals.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="warmBriefingInstructions"></param>
        /// <param name="warmBriefingType">
        /// How `warm_briefing_instructions` is used. Applies to warm transfers whose warm_connect is `confirm` or `briefing`, and is ignored for cold transfers and `direct`. `prompt` (the default): the instructions guide the agent, which words the briefing itself and adds what it knows about the call. `fixed`: the instructions, with `{{variable}}` placeholders filled in, are exactly what the agent says to the person who answers, with nothing added. With `briefing`, the caller is connected once it is said. With `confirm`, the agent then waits for the person's answer and can still tell them more about the call if they ask. When `warm_briefing_instructions` is empty, or only whitespace once placeholders are filled in, `fixed` works like `prompt`. With `warm_press_keys` on and `warm_human_detection` off, the agent first gets through the phone menu and says the instructions once a person answers.<br/>
        /// Default Value: prompt
        /// </param>
        /// <param name="warmBriefingSpeed">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="warmRingTimeoutSeconds">
        /// Default Value: 30
        /// </param>
        /// <param name="warmConfirmTimeoutSeconds">
        /// Default Value: 60
        /// </param>
        /// <param name="warmHumanDetection">
        /// Applies to warm transfers whose warm_connect is `confirm` or `briefing`, and is ignored for cold transfers and `direct`. When true, once the destination answers, the agent stays silent until the other side speaks, then classifies the pickup. A person is briefed as usual. Voicemail or an IVR (phone menu) ends the transfer as failed. A hold queue or silence keeps the agent waiting until `warm_confirm_timeout_seconds` ends the attempt as unreachable. On `confirm` with `warm_accept_key` set, pressing that key without speaking connects immediately. With `post_dial_digits` set, the main number answers first, so the transfer counts as answered only once a person speaks after the keys: hold messages and ringing before that keep the agent silent and waiting. `warm_ring_timeout_seconds`, counted from the dial, bounds that wait and ends it as no answer; `warm_confirm_timeout_seconds` starts when the person speaks. A `direct` destination with `post_dial_digits` always waits this way, then joins the caller once the person has spoken and paused for 1.5 seconds without saying more. If the person keeps talking, the caller is joined about 3 seconds after the person is first heard, once what they said so far has been checked (up to about 3 seconds more). Voicemail or an IVR recognized while it waits fails the transfer instead. A failed transfer follows `on_failure`. Leave it off for destinations whose people are only reachable through a phone menu, because the menu stops the transfer.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="warmPressKeys">
        /// Beta. Key presses on the call in which the agent reaches this destination, for a number that an automated phone menu answers before a person does. Applies to warm transfers whose warm_connect is `confirm` or `briefing`, and is ignored for cold transfers and `direct`. It has no effect while warm_human_detection is true, because that setting ends the transfer when a phone menu answers. With warm_briefing_type `fixed`, the agent gets through the menu first and says `warm_briefing_instructions` word for word once a person answers, unless that text is empty or only whitespace once placeholders are filled in, in which case it words the briefing itself as with `prompt`. The time spent in the menu counts toward `warm_confirm_timeout_seconds`, so such a destination usually needs a longer one. Absent means off. The list of destinations is replaced as a whole, so a destination sent without the field has it off.
        /// </param>
        /// <param name="warmConsultUsesAgentSettings">
        /// Compatibility option for warm transfers whose warm_connect is `confirm` or `briefing`, ignored for cold transfers and `direct`. Absent or true (recommended): on the call in which the agent briefs the destination, the agent uses the same turn-taking (response timing: `eagerness`, `response_wait_ms` and `response_max_wait_ms`), interruption (`interruption_sensitivity` and `interruption_ignore_phrases`) and language (`voice.speaking_language`) settings as on the call with the caller. False: that call keeps the older fixed behavior. Destinations that existed before this setting were set to false so their behavior did not change. Either way the destination can interrupt the agent on that call, whatever `interruptible` is set to, except while the agent says `warm_briefing_instructions` word for word under warm_briefing_type `fixed`; talking over that line does not stop it. A destination sent without the field keeps the value of the existing destination it replaces (same label, else a renamed one with the same phone number or SIP URI) and is true when it is new. Send true to switch a destination to the agent's settings.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="onFailure"></param>
        /// <param name="announcementMode">
        /// Default Value: generated
        /// </param>
        /// <param name="announcementMessage"></param>
        /// <param name="warmConnectedTone">
        /// Warm transfers only (all three `warm_connect` options), ignored for cold transfers. When true, the caller and the person at the destination both hear a built-in tone of about one second the moment the destination is connected into the caller's call. Independent of `warm_connected_announcement_mode`: both can be on, and then the tone plays first and the announcement follows. Default false: no tone. Kept when the transfer is switched to cold, and has no effect there.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="warmConnectedAnnouncementMode">
        /// Warm transfers only (all three `warm_connect` options), ignored for cold transfers. A line the agent says, in its own voice, to the caller and the person at the destination right after they are connected, played once and not interruptible, after which the agent leaves. Independent of `warm_connected_tone`: when both are on, the tone plays first and this line follows. `off` (default): no line. `generated`: the agent writes one short line in the caller's language telling both sides who they are connected with and why, starting when the transfer starts; `warm_connected_announcement_instructions` can replace what the line says. `fixed`: the agent says `warm_connected_announcement_message` word for word. The line plays only once its voice is ready, and nothing replaces it: when they connect it is checked once, and with `warm_connected_tone` on it is checked again when the tone ends, so a line that becomes ready during the tone still follows it. Not ready by then (not yet written, or its voice failed): only the tone plays if `warm_connected_tone` is on, otherwise nothing plays. A value outside these three is rejected. Kept when the transfer is switched to cold, and has no effect there.<br/>
        /// Default Value: off
        /// </param>
        /// <param name="warmConnectedAnnouncementInstructions">
        /// Used when `warm_connected_announcement_mode` is `generated`: optional instructions for what the line says, for example "Call them our billing team." They replace the default instructions about what to say (who the caller is connected with, about what); the rules stay the same: one short sentence, in the caller's language, no greeting or question. Empty (default) uses the default instructions. At most 500 characters (counted in UTF-16 code units; most emoji count as two), with surrounding whitespace removed. It can contain dynamic variables such as `{{team_name}}`, filled in when the session starts, and an unknown `{{system.*}}` variable is rejected. Stored apart from `warm_connected_announcement_message` and kept when the mode changes; no effect on cold transfers.
        /// </param>
        /// <param name="warmConnectedAnnouncementMessage">
        /// Used when `warm_connected_announcement_mode` is `fixed`: the line the agent says word for word to the caller and the destination when they are connected, at most 500 characters (counted in UTF-16 code units; most emoji count as two), with surrounding whitespace removed. It can contain dynamic variables such as `{{team_name}}`, filled in when the session starts, and an unknown `{{system.*}}` variable is rejected. A line that is empty once filled in plays nothing, as if the mode were `off`. Stored apart from `warm_connected_announcement_instructions` and kept when the mode changes; no effect on cold transfers.
        /// </param>
        /// <param name="authUsername">
        /// SIP destinations in `warm` mode only: the digest username the destination's SIP server asks for. The agent places the call to a warm destination itself and answers the server's 401 or 407 challenge with this username and the stored password. A response that carries it means a password is stored. A `cold` destination sent with it is rejected: a cold transfer hands the call to the caller's carrier, which dials the destination and never has the credentials. Send null or an empty string to remove the credentials. A destination sent without the field keeps the credentials of the existing destination it replaces (same label, else a renamed one with the same SIP URI) while it stays a warm SIP destination on the same host and port, and loses them otherwise.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="authPassword">
        /// Write-only digest password that goes with `auth_username`. It is stored encrypted and no response ever returns it. Omit it, or send an empty string, to keep the password already stored for a destination with the same SIP host and port and the same `auth_username`. It is required when the destination is new or its host, port or username changed. Sending the password that is already stored changes nothing. A new password takes effect on calls once the agent is published.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentTransferDestinationPatch(
            global::FishAudio.AgentTransferDestinationPatchType? type,
            string? label,
            string? phoneNumber,
            string? sipUri,
            string? postDialDigits,
            global::System.Collections.Generic.Dictionary<string, string>? headers,
            string? description,
            global::FishAudio.AgentTransferDestinationPatchMode? mode,
            global::FishAudio.AgentTransferDestinationPatchWarmConnect? warmConnect,
            string? warmAcceptKey,
            string? warmBriefingInstructions,
            global::FishAudio.AgentTransferDestinationPatchWarmBriefingType? warmBriefingType,
            double? warmBriefingSpeed,
            int? warmRingTimeoutSeconds,
            int? warmConfirmTimeoutSeconds,
            bool? warmHumanDetection,
            global::FishAudio.AgentTransferPressKeysPatch? warmPressKeys,
            bool? warmConsultUsesAgentSettings,
            global::FishAudio.AgentTransferOnFailurePatch? onFailure,
            global::FishAudio.AgentTransferDestinationPatchAnnouncementMode? announcementMode,
            string? announcementMessage,
            bool? warmConnectedTone,
            global::FishAudio.AgentTransferDestinationPatchWarmConnectedAnnouncementMode? warmConnectedAnnouncementMode,
            string? warmConnectedAnnouncementInstructions,
            string? warmConnectedAnnouncementMessage,
            string? authUsername,
            string? authPassword)
        {
            this.Type = type;
            this.Label = label;
            this.PhoneNumber = phoneNumber;
            this.SipUri = sipUri;
            this.PostDialDigits = postDialDigits;
            this.Headers = headers;
            this.Description = description;
            this.Mode = mode;
            this.WarmConnect = warmConnect;
            this.WarmAcceptKey = warmAcceptKey;
            this.WarmBriefingInstructions = warmBriefingInstructions;
            this.WarmBriefingType = warmBriefingType;
            this.WarmBriefingSpeed = warmBriefingSpeed;
            this.WarmRingTimeoutSeconds = warmRingTimeoutSeconds;
            this.WarmConfirmTimeoutSeconds = warmConfirmTimeoutSeconds;
            this.WarmHumanDetection = warmHumanDetection;
            this.WarmPressKeys = warmPressKeys;
            this.WarmConsultUsesAgentSettings = warmConsultUsesAgentSettings;
            this.OnFailure = onFailure;
            this.AnnouncementMode = announcementMode;
            this.AnnouncementMessage = announcementMessage;
            this.WarmConnectedTone = warmConnectedTone;
            this.WarmConnectedAnnouncementMode = warmConnectedAnnouncementMode;
            this.WarmConnectedAnnouncementInstructions = warmConnectedAnnouncementInstructions;
            this.WarmConnectedAnnouncementMessage = warmConnectedAnnouncementMessage;
            this.AuthUsername = authUsername;
            this.AuthPassword = authPassword;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentTransferDestinationPatch" /> class.
        /// </summary>
        public AgentTransferDestinationPatch()
        {
        }

    }
}