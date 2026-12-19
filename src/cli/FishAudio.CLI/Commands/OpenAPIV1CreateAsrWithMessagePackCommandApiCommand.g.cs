#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class OpenAPIV1CreateAsrWithMessagePackCommandApiCommand
{
    private static Option<global::FishAudio.CreateAsrModel?> Model { get; } = new(
        name: @"--model")
    {
        Description = @"The speech-to-text model. `transcribe-2-pro` is recommended. `transcribe-1-pro` is the previous Pro model. `transcribe-1` is deprecated and retires on December 31, 2026. If the header is missing or its value is not an exact match, the request is served and billed as `transcribe-1`, without an error. Send it for multipart and MessagePack requests alike; a `model` field in the body is ignored.",
    };

    private static Option<byte[]> Audio { get; } = new(
        name: @"--audio")
    {
        Description = @"The recording, exactly one per request: a file part in a multipart form, or binary (`bin`) bytes in MessagePack. The format is detected from the contents, not the file name. The Pro models accept WAV, MP3, AAC (including M4A/MP4), FLAC, Ogg (Opus or Vorbis), WebM/Matroska and MOV (the first audio track of a video); `transcribe-1` accepts WAV, MP3, AAC, FLAC and Ogg. AIFF, Core Audio Format, WMA, AMR, AC-3 and raw (headerless) PCM are not supported. Base64 audio in a JSON body is not supported either.",
        Required = true,
    };

    private static Option<global::FishAudio.AnyOf<bool?, global::FishAudio.CreateAsrRequestDiarize?>?> Diarize { get; } = new(
        name: @"--diarize")
    {
        Description = @"Pro models only. `auto` (the default) or `true`: return `speaker_turns` when timestamps are requested, and speaker markers in `text`. `false`: omit `speaker_turns` and the speaker markers in `text`; the rest of the transcript does not change. In multipart forms, send `auto`, `true` or `false`, in any letter case; in MessagePack, a boolean or one of those lowercase strings.",
    };

    private static Option<global::System.Collections.Generic.IList<string>?> Keyterms { get; } = new(
        name: @"--keyterms")
    {
        Description = @"`transcribe-2-pro` only; `transcribe-1-pro` ignores it. Up to 128 words or short phrases that may be spoken, such as names, products and technical terms, for the transcript to spell as you list them. List only terms likely to occur. In multipart forms, repeat the field once per term; in MessagePack, send an array of strings (`nil` or an empty array means none). Each term, once leading and trailing whitespace is removed and each run of whitespace inside it is read as one space, is at most 50 characters and 8 words; it cannot be empty, contain an ASCII comma, any of `\ < > [ ] { }`, or control and invisible formatting characters (the zero-width non-joiner and joiner aside), or start with `style:`, `format:`, `verbatim:`, `tags:`, `language hint:` or `glossary:` in any letter case. A term listed twice is used once; two that differ only in letter case or character width are refused. All the terms together must fit in the model's limit of 1024 tokens. A term that breaks a rule returns 400 `invalid_parameter`, naming its position (such as `keyterms[3]`). Key terms do not change the price.",
    };
    private static readonly CreateAsrRequestOptionSet CreateAsrRequestOptionSetOptions = CreateAsrRequestOptionSet.Create();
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

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.ASRResponseEntity value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.ASRResponseEntity value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"create-asr-with-message-pack", @"Speech to Text
Transcribe one audio file. Send the audio as `multipart/form-data` (a file
upload) or `application/msgpack`, with the same field names in both;
multipart values are text, MessagePack values are typed. The request is
synchronous: the response arrives when the whole file has been transcribed.

## Select a model

Choose the model with the `model` HTTP header, written exactly, in
lowercase. A `model` field in the body is ignored.

- `transcribe-2-pro`: recommended. Recordings up to 60 minutes, with
  speaker markers, speaker turns and emotion and vocal-event cues. Adds
  `text_format`, `verbatim` and `keyterms`, and passes your `language`
  hint to the model.
- `transcribe-1-pro`: the previous Pro model. Recordings up to 60 minutes,
  with speaker markers, speaker turns and cues.
- `transcribe-1`: deprecated, retiring on December 31, 2026. General
  transcription of short recordings, up to 50 MiB per request.

If the header is missing or its value is not an exact match (for example
`Transcribe-1-Pro` or `transcribe-2`), the request is served and billed as
`transcribe-1`, without an error; `text_format`, `verbatim` and
`keyterms` are then ignored. With `transcribe-1`, send only `audio`,
`language` and `ignore_timestamps`: the other fields are for the Pro
models.

## Validation

`tag_audio_events`, `diarize`, the speaker counts, `text_format`,
`verbatim` and `keyterms` are validated strictly. In multipart forms, send
each of them at most once, except `keyterms`, which is sent once per term.
Any other value, a repeated field or a conflicting combination returns 400
`invalid_parameter`.

## Limits

Up to 60 minutes of audio per request with either Pro model (longer audio
returns 400 `audio_too_long`). For long recordings, send compressed audio
such as MP3, Opus or AAC; a request that is too large returns 413.
Processing time grows with the length of the recording and can take
several minutes, so set a generous client timeout. Send a whole
conversation as one request: speaker labels are consistent only within one
response. Each request holds one of your account's concurrent request
slots until it is answered. Requests that return an error are not billed.

See [Speech to Text](https://docs.fish.audio/api-reference/endpoint/openapi-v1/speech-to-text)
for the full reference.");
                        command.Options.Add(Model);
                        command.Options.Add(Audio);
                        command.Options.Add(Diarize);
                        command.Options.Add(Keyterms);                        command.Options.Add(CreateAsrRequestOptionSetOptions.Audioname);
                        command.Options.Add(CreateAsrRequestOptionSetOptions.Language);
                        command.Options.Add(CreateAsrRequestOptionSetOptions.IgnoreTimestamps);
                        command.Options.Add(CreateAsrRequestOptionSetOptions.TagAudioEvents);
                        command.Options.Add(CreateAsrRequestOptionSetOptions.NumSpeakers);
                        command.Options.Add(CreateAsrRequestOptionSetOptions.MinSpeakers);
                        command.Options.Add(CreateAsrRequestOptionSetOptions.MaxSpeakers);
                        command.Options.Add(CreateAsrRequestOptionSetOptions.TextFormat);
                        command.Options.Add(CreateAsrRequestOptionSetOptions.Verbatim);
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
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::FishAudio.CreateAsrRequest>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::FishAudio.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var model = parseResult.GetValue(Model);
                        var audio = parseResult.GetRequiredValue(Audio);
                        var diarize = CliRuntime.WasSpecified(parseResult, Diarize) ? parseResult.GetValue(Diarize) : (__requestBase is { } __DiarizeBaseValue ? __DiarizeBaseValue.Diarize : default);
                        var keyterms = CliRuntime.WasSpecified(parseResult, Keyterms) ? parseResult.GetValue(Keyterms) : (__requestBase is { } __KeytermsBaseValue ? __KeytermsBaseValue.Keyterms : default);                        var audioname = parseResult.GetRequiredValue(CreateAsrRequestOptionSetOptions.Audioname);
                        var language = CliRuntime.WasSpecified(parseResult, CreateAsrRequestOptionSetOptions.Language) ? parseResult.GetValue(CreateAsrRequestOptionSetOptions.Language) : (__requestBase is { } __LanguageBaseValue ? __LanguageBaseValue.Language : default);
                        var ignoreTimestamps = CliRuntime.WasSpecified(parseResult, CreateAsrRequestOptionSetOptions.IgnoreTimestamps) ? parseResult.GetValue(CreateAsrRequestOptionSetOptions.IgnoreTimestamps) : (__requestBase is { } __IgnoreTimestampsBaseValue ? __IgnoreTimestampsBaseValue.IgnoreTimestamps : default);
                        var tagAudioEvents = CliRuntime.WasSpecified(parseResult, CreateAsrRequestOptionSetOptions.TagAudioEvents) ? parseResult.GetValue(CreateAsrRequestOptionSetOptions.TagAudioEvents) : (__requestBase is { } __TagAudioEventsBaseValue ? __TagAudioEventsBaseValue.TagAudioEvents : default);
                        var numSpeakers = CliRuntime.WasSpecified(parseResult, CreateAsrRequestOptionSetOptions.NumSpeakers) ? parseResult.GetValue(CreateAsrRequestOptionSetOptions.NumSpeakers) : (__requestBase is { } __NumSpeakersBaseValue ? __NumSpeakersBaseValue.NumSpeakers : default);
                        var minSpeakers = CliRuntime.WasSpecified(parseResult, CreateAsrRequestOptionSetOptions.MinSpeakers) ? parseResult.GetValue(CreateAsrRequestOptionSetOptions.MinSpeakers) : (__requestBase is { } __MinSpeakersBaseValue ? __MinSpeakersBaseValue.MinSpeakers : default);
                        var maxSpeakers = CliRuntime.WasSpecified(parseResult, CreateAsrRequestOptionSetOptions.MaxSpeakers) ? parseResult.GetValue(CreateAsrRequestOptionSetOptions.MaxSpeakers) : (__requestBase is { } __MaxSpeakersBaseValue ? __MaxSpeakersBaseValue.MaxSpeakers : default);
                        var textFormat = CliRuntime.WasSpecified(parseResult, CreateAsrRequestOptionSetOptions.TextFormat) ? parseResult.GetValue(CreateAsrRequestOptionSetOptions.TextFormat) : (__requestBase is { } __TextFormatBaseValue ? __TextFormatBaseValue.TextFormat : default);
                        var verbatim = CliRuntime.WasSpecified(parseResult, CreateAsrRequestOptionSetOptions.Verbatim) ? parseResult.GetValue(CreateAsrRequestOptionSetOptions.Verbatim) : (__requestBase is { } __VerbatimBaseValue ? __VerbatimBaseValue.Verbatim : default);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.OpenAPIV1.CreateAsrWithMessagePackAsync(
                                    model: model,
                                    audio: audio,
                                    diarize: diarize,
                                    keyterms: keyterms,
                                    audioname: audioname,
                                    language: language,
                                    ignoreTimestamps: ignoreTimestamps,
                                    tagAudioEvents: tagAudioEvents,
                                    numSpeakers: numSpeakers,
                                    minSpeakers: minSpeakers,
                                    maxSpeakers: maxSpeakers,
                                    textFormat: textFormat,
                                    verbatim: verbatim,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                if (!await CliRuntime.TryWriteOutputDirectoryAsync(
                                        parseResult,
                                        response,
                                        global::FishAudio.SourceGenerationContext.Default,
                                        @"Segments",
                                        cancellationToken).ConfigureAwait(false))
                                {
                                await CliRuntime.WriteResponseAsync(
                                    parseResult,
                                    response,
                                    global::FishAudio.SourceGenerationContext.Default,
                                    FormatResponse,
                                    cancellationToken).ConfigureAwait(false);
                                }
            }, cancellationToken).ConfigureAwait(false));
        CustomizeCommand(ref command);
        return command;
    }
}