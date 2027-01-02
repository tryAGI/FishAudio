#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class OpenAPIV1GetAsrRealtimeCommandApiCommand
{
    private static Option<global::FishAudio.GetAsrRealtimeModel?> Model { get; } = new(
        name: @"--model")
    {
        Description = @"The realtime speech-to-text model. `transcribe-stream-2` is recommended; `transcribe-stream-1` is the default. A well-formed name that is not exactly one of these runs on `transcribe-stream-1`. A browser, which cannot send headers, names the model with `?model=` or the `""model"", ""<name>""` subprotocol pair instead.",
    };

    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"get-asr-realtime", @"Realtime Speech to Text (WebSocket)
Stream audio over a WebSocket and receive transcripts turn by turn, with
turn detection, live drafts and conversation context. Connect to
`wss://api.fish.audio/v1/asr/realtime`; this is a WebSocket upgrade, not a
plain HTTP request. The full protocol, with every field, message, limit,
error and close code, is on the
[WebSocket Realtime Speech to Text](https://docs.fish.audio/api-reference/endpoint/websocket/asr-realtime)
page. To transcribe a complete file, use `POST /v1/asr` instead.

## Handshake

From a server, send the same headers as any other API call:

- `Authorization: Bearer &lt;your-api-key&gt;`, an API key with the `stt:write`
  scope (or a Classic key).
- `model: &lt;model&gt;`, optional: `transcribe-stream-2` (recommended) or
  `transcribe-stream-1` (the default). A well-formed name that is not
  exactly one of these runs on `transcribe-stream-1`;
  `session_started.config.model` names the model that serves the session.

A browser cannot send headers, and a long-lived `sk-fish-` key must never
reach a client. Mint a short-lived single-use `ek-fish-` token on your
backend with `POST /v1/auth/tokens`, pass it in the WebSocket subprotocol
list (`[""bearer"", token]`), and name the model in the URL
(`?model=transcribe-stream-2`) or as the subprotocol pair
`""model"", ""&lt;name&gt;""`. Different models named in different places are
refused with 400 (`conflicting_model`).

A refused upgrade is a plain HTTP response with a JSON body
`{""status"", ""message""}`; most refusals also name the reason in the
`x-fish-error-code` header. Each open connection counts against your
concurrency limit until it closes, and sessions are billed per second of
session duration.

## Framing

Every message in both directions is one MessagePack map in a **binary**
frame, with a `type` field. Do not send text frames or JSON. Times are
`*_ms` integers: milliseconds of session audio since the first audio byte.

## Client to server

- `config`: the first message, within 10 seconds of connecting. Sets the
  audio format (`pcm_s16le`, mono, at 8000, 12000, 16000, 22050, 24000,
  32000, 44100 or 48000 Hz), the turn detection mode (`auto`, the default;
  `vad`; or `manual`), the result options and the conversation context.
  Wait for `session_started` before you send audio.
- `audio`: raw PCM bytes in `data`, as MessagePack `bin`. For live audio,
  20 to 40 ms per message.
- `finalize`: commit the current turn now.
- `configure`: change settings during the session; answered by
  `configured`.
- `context_add`: add conversation lines, such as what your agent said.
- `agent_speaking`: in `auto` mode, tell the server when your agent's reply
  is playing, so a short acknowledgement does not take the turn.
- `keepalive`: keep an idle session open. A session closes after 30
  seconds without any client message.
- `audio_done`: no more audio. The server commits the open turn, sends
  `session_done` and closes the connection with 1000.

## Server to client

Every server message carries `seq`, which increases by one per message.

- `session_started`: the effective configuration and the limits.
- `speech_start`: a turn opened.
- `user_turn_taken`: in `auto` mode, the user is taking their turn.
- `draft`: with `results.drafts`, the whole turn so far, not final; each
  draft replaces the previous one. Its `settled_text`, the beginning of
  `text`, is updated when the server is confident.
- `eager_end_of_turn`: with `turn_detection.eager`, the turn has probably
  ended; `turn_resumed` cancels it.
- `user_backchannel`: the user acknowledged without taking the turn while
  your agent was speaking.
- `committed`: the final transcript of the turn. Decide whether to answer
  it by `user_turn`.
- `vad` and `eot_prob`: optional voice-activity and end-of-turn scores.
- `configured`: the reply to `configure`.
- `progress`: watermarks, while the client sends nothing.
- `error`: `error_type`, `code`, `message` and `recoverable`. Match on
  `error_type`.
- `session_done`: sent after `audio_done`, before the server closes the
  connection with 1000.

Ignore fields and message types you do not know: version 1 only ever adds
them.");
                        command.Options.Add(Model);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var model = parseResult.GetValue(Model);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.OpenAPIV1.GetAsrRealtimeAsync(
                                    model: model,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);

                                await CliRuntime.WriteBinaryAsync(parseResult, response, cancellationToken).ConfigureAwait(false);
            }, cancellationToken).ConfigureAwait(false));
        CustomizeCommand(ref command);
        return command;
    }
}