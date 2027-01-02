#nullable enable

namespace FishAudio
{
    public partial interface IOpenAPIV1Client
    {
        /// <summary>
        /// Realtime Speech to Text (WebSocket)<br/>
        /// Stream audio over a WebSocket and receive transcripts turn by turn, with<br/>
        /// turn detection, live drafts and conversation context. Connect to<br/>
        /// `wss://api.fish.audio/v1/asr/realtime`; this is a WebSocket upgrade, not a<br/>
        /// plain HTTP request. The full protocol, with every field, message, limit,<br/>
        /// error and close code, is on the<br/>
        /// [WebSocket Realtime Speech to Text](https://docs.fish.audio/api-reference/endpoint/websocket/asr-realtime)<br/>
        /// page. To transcribe a complete file, use `POST /v1/asr` instead.<br/>
        /// ## Handshake<br/>
        /// From a server, send the same headers as any other API call:<br/>
        /// - `Authorization: Bearer &lt;your-api-key&gt;`, an API key with the `stt:write`<br/>
        ///   scope (or a Classic key).<br/>
        /// - `model: &lt;model&gt;`, optional: `transcribe-stream-2` (recommended) or<br/>
        ///   `transcribe-stream-1` (the default). A well-formed name that is not<br/>
        ///   exactly one of these runs on `transcribe-stream-1`;<br/>
        ///   `session_started.config.model` names the model that serves the session.<br/>
        /// A browser cannot send headers, and a long-lived `sk-fish-` key must never<br/>
        /// reach a client. Mint a short-lived single-use `ek-fish-` token on your<br/>
        /// backend with `POST /v1/auth/tokens`, pass it in the WebSocket subprotocol<br/>
        /// list (`["bearer", token]`), and name the model in the URL<br/>
        /// (`?model=transcribe-stream-2`) or as the subprotocol pair<br/>
        /// `"model", "&lt;name&gt;"`. Different models named in different places are<br/>
        /// refused with 400 (`conflicting_model`).<br/>
        /// A refused upgrade is a plain HTTP response with a JSON body<br/>
        /// `{"status", "message"}`; most refusals also name the reason in the<br/>
        /// `x-fish-error-code` header. Each open connection counts against your<br/>
        /// concurrency limit until it closes, and sessions are billed per second of<br/>
        /// session duration.<br/>
        /// ## Framing<br/>
        /// Every message in both directions is one MessagePack map in a **binary**<br/>
        /// frame, with a `type` field. Do not send text frames or JSON. Times are<br/>
        /// `*_ms` integers: milliseconds of session audio since the first audio byte.<br/>
        /// ## Client to server<br/>
        /// - `config`: the first message, within 10 seconds of connecting. Sets the<br/>
        ///   audio format (`pcm_s16le`, mono, at 8000, 12000, 16000, 22050, 24000,<br/>
        ///   32000, 44100 or 48000 Hz), the turn detection mode (`auto`, the default;<br/>
        ///   `vad`; or `manual`), the result options and the conversation context.<br/>
        ///   Wait for `session_started` before you send audio.<br/>
        /// - `audio`: raw PCM bytes in `data`, as MessagePack `bin`. For live audio,<br/>
        ///   20 to 40 ms per message.<br/>
        /// - `finalize`: commit the current turn now.<br/>
        /// - `configure`: change settings during the session; answered by<br/>
        ///   `configured`.<br/>
        /// - `context_add`: add conversation lines, such as what your agent said.<br/>
        /// - `agent_speaking`: in `auto` mode, tell the server when your agent's reply<br/>
        ///   is playing, so a short acknowledgement does not take the turn.<br/>
        /// - `keepalive`: keep an idle session open. A session closes after 30<br/>
        ///   seconds without any client message.<br/>
        /// - `audio_done`: no more audio. The server commits the open turn, sends<br/>
        ///   `session_done` and closes the connection with 1000.<br/>
        /// ## Server to client<br/>
        /// Every server message carries `seq`, which increases by one per message.<br/>
        /// - `session_started`: the effective configuration and the limits.<br/>
        /// - `speech_start`: a turn opened.<br/>
        /// - `user_turn_taken`: in `auto` mode, the user is taking their turn.<br/>
        /// - `draft`: with `results.drafts`, the whole turn so far, not final; each<br/>
        ///   draft replaces the previous one. Its `settled_text`, the beginning of<br/>
        ///   `text`, is updated when the server is confident.<br/>
        /// - `eager_end_of_turn`: with `turn_detection.eager`, the turn has probably<br/>
        ///   ended; `turn_resumed` cancels it.<br/>
        /// - `user_backchannel`: the user acknowledged without taking the turn while<br/>
        ///   your agent was speaking.<br/>
        /// - `committed`: the final transcript of the turn. Decide whether to answer<br/>
        ///   it by `user_turn`.<br/>
        /// - `vad` and `eot_prob`: optional voice-activity and end-of-turn scores.<br/>
        /// - `configured`: the reply to `configure`.<br/>
        /// - `progress`: watermarks, while the client sends nothing.<br/>
        /// - `error`: `error_type`, `code`, `message` and `recoverable`. Match on<br/>
        ///   `error_type`.<br/>
        /// - `session_done`: sent after `audio_done`, before the server closes the<br/>
        ///   connection with 1000.<br/>
        /// Ignore fields and message types you do not know: version 1 only ever adds<br/>
        /// them.
        /// </summary>
        /// <param name="model">
        /// Default Value: transcribe-stream-1
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// import asyncio<br/>
        /// import wave<br/>
        /// import msgpack<br/>
        /// import websockets<br/>
        /// CHUNK_MS = 40  # ms of audio per message; 20-40 ms suits live audio<br/>
        /// async def send_audio(socket, wav, rate) -&gt; None:<br/>
        ///     # Send the audio in real time, as a microphone would, then audio_done.<br/>
        ///     loop = asyncio.get_running_loop()<br/>
        ///     start, sent_ms = loop.time(), 0<br/>
        ///     while chunk := wav.readframes(rate * CHUNK_MS // 1000):<br/>
        ///         await socket.send(msgpack.packb({"type": "audio", "data": chunk}))<br/>
        ///         sent_ms += CHUNK_MS<br/>
        ///         await asyncio.sleep(max(0.0, start + sent_ms / 1000 - loop.time()))<br/>
        ///     await socket.send(msgpack.packb({"type": "audio_done"}))<br/>
        /// async def main() -&gt; None:<br/>
        ///     # A 16-bit PCM mono WAV file at 8000, 12000, 16000, 22050, 24000, 32000,<br/>
        ///     # 44100 or 48000 Hz: any other sample rate is refused.<br/>
        ///     wav = wave.open("speech.wav", "rb")<br/>
        ///     rate = wav.getframerate()<br/>
        ///     async with websockets.connect(<br/>
        ///         "wss://api.fish.audio/v1/asr/realtime",<br/>
        ///         additional_headers={<br/>
        ///             "Authorization": "Bearer &lt;token&gt;",<br/>
        ///             "model": "transcribe-stream-2",<br/>
        ///         },<br/>
        ///     ) as socket:<br/>
        ///         await socket.send(<br/>
        ///             msgpack.packb(<br/>
        ///                 {<br/>
        ///                     "type": "config",<br/>
        ///                     "audio": {"format": "pcm_s16le", "sample_rate": rate, "channels": 1},<br/>
        ///                     "turn_detection": {"mode": "auto"},<br/>
        ///                 }<br/>
        ///             )<br/>
        ///         )<br/>
        ///         sender = None<br/>
        ///         try:<br/>
        ///             async for frame in socket:<br/>
        ///                 message = msgpack.unpackb(frame)<br/>
        ///                 if message["type"] == "session_started":<br/>
        ///                     # Send audio once the session has started.<br/>
        ///                     sender = asyncio.create_task(send_audio(socket, wav, rate))<br/>
        ///                 elif message["type"] == "committed" and message.get("user_turn", True):<br/>
        ///                     print(message["text"])<br/>
        ///                 elif message["type"] == "error":<br/>
        ///                     print(f"{message['error_type']}: {message['message']}")<br/>
        ///                 # Ignore message types you do not know.<br/>
        ///         finally:<br/>
        ///             if sender:<br/>
        ///                 sender.cancel()<br/>
        /// asyncio.run(main())
        /// </remarks>
        global::System.Threading.Tasks.Task<byte[]> GetAsrRealtimeAsync(
            global::FishAudio.GetAsrRealtimeModel? model = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Realtime Speech to Text (WebSocket)<br/>
        /// Stream audio over a WebSocket and receive transcripts turn by turn, with<br/>
        /// turn detection, live drafts and conversation context. Connect to<br/>
        /// `wss://api.fish.audio/v1/asr/realtime`; this is a WebSocket upgrade, not a<br/>
        /// plain HTTP request. The full protocol, with every field, message, limit,<br/>
        /// error and close code, is on the<br/>
        /// [WebSocket Realtime Speech to Text](https://docs.fish.audio/api-reference/endpoint/websocket/asr-realtime)<br/>
        /// page. To transcribe a complete file, use `POST /v1/asr` instead.<br/>
        /// ## Handshake<br/>
        /// From a server, send the same headers as any other API call:<br/>
        /// - `Authorization: Bearer &lt;your-api-key&gt;`, an API key with the `stt:write`<br/>
        ///   scope (or a Classic key).<br/>
        /// - `model: &lt;model&gt;`, optional: `transcribe-stream-2` (recommended) or<br/>
        ///   `transcribe-stream-1` (the default). A well-formed name that is not<br/>
        ///   exactly one of these runs on `transcribe-stream-1`;<br/>
        ///   `session_started.config.model` names the model that serves the session.<br/>
        /// A browser cannot send headers, and a long-lived `sk-fish-` key must never<br/>
        /// reach a client. Mint a short-lived single-use `ek-fish-` token on your<br/>
        /// backend with `POST /v1/auth/tokens`, pass it in the WebSocket subprotocol<br/>
        /// list (`["bearer", token]`), and name the model in the URL<br/>
        /// (`?model=transcribe-stream-2`) or as the subprotocol pair<br/>
        /// `"model", "&lt;name&gt;"`. Different models named in different places are<br/>
        /// refused with 400 (`conflicting_model`).<br/>
        /// A refused upgrade is a plain HTTP response with a JSON body<br/>
        /// `{"status", "message"}`; most refusals also name the reason in the<br/>
        /// `x-fish-error-code` header. Each open connection counts against your<br/>
        /// concurrency limit until it closes, and sessions are billed per second of<br/>
        /// session duration.<br/>
        /// ## Framing<br/>
        /// Every message in both directions is one MessagePack map in a **binary**<br/>
        /// frame, with a `type` field. Do not send text frames or JSON. Times are<br/>
        /// `*_ms` integers: milliseconds of session audio since the first audio byte.<br/>
        /// ## Client to server<br/>
        /// - `config`: the first message, within 10 seconds of connecting. Sets the<br/>
        ///   audio format (`pcm_s16le`, mono, at 8000, 12000, 16000, 22050, 24000,<br/>
        ///   32000, 44100 or 48000 Hz), the turn detection mode (`auto`, the default;<br/>
        ///   `vad`; or `manual`), the result options and the conversation context.<br/>
        ///   Wait for `session_started` before you send audio.<br/>
        /// - `audio`: raw PCM bytes in `data`, as MessagePack `bin`. For live audio,<br/>
        ///   20 to 40 ms per message.<br/>
        /// - `finalize`: commit the current turn now.<br/>
        /// - `configure`: change settings during the session; answered by<br/>
        ///   `configured`.<br/>
        /// - `context_add`: add conversation lines, such as what your agent said.<br/>
        /// - `agent_speaking`: in `auto` mode, tell the server when your agent's reply<br/>
        ///   is playing, so a short acknowledgement does not take the turn.<br/>
        /// - `keepalive`: keep an idle session open. A session closes after 30<br/>
        ///   seconds without any client message.<br/>
        /// - `audio_done`: no more audio. The server commits the open turn, sends<br/>
        ///   `session_done` and closes the connection with 1000.<br/>
        /// ## Server to client<br/>
        /// Every server message carries `seq`, which increases by one per message.<br/>
        /// - `session_started`: the effective configuration and the limits.<br/>
        /// - `speech_start`: a turn opened.<br/>
        /// - `user_turn_taken`: in `auto` mode, the user is taking their turn.<br/>
        /// - `draft`: with `results.drafts`, the whole turn so far, not final; each<br/>
        ///   draft replaces the previous one. Its `settled_text`, the beginning of<br/>
        ///   `text`, is updated when the server is confident.<br/>
        /// - `eager_end_of_turn`: with `turn_detection.eager`, the turn has probably<br/>
        ///   ended; `turn_resumed` cancels it.<br/>
        /// - `user_backchannel`: the user acknowledged without taking the turn while<br/>
        ///   your agent was speaking.<br/>
        /// - `committed`: the final transcript of the turn. Decide whether to answer<br/>
        ///   it by `user_turn`.<br/>
        /// - `vad` and `eot_prob`: optional voice-activity and end-of-turn scores.<br/>
        /// - `configured`: the reply to `configure`.<br/>
        /// - `progress`: watermarks, while the client sends nothing.<br/>
        /// - `error`: `error_type`, `code`, `message` and `recoverable`. Match on<br/>
        ///   `error_type`.<br/>
        /// - `session_done`: sent after `audio_done`, before the server closes the<br/>
        ///   connection with 1000.<br/>
        /// Ignore fields and message types you do not know: version 1 only ever adds<br/>
        /// them.
        /// </summary>
        /// <param name="model">
        /// Default Value: transcribe-stream-1
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// import asyncio<br/>
        /// import wave<br/>
        /// import msgpack<br/>
        /// import websockets<br/>
        /// CHUNK_MS = 40  # ms of audio per message; 20-40 ms suits live audio<br/>
        /// async def send_audio(socket, wav, rate) -&gt; None:<br/>
        ///     # Send the audio in real time, as a microphone would, then audio_done.<br/>
        ///     loop = asyncio.get_running_loop()<br/>
        ///     start, sent_ms = loop.time(), 0<br/>
        ///     while chunk := wav.readframes(rate * CHUNK_MS // 1000):<br/>
        ///         await socket.send(msgpack.packb({"type": "audio", "data": chunk}))<br/>
        ///         sent_ms += CHUNK_MS<br/>
        ///         await asyncio.sleep(max(0.0, start + sent_ms / 1000 - loop.time()))<br/>
        ///     await socket.send(msgpack.packb({"type": "audio_done"}))<br/>
        /// async def main() -&gt; None:<br/>
        ///     # A 16-bit PCM mono WAV file at 8000, 12000, 16000, 22050, 24000, 32000,<br/>
        ///     # 44100 or 48000 Hz: any other sample rate is refused.<br/>
        ///     wav = wave.open("speech.wav", "rb")<br/>
        ///     rate = wav.getframerate()<br/>
        ///     async with websockets.connect(<br/>
        ///         "wss://api.fish.audio/v1/asr/realtime",<br/>
        ///         additional_headers={<br/>
        ///             "Authorization": "Bearer &lt;token&gt;",<br/>
        ///             "model": "transcribe-stream-2",<br/>
        ///         },<br/>
        ///     ) as socket:<br/>
        ///         await socket.send(<br/>
        ///             msgpack.packb(<br/>
        ///                 {<br/>
        ///                     "type": "config",<br/>
        ///                     "audio": {"format": "pcm_s16le", "sample_rate": rate, "channels": 1},<br/>
        ///                     "turn_detection": {"mode": "auto"},<br/>
        ///                 }<br/>
        ///             )<br/>
        ///         )<br/>
        ///         sender = None<br/>
        ///         try:<br/>
        ///             async for frame in socket:<br/>
        ///                 message = msgpack.unpackb(frame)<br/>
        ///                 if message["type"] == "session_started":<br/>
        ///                     # Send audio once the session has started.<br/>
        ///                     sender = asyncio.create_task(send_audio(socket, wav, rate))<br/>
        ///                 elif message["type"] == "committed" and message.get("user_turn", True):<br/>
        ///                     print(message["text"])<br/>
        ///                 elif message["type"] == "error":<br/>
        ///                     print(f"{message['error_type']}: {message['message']}")<br/>
        ///                 # Ignore message types you do not know.<br/>
        ///         finally:<br/>
        ///             if sender:<br/>
        ///                 sender.cancel()<br/>
        /// asyncio.run(main())
        /// </remarks>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> GetAsrRealtimeAsStreamAsync(
            global::FishAudio.GetAsrRealtimeModel? model = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Realtime Speech to Text (WebSocket)<br/>
        /// Stream audio over a WebSocket and receive transcripts turn by turn, with<br/>
        /// turn detection, live drafts and conversation context. Connect to<br/>
        /// `wss://api.fish.audio/v1/asr/realtime`; this is a WebSocket upgrade, not a<br/>
        /// plain HTTP request. The full protocol, with every field, message, limit,<br/>
        /// error and close code, is on the<br/>
        /// [WebSocket Realtime Speech to Text](https://docs.fish.audio/api-reference/endpoint/websocket/asr-realtime)<br/>
        /// page. To transcribe a complete file, use `POST /v1/asr` instead.<br/>
        /// ## Handshake<br/>
        /// From a server, send the same headers as any other API call:<br/>
        /// - `Authorization: Bearer &lt;your-api-key&gt;`, an API key with the `stt:write`<br/>
        ///   scope (or a Classic key).<br/>
        /// - `model: &lt;model&gt;`, optional: `transcribe-stream-2` (recommended) or<br/>
        ///   `transcribe-stream-1` (the default). A well-formed name that is not<br/>
        ///   exactly one of these runs on `transcribe-stream-1`;<br/>
        ///   `session_started.config.model` names the model that serves the session.<br/>
        /// A browser cannot send headers, and a long-lived `sk-fish-` key must never<br/>
        /// reach a client. Mint a short-lived single-use `ek-fish-` token on your<br/>
        /// backend with `POST /v1/auth/tokens`, pass it in the WebSocket subprotocol<br/>
        /// list (`["bearer", token]`), and name the model in the URL<br/>
        /// (`?model=transcribe-stream-2`) or as the subprotocol pair<br/>
        /// `"model", "&lt;name&gt;"`. Different models named in different places are<br/>
        /// refused with 400 (`conflicting_model`).<br/>
        /// A refused upgrade is a plain HTTP response with a JSON body<br/>
        /// `{"status", "message"}`; most refusals also name the reason in the<br/>
        /// `x-fish-error-code` header. Each open connection counts against your<br/>
        /// concurrency limit until it closes, and sessions are billed per second of<br/>
        /// session duration.<br/>
        /// ## Framing<br/>
        /// Every message in both directions is one MessagePack map in a **binary**<br/>
        /// frame, with a `type` field. Do not send text frames or JSON. Times are<br/>
        /// `*_ms` integers: milliseconds of session audio since the first audio byte.<br/>
        /// ## Client to server<br/>
        /// - `config`: the first message, within 10 seconds of connecting. Sets the<br/>
        ///   audio format (`pcm_s16le`, mono, at 8000, 12000, 16000, 22050, 24000,<br/>
        ///   32000, 44100 or 48000 Hz), the turn detection mode (`auto`, the default;<br/>
        ///   `vad`; or `manual`), the result options and the conversation context.<br/>
        ///   Wait for `session_started` before you send audio.<br/>
        /// - `audio`: raw PCM bytes in `data`, as MessagePack `bin`. For live audio,<br/>
        ///   20 to 40 ms per message.<br/>
        /// - `finalize`: commit the current turn now.<br/>
        /// - `configure`: change settings during the session; answered by<br/>
        ///   `configured`.<br/>
        /// - `context_add`: add conversation lines, such as what your agent said.<br/>
        /// - `agent_speaking`: in `auto` mode, tell the server when your agent's reply<br/>
        ///   is playing, so a short acknowledgement does not take the turn.<br/>
        /// - `keepalive`: keep an idle session open. A session closes after 30<br/>
        ///   seconds without any client message.<br/>
        /// - `audio_done`: no more audio. The server commits the open turn, sends<br/>
        ///   `session_done` and closes the connection with 1000.<br/>
        /// ## Server to client<br/>
        /// Every server message carries `seq`, which increases by one per message.<br/>
        /// - `session_started`: the effective configuration and the limits.<br/>
        /// - `speech_start`: a turn opened.<br/>
        /// - `user_turn_taken`: in `auto` mode, the user is taking their turn.<br/>
        /// - `draft`: with `results.drafts`, the whole turn so far, not final; each<br/>
        ///   draft replaces the previous one. Its `settled_text`, the beginning of<br/>
        ///   `text`, is updated when the server is confident.<br/>
        /// - `eager_end_of_turn`: with `turn_detection.eager`, the turn has probably<br/>
        ///   ended; `turn_resumed` cancels it.<br/>
        /// - `user_backchannel`: the user acknowledged without taking the turn while<br/>
        ///   your agent was speaking.<br/>
        /// - `committed`: the final transcript of the turn. Decide whether to answer<br/>
        ///   it by `user_turn`.<br/>
        /// - `vad` and `eot_prob`: optional voice-activity and end-of-turn scores.<br/>
        /// - `configured`: the reply to `configure`.<br/>
        /// - `progress`: watermarks, while the client sends nothing.<br/>
        /// - `error`: `error_type`, `code`, `message` and `recoverable`. Match on<br/>
        ///   `error_type`.<br/>
        /// - `session_done`: sent after `audio_done`, before the server closes the<br/>
        ///   connection with 1000.<br/>
        /// Ignore fields and message types you do not know: version 1 only ever adds<br/>
        /// them.
        /// </summary>
        /// <param name="model">
        /// Default Value: transcribe-stream-1
        /// </param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// import asyncio<br/>
        /// import wave<br/>
        /// import msgpack<br/>
        /// import websockets<br/>
        /// CHUNK_MS = 40  # ms of audio per message; 20-40 ms suits live audio<br/>
        /// async def send_audio(socket, wav, rate) -&gt; None:<br/>
        ///     # Send the audio in real time, as a microphone would, then audio_done.<br/>
        ///     loop = asyncio.get_running_loop()<br/>
        ///     start, sent_ms = loop.time(), 0<br/>
        ///     while chunk := wav.readframes(rate * CHUNK_MS // 1000):<br/>
        ///         await socket.send(msgpack.packb({"type": "audio", "data": chunk}))<br/>
        ///         sent_ms += CHUNK_MS<br/>
        ///         await asyncio.sleep(max(0.0, start + sent_ms / 1000 - loop.time()))<br/>
        ///     await socket.send(msgpack.packb({"type": "audio_done"}))<br/>
        /// async def main() -&gt; None:<br/>
        ///     # A 16-bit PCM mono WAV file at 8000, 12000, 16000, 22050, 24000, 32000,<br/>
        ///     # 44100 or 48000 Hz: any other sample rate is refused.<br/>
        ///     wav = wave.open("speech.wav", "rb")<br/>
        ///     rate = wav.getframerate()<br/>
        ///     async with websockets.connect(<br/>
        ///         "wss://api.fish.audio/v1/asr/realtime",<br/>
        ///         additional_headers={<br/>
        ///             "Authorization": "Bearer &lt;token&gt;",<br/>
        ///             "model": "transcribe-stream-2",<br/>
        ///         },<br/>
        ///     ) as socket:<br/>
        ///         await socket.send(<br/>
        ///             msgpack.packb(<br/>
        ///                 {<br/>
        ///                     "type": "config",<br/>
        ///                     "audio": {"format": "pcm_s16le", "sample_rate": rate, "channels": 1},<br/>
        ///                     "turn_detection": {"mode": "auto"},<br/>
        ///                 }<br/>
        ///             )<br/>
        ///         )<br/>
        ///         sender = None<br/>
        ///         try:<br/>
        ///             async for frame in socket:<br/>
        ///                 message = msgpack.unpackb(frame)<br/>
        ///                 if message["type"] == "session_started":<br/>
        ///                     # Send audio once the session has started.<br/>
        ///                     sender = asyncio.create_task(send_audio(socket, wav, rate))<br/>
        ///                 elif message["type"] == "committed" and message.get("user_turn", True):<br/>
        ///                     print(message["text"])<br/>
        ///                 elif message["type"] == "error":<br/>
        ///                     print(f"{message['error_type']}: {message['message']}")<br/>
        ///                 # Ignore message types you do not know.<br/>
        ///         finally:<br/>
        ///             if sender:<br/>
        ///                 sender.cancel()<br/>
        /// asyncio.run(main())
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::System.IO.Stream>> GetAsrRealtimeAsStreamAsResponseAsync(
            global::FishAudio.GetAsrRealtimeModel? model = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Realtime Speech to Text (WebSocket)<br/>
        /// Stream audio over a WebSocket and receive transcripts turn by turn, with<br/>
        /// turn detection, live drafts and conversation context. Connect to<br/>
        /// `wss://api.fish.audio/v1/asr/realtime`; this is a WebSocket upgrade, not a<br/>
        /// plain HTTP request. The full protocol, with every field, message, limit,<br/>
        /// error and close code, is on the<br/>
        /// [WebSocket Realtime Speech to Text](https://docs.fish.audio/api-reference/endpoint/websocket/asr-realtime)<br/>
        /// page. To transcribe a complete file, use `POST /v1/asr` instead.<br/>
        /// ## Handshake<br/>
        /// From a server, send the same headers as any other API call:<br/>
        /// - `Authorization: Bearer &lt;your-api-key&gt;`, an API key with the `stt:write`<br/>
        ///   scope (or a Classic key).<br/>
        /// - `model: &lt;model&gt;`, optional: `transcribe-stream-2` (recommended) or<br/>
        ///   `transcribe-stream-1` (the default). A well-formed name that is not<br/>
        ///   exactly one of these runs on `transcribe-stream-1`;<br/>
        ///   `session_started.config.model` names the model that serves the session.<br/>
        /// A browser cannot send headers, and a long-lived `sk-fish-` key must never<br/>
        /// reach a client. Mint a short-lived single-use `ek-fish-` token on your<br/>
        /// backend with `POST /v1/auth/tokens`, pass it in the WebSocket subprotocol<br/>
        /// list (`["bearer", token]`), and name the model in the URL<br/>
        /// (`?model=transcribe-stream-2`) or as the subprotocol pair<br/>
        /// `"model", "&lt;name&gt;"`. Different models named in different places are<br/>
        /// refused with 400 (`conflicting_model`).<br/>
        /// A refused upgrade is a plain HTTP response with a JSON body<br/>
        /// `{"status", "message"}`; most refusals also name the reason in the<br/>
        /// `x-fish-error-code` header. Each open connection counts against your<br/>
        /// concurrency limit until it closes, and sessions are billed per second of<br/>
        /// session duration.<br/>
        /// ## Framing<br/>
        /// Every message in both directions is one MessagePack map in a **binary**<br/>
        /// frame, with a `type` field. Do not send text frames or JSON. Times are<br/>
        /// `*_ms` integers: milliseconds of session audio since the first audio byte.<br/>
        /// ## Client to server<br/>
        /// - `config`: the first message, within 10 seconds of connecting. Sets the<br/>
        ///   audio format (`pcm_s16le`, mono, at 8000, 12000, 16000, 22050, 24000,<br/>
        ///   32000, 44100 or 48000 Hz), the turn detection mode (`auto`, the default;<br/>
        ///   `vad`; or `manual`), the result options and the conversation context.<br/>
        ///   Wait for `session_started` before you send audio.<br/>
        /// - `audio`: raw PCM bytes in `data`, as MessagePack `bin`. For live audio,<br/>
        ///   20 to 40 ms per message.<br/>
        /// - `finalize`: commit the current turn now.<br/>
        /// - `configure`: change settings during the session; answered by<br/>
        ///   `configured`.<br/>
        /// - `context_add`: add conversation lines, such as what your agent said.<br/>
        /// - `agent_speaking`: in `auto` mode, tell the server when your agent's reply<br/>
        ///   is playing, so a short acknowledgement does not take the turn.<br/>
        /// - `keepalive`: keep an idle session open. A session closes after 30<br/>
        ///   seconds without any client message.<br/>
        /// - `audio_done`: no more audio. The server commits the open turn, sends<br/>
        ///   `session_done` and closes the connection with 1000.<br/>
        /// ## Server to client<br/>
        /// Every server message carries `seq`, which increases by one per message.<br/>
        /// - `session_started`: the effective configuration and the limits.<br/>
        /// - `speech_start`: a turn opened.<br/>
        /// - `user_turn_taken`: in `auto` mode, the user is taking their turn.<br/>
        /// - `draft`: with `results.drafts`, the whole turn so far, not final; each<br/>
        ///   draft replaces the previous one. Its `settled_text`, the beginning of<br/>
        ///   `text`, is updated when the server is confident.<br/>
        /// - `eager_end_of_turn`: with `turn_detection.eager`, the turn has probably<br/>
        ///   ended; `turn_resumed` cancels it.<br/>
        /// - `user_backchannel`: the user acknowledged without taking the turn while<br/>
        ///   your agent was speaking.<br/>
        /// - `committed`: the final transcript of the turn. Decide whether to answer<br/>
        ///   it by `user_turn`.<br/>
        /// - `vad` and `eot_prob`: optional voice-activity and end-of-turn scores.<br/>
        /// - `configured`: the reply to `configure`.<br/>
        /// - `progress`: watermarks, while the client sends nothing.<br/>
        /// - `error`: `error_type`, `code`, `message` and `recoverable`. Match on<br/>
        ///   `error_type`.<br/>
        /// - `session_done`: sent after `audio_done`, before the server closes the<br/>
        ///   connection with 1000.<br/>
        /// Ignore fields and message types you do not know: version 1 only ever adds<br/>
        /// them.
        /// </summary>
        /// <param name="model">
        /// Default Value: transcribe-stream-1
        /// </param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> GetAsrRealtimeWriteToAsync(

            global::System.Buffers.IBufferWriter<byte> destination,
            global::FishAudio.GetAsrRealtimeModel? model = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Realtime Speech to Text (WebSocket)<br/>
        /// Stream audio over a WebSocket and receive transcripts turn by turn, with<br/>
        /// turn detection, live drafts and conversation context. Connect to<br/>
        /// `wss://api.fish.audio/v1/asr/realtime`; this is a WebSocket upgrade, not a<br/>
        /// plain HTTP request. The full protocol, with every field, message, limit,<br/>
        /// error and close code, is on the<br/>
        /// [WebSocket Realtime Speech to Text](https://docs.fish.audio/api-reference/endpoint/websocket/asr-realtime)<br/>
        /// page. To transcribe a complete file, use `POST /v1/asr` instead.<br/>
        /// ## Handshake<br/>
        /// From a server, send the same headers as any other API call:<br/>
        /// - `Authorization: Bearer &lt;your-api-key&gt;`, an API key with the `stt:write`<br/>
        ///   scope (or a Classic key).<br/>
        /// - `model: &lt;model&gt;`, optional: `transcribe-stream-2` (recommended) or<br/>
        ///   `transcribe-stream-1` (the default). A well-formed name that is not<br/>
        ///   exactly one of these runs on `transcribe-stream-1`;<br/>
        ///   `session_started.config.model` names the model that serves the session.<br/>
        /// A browser cannot send headers, and a long-lived `sk-fish-` key must never<br/>
        /// reach a client. Mint a short-lived single-use `ek-fish-` token on your<br/>
        /// backend with `POST /v1/auth/tokens`, pass it in the WebSocket subprotocol<br/>
        /// list (`["bearer", token]`), and name the model in the URL<br/>
        /// (`?model=transcribe-stream-2`) or as the subprotocol pair<br/>
        /// `"model", "&lt;name&gt;"`. Different models named in different places are<br/>
        /// refused with 400 (`conflicting_model`).<br/>
        /// A refused upgrade is a plain HTTP response with a JSON body<br/>
        /// `{"status", "message"}`; most refusals also name the reason in the<br/>
        /// `x-fish-error-code` header. Each open connection counts against your<br/>
        /// concurrency limit until it closes, and sessions are billed per second of<br/>
        /// session duration.<br/>
        /// ## Framing<br/>
        /// Every message in both directions is one MessagePack map in a **binary**<br/>
        /// frame, with a `type` field. Do not send text frames or JSON. Times are<br/>
        /// `*_ms` integers: milliseconds of session audio since the first audio byte.<br/>
        /// ## Client to server<br/>
        /// - `config`: the first message, within 10 seconds of connecting. Sets the<br/>
        ///   audio format (`pcm_s16le`, mono, at 8000, 12000, 16000, 22050, 24000,<br/>
        ///   32000, 44100 or 48000 Hz), the turn detection mode (`auto`, the default;<br/>
        ///   `vad`; or `manual`), the result options and the conversation context.<br/>
        ///   Wait for `session_started` before you send audio.<br/>
        /// - `audio`: raw PCM bytes in `data`, as MessagePack `bin`. For live audio,<br/>
        ///   20 to 40 ms per message.<br/>
        /// - `finalize`: commit the current turn now.<br/>
        /// - `configure`: change settings during the session; answered by<br/>
        ///   `configured`.<br/>
        /// - `context_add`: add conversation lines, such as what your agent said.<br/>
        /// - `agent_speaking`: in `auto` mode, tell the server when your agent's reply<br/>
        ///   is playing, so a short acknowledgement does not take the turn.<br/>
        /// - `keepalive`: keep an idle session open. A session closes after 30<br/>
        ///   seconds without any client message.<br/>
        /// - `audio_done`: no more audio. The server commits the open turn, sends<br/>
        ///   `session_done` and closes the connection with 1000.<br/>
        /// ## Server to client<br/>
        /// Every server message carries `seq`, which increases by one per message.<br/>
        /// - `session_started`: the effective configuration and the limits.<br/>
        /// - `speech_start`: a turn opened.<br/>
        /// - `user_turn_taken`: in `auto` mode, the user is taking their turn.<br/>
        /// - `draft`: with `results.drafts`, the whole turn so far, not final; each<br/>
        ///   draft replaces the previous one. Its `settled_text`, the beginning of<br/>
        ///   `text`, is updated when the server is confident.<br/>
        /// - `eager_end_of_turn`: with `turn_detection.eager`, the turn has probably<br/>
        ///   ended; `turn_resumed` cancels it.<br/>
        /// - `user_backchannel`: the user acknowledged without taking the turn while<br/>
        ///   your agent was speaking.<br/>
        /// - `committed`: the final transcript of the turn. Decide whether to answer<br/>
        ///   it by `user_turn`.<br/>
        /// - `vad` and `eot_prob`: optional voice-activity and end-of-turn scores.<br/>
        /// - `configured`: the reply to `configure`.<br/>
        /// - `progress`: watermarks, while the client sends nothing.<br/>
        /// - `error`: `error_type`, `code`, `message` and `recoverable`. Match on<br/>
        ///   `error_type`.<br/>
        /// - `session_done`: sent after `audio_done`, before the server closes the<br/>
        ///   connection with 1000.<br/>
        /// Ignore fields and message types you do not know: version 1 only ever adds<br/>
        /// them.
        /// </summary>
        /// <param name="model">
        /// Default Value: transcribe-stream-1
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// import asyncio<br/>
        /// import wave<br/>
        /// import msgpack<br/>
        /// import websockets<br/>
        /// CHUNK_MS = 40  # ms of audio per message; 20-40 ms suits live audio<br/>
        /// async def send_audio(socket, wav, rate) -&gt; None:<br/>
        ///     # Send the audio in real time, as a microphone would, then audio_done.<br/>
        ///     loop = asyncio.get_running_loop()<br/>
        ///     start, sent_ms = loop.time(), 0<br/>
        ///     while chunk := wav.readframes(rate * CHUNK_MS // 1000):<br/>
        ///         await socket.send(msgpack.packb({"type": "audio", "data": chunk}))<br/>
        ///         sent_ms += CHUNK_MS<br/>
        ///         await asyncio.sleep(max(0.0, start + sent_ms / 1000 - loop.time()))<br/>
        ///     await socket.send(msgpack.packb({"type": "audio_done"}))<br/>
        /// async def main() -&gt; None:<br/>
        ///     # A 16-bit PCM mono WAV file at 8000, 12000, 16000, 22050, 24000, 32000,<br/>
        ///     # 44100 or 48000 Hz: any other sample rate is refused.<br/>
        ///     wav = wave.open("speech.wav", "rb")<br/>
        ///     rate = wav.getframerate()<br/>
        ///     async with websockets.connect(<br/>
        ///         "wss://api.fish.audio/v1/asr/realtime",<br/>
        ///         additional_headers={<br/>
        ///             "Authorization": "Bearer &lt;token&gt;",<br/>
        ///             "model": "transcribe-stream-2",<br/>
        ///         },<br/>
        ///     ) as socket:<br/>
        ///         await socket.send(<br/>
        ///             msgpack.packb(<br/>
        ///                 {<br/>
        ///                     "type": "config",<br/>
        ///                     "audio": {"format": "pcm_s16le", "sample_rate": rate, "channels": 1},<br/>
        ///                     "turn_detection": {"mode": "auto"},<br/>
        ///                 }<br/>
        ///             )<br/>
        ///         )<br/>
        ///         sender = None<br/>
        ///         try:<br/>
        ///             async for frame in socket:<br/>
        ///                 message = msgpack.unpackb(frame)<br/>
        ///                 if message["type"] == "session_started":<br/>
        ///                     # Send audio once the session has started.<br/>
        ///                     sender = asyncio.create_task(send_audio(socket, wav, rate))<br/>
        ///                 elif message["type"] == "committed" and message.get("user_turn", True):<br/>
        ///                     print(message["text"])<br/>
        ///                 elif message["type"] == "error":<br/>
        ///                     print(f"{message['error_type']}: {message['message']}")<br/>
        ///                 # Ignore message types you do not know.<br/>
        ///         finally:<br/>
        ///             if sender:<br/>
        ///                 sender.cancel()<br/>
        /// asyncio.run(main())
        /// </remarks>
        global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<byte[]>> GetAsrRealtimeAsResponseAsync(
            global::FishAudio.GetAsrRealtimeModel? model = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}