#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class AgentsAgentsConfigUpdateCommandApiCommand
{
    private static Argument<string> AgentId { get; } = new(
        name: @"agent-id")
    {
        Description = @"",
    };

    private static Option<global::FishAudio.PublicAgentConfigPatchPayloadMode?> Mode { get; } = new(
        name: @"--mode")
    {
        Description = @"What runs the agent's voice calls. pipeline, the default, chains the agent's speech recognition (asr), language model (llm) and speech model (voice.engine). realtime puts Fish Audio's realtime voice model, realtime-1-mini, on the call. One model listens, takes turns, writes the replies and speaks them in the agent's voice (voice.voice_id), with the agent's prompt and tools. Under realtime the agent keeps its llm, asr, voice.engine, voice.tts_model and turn-taking settings. They do not act on a realtime call and run the agent's text conversations, its tests and the calls the realtime model does not take. It runs sessions in every language. A call it cannot take runs as pipeline with the agent's text-to-speech model. Knowledge base documents are not used on realtime calls.",
    };

    private static Option<global::FishAudio.PublicAgentPromptPatch?> Prompt { get; } = new(
        name: @"--prompt")
    {
        Description = @"",
    };

    private static Option<global::FishAudio.PublicAgentVoicePatch?> Voice { get; } = new(
        name: @"--voice")
    {
        Description = @"",
    };

    private static Option<global::FishAudio.PublicAgentAsrPatch?> Asr { get; } = new(
        name: @"--asr")
    {
        Description = @"",
    };

    private static Option<global::FishAudio.PublicAgentConversationPatch?> Conversation { get; } = new(
        name: @"--conversation")
    {
        Description = @"",
    };

    private static Option<global::FishAudio.PublicAgentToolsPatch?> Tools { get; } = new(
        name: @"--tools")
    {
        Description = @"",
    };

    private static Option<global::FishAudio.PublicAgentWebhooksPatch?> Webhooks { get; } = new(
        name: @"--webhooks")
    {
        Description = @"",
    };

    private static Option<global::FishAudio.PublicAgentKnowledgeBasePatch?> KnowledgeBase { get; } = new(
        name: @"--knowledge-base")
    {
        Description = @"",
    };

    private static Option<global::FishAudio.PublicAgentAnalysisPatch?> Analysis { get; } = new(
        name: @"--analysis")
    {
        Description = @"",
    };

    private static Option<global::FishAudio.PublicAgentGuardrailsPatch?> Guardrails { get; } = new(
        name: @"--guardrails")
    {
        Description = @"",
    };

    private static Option<global::FishAudio.PublicAgentContextPatch?> Context { get; } = new(
        name: @"--context")
    {
        Description = @"",
    };

    private static Option<global::FishAudio.PublicAgentLLMPatch?> Llm { get; } = new(
        name: @"--llm")
    {
        Description = @"",
    };

    private static Option<global::FishAudio.PublicAgentVariablesPatch?> Variables { get; } = new(
        name: @"--variables")
    {
        Description = @"Default values for the {{placeholders}} in the configured text, used when the session supplies none (the map replaces as a whole), and on_missing for a placeholder with neither: keep leaves it as written (default), empty renders it as empty text, reject refuses the session.",
    };
      private static Option<string?> Input { get; } = new(@"--input")
      {
          Description = "Load request JSON from a file path, '-' for stdin, or an inline JSON object/array string.",
      };

      private static Option<string?> RequestJson { get; } = new(@"--request-json")
      {
          Description = "Request body as JSON.",
          Hidden = true,
      };

      private static Option<string?> RequestFile { get; } = new(@"--request-file")
      {
          Description = "Path to a JSON request file, or '-' for stdin.",
          Hidden = true,
      };

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.AgentsConfigUpdateResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
                    {
                        string? text = null;
                        CustomizeResponseText(parseResult, value, ref text);
                        if (!string.IsNullOrWhiteSpace(text))
                        {
                            return text;
                        }

                        var hints = new Dictionary<string, CliFormatHint>(StringComparer.OrdinalIgnoreCase)
                        {
                        };
                        CustomizeResponseFormatHints(hints);
                        return CliRuntime.FormatHumanReadable(value, context, truncateLongStrings, hints);
                    }

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.AgentsConfigUpdateResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"config-update", @"Update Draft Config
Patch the draft configuration section by section; omitted sections keep
their value. Changes only affect live sessions after the next publish.
`prompt.system_prompt` is limited to 64000 tokens, fewer on a model that
lists a smaller `max_system_prompt_tokens` (see List LLM Models), and
32000 when the agent runs `realtime-1-mini` in realtime mode (422
beyond). Keeping it under 2000 tokens is recommended for latency and
cost.
`voice.voice_id` accepts any public voice model id.
`voice.speaking_language` accepts any of the 52 supported ISO 639-1 codes
(the same set the console offers, see the Voice &amp; language docs); anything else is 422.
`voice.additional_voices` lists the languages, from the same codes,
the agent may switch to mid-call when the caller speaks or asks for one,
each with the voice it speaks that language in:
`{""language"": ""es"", ""voice_id"": ""&lt;voice-model-id&gt;""}`, both required. The
agent starts in `voice.speaking_language` with `voice.voice_id`, and the
voice switches with the language. `voice_id` takes what `voice.voice_id`
takes; a `live3` voice name is refused while `voice.engine` is
`fish_tts`. `[]` (the default) clears the list. A session created with
`overrides.voice.speaking_language` and no
`overrides.voice.additional_voices` speaks only that language and does
not switch to these; `overrides.voice.additional_voices` replaces them
for one session.
While it is not empty `asr.multilingual` stays `true`, and publishing
checks every language against the speech model (`live3` speaks en, ja,
zh, ko, es, fr, de and pt), the speech recognition model under
`fish_tts` (`deepgram:nova-3` recognizes en, es, fr, de, hi, ru, pt, ja,
it and nl alongside other languages; the Fish realtime models the eight
`live3` languages) and each language's voice (the `live3` voices speak
English only, so on `live3` only the English entry can use one).
`voice.expressive` (default `true`) enables richer
expressive delivery (emotion steering, laughter and sounds, pauses); off
keeps the standard delivery. The `asr` section configures speech
recognition. `asr.model` picks the model when `voice.engine` is `fish_tts`:
`fish_audio:transcribe-stream-2` or `fish_audio:transcribe-stream-1` (Fish
realtime recognition, which also decides end of turn and whether the caller
is interrupting), or `deepgram:nova-3`. Under `live3`, speech recognition
is managed automatically by the platform. Its former id
`fish_audio:transcribe-1-pro-realtime` is still accepted and reads back as
`fish_audio:transcribe-stream-1`.
`asr.multilingual` (default `false`) lets recognition follow callers who
switch language mid-call, off tells the recognizer to expect
`voice.speaking_language` (models other than `deepgram:nova-3` may still
transcribe clear speech in another language). `asr.strict_language`
(default `false`) enforces the agent's languages whatever
`asr.multilingual` says: `voice.speaking_language`, and with
`voice.additional_voices` also every additional language, all
recognized as usual; a session enforces the languages of the config it
runs: with `overrides.voice.speaking_language` alone that language, with
`overrides.voice.additional_voices` too, those languages. Speech
recognized as
any other language reaches the agent as `[unintelligible speech]`.
Language is detected per utterance, so a short or heavily accented phrase
in one of the agent's languages can occasionally be detected as another
language and replaced too. Only
enable it when you explicitly need to stop the agent from understanding
other languages.
`asr.keyterms` is a recognition
vocabulary of up to 50 plain terms (brand names, product terms, personal
names), each at most 100 characters with no commas or semicolons. `[]`
clears it and 20-50 focused terms work best.
`voice.background_sound` sets a looping ambience the worker mixes under
the agent's voice: `preset` is `off` (default) or one of `office`,
`call_center`, `restaurant`, `cafe`, `city_street`, `phone_line`, `phone_line_digital`,
`custom`. `volume` (0-1, default 0.15) is the
ambience's gain relative to the voice. `custom_asset_id` names a clip
uploaded through `POST /v1/agent/background-sounds`; required with
`preset: ""custom""`, refused otherwise (422). Replaces the whole object;
an explicit null resets it to off. `tool_ids` and
`knowledge_source_ids` replace their attachment lists wholesale and every
id must resolve, else 422. The `knowledge_sources` list a config read
returns under `knowledge_base` is read-only (422 if sent): drop it before
sending a read `knowledge_base` back. `llm.custom` points the agent at
your own OpenAI-compatible endpoint; mutually exclusive with `llm.model`, cleared
with an explicit null. Its `response_timeout_ms` (1000-60000, default
10000 ms, i.e. 10 seconds, when not set) is how long each request waits
for the endpoint to start its response; omitted, the stored value is kept.
Its `send_session_context` (default false) adds a `session` object with the
session's channel, phone numbers, timezone, language, dynamic variables and
metadata to each request; omitted, the stored value is kept while
`base_url` stays the same, and a new `base_url` starts at false. An endpoint
in `llm.fallback.models` has its own `send_session_context`.
`llm.fallback` sets what the agent tries after its
model fails: `platform` (default), `manual` (`models` in order, 1 to 3)
or `off`. In `manual`, each model and `primary` (the agent's own model)
take optional `ttft_timeout_ms` (500-30000, default 5000 ms, i.e. 5
seconds, when not set) and `total_timeout_ms` (1000-120000, at least
`ttft_timeout_ms` when both are set, no limit when not set), and the
first model can set
`parallel.kick_in_ms` (300-10000, default 1500) to run alongside the
agent's own model.

The response is the draft as stored, which can differ from the request:
- Every field comes back. Omitted fields keep their value or default.
- `asr.keyterms` and `voice.pronunciation_dictionary_ids` are trimmed
  and de-duplicated in order.
- `voice.additional_voices` keeps the first entry of each language and
  drops the entry in `voice.speaking_language`, also when a later write
  makes one of them the speaking language, voice included. A `live3`
  voice name in it reads back lowercase. `tool_ids` is de-duplicated in order.
- A tool that was archived drops out of `tool_ids` at the next tools
  write.
- `conversation.interruption_ignore_phrases` collapses inner spaces and
  drops case-insensitive duplicates.
- `conversation.timezone`, transfer phone numbers and transfer text
  fields are trimmed.
- `conversation.eagerness` and `conversation.response_wait_ms` move
  together. The wait wins when both are sent, and the tier is derived
  from it.
- `conversation.response_max_wait_ms: 0` reads back as `null`
  (automatic).
- `conversation.backchannel` keeps the fields you omit.
  `strength: null` goes back to the speech engine's own setting.
- `conversation.reengage` keeps the fields you omit, and
  `conversation.reengage.schedule` reads back as
  `conversation.reengage.steps`.
- `conversation` also returns `reengage_enabled`, copied from
  `reengage.enabled`. It is deprecated.
- `knowledge_base.enabled` becomes `true` when you attach sources and
  omit it.
- `llm.custom.base_url` drops a trailing `/` and `/chat/completions`.
  `llm.custom.model` is trimmed. Setting `llm.custom` resets `llm.model`
  to the platform default.
- Secrets read back as `has_secret`, and `llm.custom.api_key` as `null`.
- `voice.voice_id` reads back as the name while the agent speaks one of
  the `live3` voices. Switching `voice.engine` to `fish_tts` returns it
  to the agent's Voice Library voice, and switching back to `live3`
  restores the name. A new agent, and one still on the default voice
  when it switches to `live3`, starts on `clara`.
- `voice.live3_voice` is deprecated and mirrors that name capitalized
  (`Clara`), `null` when `voice.voice_id` is a Voice Library voice.
- `voice` also returns `keyterms`, `multilingual_asr` and `asr_model`
  copied from `asr`. They are deprecated.
- `config_hash` and `updated_at` are set by the server.

Compare against this response, or against `config_hash`, rather than the
request body. Publishing never rewrites these values.");
                        command.Arguments.Add(AgentId);
                        command.Options.Add(Mode);
                        command.Options.Add(Prompt);
                        command.Options.Add(Voice);
                        command.Options.Add(Asr);
                        command.Options.Add(Conversation);
                        command.Options.Add(Tools);
                        command.Options.Add(Webhooks);
                        command.Options.Add(KnowledgeBase);
                        command.Options.Add(Analysis);
                        command.Options.Add(Guardrails);
                        command.Options.Add(Context);
                        command.Options.Add(Llm);
                        command.Options.Add(Variables);
          command.Options.Add(Input);
          command.Options.Add(RequestJson);
          command.Options.Add(RequestFile);
          command.Validators.Add(result =>
          {
              var hasInput = result.GetResult(Input) is not null;
              var hasRequestJson = result.GetResult(RequestJson) is not null;
              var hasRequestFile = result.GetResult(RequestFile) is not null;
              var specifiedCount = (hasInput ? 1 : 0) + (hasRequestJson ? 1 : 0) + (hasRequestFile ? 1 : 0);
              if (specifiedCount > 1)
              {
                  result.AddError(@"Specify at most one of --input, --request-json, or --request-file.");
              }
          });

        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::FishAudio.PublicAgentConfigPatchPayload>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::FishAudio.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var agentId = parseResult.GetRequiredValue(AgentId);
                        var mode = CliRuntime.WasSpecified(parseResult, Mode) ? parseResult.GetValue(Mode) : (__requestBase is { } __ModeBaseValue ? __ModeBaseValue.Mode : default);
                        var prompt = CliRuntime.WasSpecified(parseResult, Prompt) ? parseResult.GetValue(Prompt) : (__requestBase is { } __PromptBaseValue ? __PromptBaseValue.Prompt : default);
                        var voice = CliRuntime.WasSpecified(parseResult, Voice) ? parseResult.GetValue(Voice) : (__requestBase is { } __VoiceBaseValue ? __VoiceBaseValue.Voice : default);
                        var asr = CliRuntime.WasSpecified(parseResult, Asr) ? parseResult.GetValue(Asr) : (__requestBase is { } __AsrBaseValue ? __AsrBaseValue.Asr : default);
                        var conversation = CliRuntime.WasSpecified(parseResult, Conversation) ? parseResult.GetValue(Conversation) : (__requestBase is { } __ConversationBaseValue ? __ConversationBaseValue.Conversation : default);
                        var tools = CliRuntime.WasSpecified(parseResult, Tools) ? parseResult.GetValue(Tools) : (__requestBase is { } __ToolsBaseValue ? __ToolsBaseValue.Tools : default);
                        var webhooks = CliRuntime.WasSpecified(parseResult, Webhooks) ? parseResult.GetValue(Webhooks) : (__requestBase is { } __WebhooksBaseValue ? __WebhooksBaseValue.Webhooks : default);
                        var knowledgeBase = CliRuntime.WasSpecified(parseResult, KnowledgeBase) ? parseResult.GetValue(KnowledgeBase) : (__requestBase is { } __KnowledgeBaseBaseValue ? __KnowledgeBaseBaseValue.KnowledgeBase : default);
                        var analysis = CliRuntime.WasSpecified(parseResult, Analysis) ? parseResult.GetValue(Analysis) : (__requestBase is { } __AnalysisBaseValue ? __AnalysisBaseValue.Analysis : default);
                        var guardrails = CliRuntime.WasSpecified(parseResult, Guardrails) ? parseResult.GetValue(Guardrails) : (__requestBase is { } __GuardrailsBaseValue ? __GuardrailsBaseValue.Guardrails : default);
                        var context = CliRuntime.WasSpecified(parseResult, Context) ? parseResult.GetValue(Context) : (__requestBase is { } __ContextBaseValue ? __ContextBaseValue.Context : default);
                        var llm = CliRuntime.WasSpecified(parseResult, Llm) ? parseResult.GetValue(Llm) : (__requestBase is { } __LlmBaseValue ? __LlmBaseValue.Llm : default);
                        var variables = CliRuntime.WasSpecified(parseResult, Variables) ? parseResult.GetValue(Variables) : (__requestBase is { } __VariablesBaseValue ? __VariablesBaseValue.Variables : default);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Agents.AgentsConfigUpdateAsync(
                                    agentId: agentId,
                                    mode: mode,
                                    prompt: prompt,
                                    voice: voice,
                                    asr: asr,
                                    conversation: conversation,
                                    tools: tools,
                                    webhooks: webhooks,
                                    knowledgeBase: knowledgeBase,
                                    analysis: analysis,
                                    guardrails: guardrails,
                                    context: context,
                                    llm: llm,
                                    variables: variables,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                await CliRuntime.WriteResponseAsync(
                                    parseResult,
                                    response,
                                    global::FishAudio.SourceGenerationContext.Default,
                                    FormatResponse,
                                    cancellationToken).ConfigureAwait(false);
            }, cancellationToken).ConfigureAwait(false));
        CustomizeCommand(ref command);
        return command;
    }
}