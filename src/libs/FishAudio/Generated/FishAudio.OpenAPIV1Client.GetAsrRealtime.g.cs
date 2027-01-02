
#nullable enable

namespace FishAudio
{
    public partial class OpenAPIV1Client
    {


        private static readonly global::FishAudio.EndPointSecurityRequirement s_GetAsrRealtimeSecurityRequirement0 =
            new global::FishAudio.EndPointSecurityRequirement
            {
                Authorizations = new global::FishAudio.EndPointAuthorizationRequirement[]
                {                    new global::FishAudio.EndPointAuthorizationRequirement
                    {
                        Type = "Http",
                        SchemeId = "HttpBearer",
                        Location = "Header",
                        Name = "Bearer",
                        FriendlyName = "Bearer",
                    },
                },
            };
        private static readonly global::FishAudio.EndPointSecurityRequirement[] s_GetAsrRealtimeSecurityRequirements =
            new global::FishAudio.EndPointSecurityRequirement[]
            {                s_GetAsrRealtimeSecurityRequirement0,
            };
        partial void PrepareGetAsrRealtimeArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref global::FishAudio.GetAsrRealtimeModel? model);
        partial void PrepareGetAsrRealtimeRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            global::FishAudio.GetAsrRealtimeModel? model);
        partial void ProcessGetAsrRealtimeResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessGetAsrRealtimeResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref byte[] content);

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
        public async global::System.Threading.Tasks.Task<byte[]> GetAsrRealtimeAsync(
            global::FishAudio.GetAsrRealtimeModel? model = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await GetAsrRealtimeAsResponseAsync(
                model: model,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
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
        public async global::System.Threading.Tasks.Task<global::System.IO.Stream> GetAsrRealtimeAsStreamAsync(
            global::FishAudio.GetAsrRealtimeModel? model = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            PrepareArguments(
                client: HttpClient);
            PrepareGetAsrRealtimeArguments(
                httpClient: HttpClient,
                model: ref model);


            var __authorizations = global::FishAudio.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_GetAsrRealtimeSecurityRequirements,
                operationName: "GetAsrRealtimeAsync");

            using var __timeoutCancellationTokenSource = global::FishAudio.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::FishAudio.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::FishAudio.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::FishAudio.PathBuilder(
                                path: "/v1/asr/realtime",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::FishAudio.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Get,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

            foreach (var __authorization in __authorizations)
            {
                if (__authorization.Type == "Http" ||
                    __authorization.Type == "OAuth2" ||
                    __authorization.Type == "OpenIdConnect")
                {
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }
                else if (__authorization.Type == "ApiKey" &&
                         __authorization.Location == "Header")
                {
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                }
            }

            if (model != default)
            {
                __httpRequest.Headers.TryAddWithoutValidation("model", model?.ToValueString() ?? string.Empty);
            }

                global::FishAudio.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareGetAsrRealtimeRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    model: model);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::FishAudio.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "getAsrRealtime",
                                methodName: "GetAsrRealtimeAsync",
                                pathTemplate: "\"/v1/asr/realtime\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::FishAudio.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseHeadersRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::FishAudio.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::FishAudio.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "getAsrRealtime",
                                methodName: "GetAsrRealtimeAsync",
                                pathTemplate: "\"/v1/asr/realtime\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::FishAudio.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::FishAudio.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::FishAudio.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::FishAudio.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::FishAudio.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "getAsrRealtime",
                                methodName: "GetAsrRealtimeAsync",
                                pathTemplate: "\"/v1/asr/realtime\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::FishAudio.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                try
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessGetAsrRealtimeResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::FishAudio.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "getAsrRealtime",
                                methodName: "GetAsrRealtimeAsync",
                                pathTemplate: "\"/v1/asr/realtime\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::FishAudio.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "getAsrRealtime",
                                methodName: "GetAsrRealtimeAsync",
                                pathTemplate: "\"/v1/asr/realtime\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // Not a valid WebSocket upgrade request; different models named in the `model` header, `?model=` and the subprotocol list (`conflicting_model`); a `?model=` or subprotocol model that is repeated, missing, malformed or looks like a credential (`invalid_model_parameter`); or anything other than an `ek-fish-` token in `?token=`, or an `sk-fish-` key in the subprotocol list (`long_lived_key_in_query_forbidden`). Send a long-lived key only in the `Authorization` header, from a server.
                            if ((int)__response.StatusCode == 400)
                            {
                                string? __content_400 = null;
                                global::System.Exception? __exception_400 = null;
                                global::FishAudio.GetAsrRealtimeResponse? __value_400 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_400, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_400, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_400 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.GetAsrRealtimeResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_400 is { Length: > 0 } ? __content_400 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_400,
                                    responseBody: __content_400,
                                    responseObject: __value_400,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // The API key or token is missing or invalid, or the `Authorization` header does not start with `Bearer `. For an `ek-fish-` token: `invalid_ephemeral_token`, `ephemeral_token_expired` or `ephemeral_token_already_used`.
                            if ((int)__response.StatusCode == 401)
                            {
                                string? __content_401 = null;
                                global::System.Exception? __exception_401 = null;
                                global::FishAudio.GetAsrRealtimeResponse? __value_401 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_401, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_401, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_401 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.GetAsrRealtimeResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_401 is { Length: > 0 } ? __content_401 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_401,
                                    responseBody: __content_401,
                                    responseObject: __value_401,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Insufficient API credit (`insufficient_balance`), or the API key reached its USD spend limit (`api_key_spend_limit_exceeded`).
                            if ((int)__response.StatusCode == 402)
                            {
                                string? __content_402 = null;
                                global::System.Exception? __exception_402 = null;
                                global::FishAudio.GetAsrRealtimeResponse? __value_402 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_402 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_402 = __content_402 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_402, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_402 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_402 = __content_402 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_402, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_402 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.GetAsrRealtimeResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_402 is { Length: > 0 } ? __content_402 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_402,
                                    responseBody: __content_402,
                                    responseObject: __value_402,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // The API key lacks the `stt:write` scope (`insufficient_scope`), or the request's `Origin` is not in the token's `allowed_origins` (`origin_not_allowed`).
                            if ((int)__response.StatusCode == 403)
                            {
                                string? __content_403 = null;
                                global::System.Exception? __exception_403 = null;
                                global::FishAudio.GetAsrRealtimeResponse? __value_403 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_403, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_403, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.GetAsrRealtimeResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_403 is { Length: > 0 } ? __content_403 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_403,
                                    responseBody: __content_403,
                                    responseObject: __value_403,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Your team is at its concurrency limit, or the service is at capacity. Retry with backoff, and honor `Retry-After` when present.
                            if ((int)__response.StatusCode == 429)
                            {
                                string? __content_429 = null;
                                global::System.Exception? __exception_429 = null;
                                global::FishAudio.GetAsrRealtimeResponse? __value_429 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_429, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_429, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_429 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.GetAsrRealtimeResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_429 is { Length: > 0 } ? __content_429 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_429,
                                    responseBody: __content_429,
                                    responseObject: __value_429,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // The service could not be reached (`upstream_connect_failed`). Retry with backoff.
                            if ((int)__response.StatusCode == 502)
                            {
                                string? __content_502 = null;
                                global::System.Exception? __exception_502 = null;
                                global::FishAudio.GetAsrRealtimeResponse? __value_502 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_502 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_502 = __content_502 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_502, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_502 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_502 = __content_502 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_502, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_502 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.GetAsrRealtimeResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_502 is { Length: > 0 } ? __content_502 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_502,
                                    responseBody: __content_502,
                                    responseObject: __value_502,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // The service is restarting or temporarily unavailable, or token authentication is temporarily unavailable (`ephemeral_auth_unavailable`). Retry with backoff.
                            if ((int)__response.StatusCode == 503)
                            {
                                string? __content_503 = null;
                                global::System.Exception? __exception_503 = null;
                                global::FishAudio.GetAsrRealtimeResponse? __value_503 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_503 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_503 = __content_503 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_503, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_503 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_503 = __content_503 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_503, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_503 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.GetAsrRealtimeResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_503 is { Length: > 0 } ? __content_503 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_503,
                                    responseBody: __content_503,
                                    responseObject: __value_503,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // The service did not answer in time (`upstream_timeout`). Retry with backoff.
                            if ((int)__response.StatusCode == 504)
                            {
                                string? __content_504 = null;
                                global::System.Exception? __exception_504 = null;
                                global::FishAudio.GetAsrRealtimeResponse? __value_504 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_504 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_504 = __content_504 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_504, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_504 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_504 = __content_504 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_504, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_504 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.GetAsrRealtimeResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_504 is { Length: > 0 } ? __content_504 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_504,
                                    responseBody: __content_504,
                                    responseObject: __value_504,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            try
                            {
                                __response.EnsureSuccessStatusCode();

                                var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                return new global::FishAudio.ResponseStream(__response, __content);
                            }
                            catch (global::System.OperationCanceledException)
                            {
                                throw;
                            }
                            catch (global::System.Exception __ex)
                            {
                                string? __content = null;
                                try
                                {
                                    __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);
                                }
                                catch (global::System.Exception)
                                {
                                }

                                throw global::FishAudio.ApiException.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __ex,
                                    responseBody: __content,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                }
                catch
                {
                    __response.Dispose();
                    throw;
                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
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
        public async global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::System.IO.Stream>> GetAsrRealtimeAsStreamAsResponseAsync(
            global::FishAudio.GetAsrRealtimeModel? model = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            PrepareArguments(
                client: HttpClient);
            PrepareGetAsrRealtimeArguments(
                httpClient: HttpClient,
                model: ref model);


            var __authorizations = global::FishAudio.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_GetAsrRealtimeSecurityRequirements,
                operationName: "GetAsrRealtimeAsync");

            using var __timeoutCancellationTokenSource = global::FishAudio.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::FishAudio.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::FishAudio.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::FishAudio.PathBuilder(
                                path: "/v1/asr/realtime",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::FishAudio.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Get,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

            foreach (var __authorization in __authorizations)
            {
                if (__authorization.Type == "Http" ||
                    __authorization.Type == "OAuth2" ||
                    __authorization.Type == "OpenIdConnect")
                {
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }
                else if (__authorization.Type == "ApiKey" &&
                         __authorization.Location == "Header")
                {
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                }
            }

            if (model != default)
            {
                __httpRequest.Headers.TryAddWithoutValidation("model", model?.ToValueString() ?? string.Empty);
            }

                global::FishAudio.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareGetAsrRealtimeRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    model: model);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::FishAudio.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "getAsrRealtime",
                                methodName: "GetAsrRealtimeAsync",
                                pathTemplate: "\"/v1/asr/realtime\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::FishAudio.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseHeadersRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::FishAudio.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::FishAudio.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "getAsrRealtime",
                                methodName: "GetAsrRealtimeAsync",
                                pathTemplate: "\"/v1/asr/realtime\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::FishAudio.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::FishAudio.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::FishAudio.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::FishAudio.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::FishAudio.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "getAsrRealtime",
                                methodName: "GetAsrRealtimeAsync",
                                pathTemplate: "\"/v1/asr/realtime\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::FishAudio.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                try
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessGetAsrRealtimeResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::FishAudio.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "getAsrRealtime",
                                methodName: "GetAsrRealtimeAsync",
                                pathTemplate: "\"/v1/asr/realtime\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::FishAudio.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "getAsrRealtime",
                                methodName: "GetAsrRealtimeAsync",
                                pathTemplate: "\"/v1/asr/realtime\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // Not a valid WebSocket upgrade request; different models named in the `model` header, `?model=` and the subprotocol list (`conflicting_model`); a `?model=` or subprotocol model that is repeated, missing, malformed or looks like a credential (`invalid_model_parameter`); or anything other than an `ek-fish-` token in `?token=`, or an `sk-fish-` key in the subprotocol list (`long_lived_key_in_query_forbidden`). Send a long-lived key only in the `Authorization` header, from a server.
                            if ((int)__response.StatusCode == 400)
                            {
                                string? __content_400 = null;
                                global::System.Exception? __exception_400 = null;
                                global::FishAudio.GetAsrRealtimeResponse? __value_400 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_400, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_400, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_400 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.GetAsrRealtimeResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_400 is { Length: > 0 } ? __content_400 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_400,
                                    responseBody: __content_400,
                                    responseObject: __value_400,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // The API key or token is missing or invalid, or the `Authorization` header does not start with `Bearer `. For an `ek-fish-` token: `invalid_ephemeral_token`, `ephemeral_token_expired` or `ephemeral_token_already_used`.
                            if ((int)__response.StatusCode == 401)
                            {
                                string? __content_401 = null;
                                global::System.Exception? __exception_401 = null;
                                global::FishAudio.GetAsrRealtimeResponse? __value_401 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_401, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_401, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_401 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.GetAsrRealtimeResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_401 is { Length: > 0 } ? __content_401 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_401,
                                    responseBody: __content_401,
                                    responseObject: __value_401,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Insufficient API credit (`insufficient_balance`), or the API key reached its USD spend limit (`api_key_spend_limit_exceeded`).
                            if ((int)__response.StatusCode == 402)
                            {
                                string? __content_402 = null;
                                global::System.Exception? __exception_402 = null;
                                global::FishAudio.GetAsrRealtimeResponse? __value_402 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_402 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_402 = __content_402 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_402, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_402 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_402 = __content_402 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_402, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_402 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.GetAsrRealtimeResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_402 is { Length: > 0 } ? __content_402 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_402,
                                    responseBody: __content_402,
                                    responseObject: __value_402,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // The API key lacks the `stt:write` scope (`insufficient_scope`), or the request's `Origin` is not in the token's `allowed_origins` (`origin_not_allowed`).
                            if ((int)__response.StatusCode == 403)
                            {
                                string? __content_403 = null;
                                global::System.Exception? __exception_403 = null;
                                global::FishAudio.GetAsrRealtimeResponse? __value_403 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_403, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_403, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.GetAsrRealtimeResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_403 is { Length: > 0 } ? __content_403 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_403,
                                    responseBody: __content_403,
                                    responseObject: __value_403,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Your team is at its concurrency limit, or the service is at capacity. Retry with backoff, and honor `Retry-After` when present.
                            if ((int)__response.StatusCode == 429)
                            {
                                string? __content_429 = null;
                                global::System.Exception? __exception_429 = null;
                                global::FishAudio.GetAsrRealtimeResponse? __value_429 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_429, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_429, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_429 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.GetAsrRealtimeResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_429 is { Length: > 0 } ? __content_429 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_429,
                                    responseBody: __content_429,
                                    responseObject: __value_429,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // The service could not be reached (`upstream_connect_failed`). Retry with backoff.
                            if ((int)__response.StatusCode == 502)
                            {
                                string? __content_502 = null;
                                global::System.Exception? __exception_502 = null;
                                global::FishAudio.GetAsrRealtimeResponse? __value_502 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_502 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_502 = __content_502 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_502, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_502 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_502 = __content_502 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_502, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_502 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.GetAsrRealtimeResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_502 is { Length: > 0 } ? __content_502 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_502,
                                    responseBody: __content_502,
                                    responseObject: __value_502,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // The service is restarting or temporarily unavailable, or token authentication is temporarily unavailable (`ephemeral_auth_unavailable`). Retry with backoff.
                            if ((int)__response.StatusCode == 503)
                            {
                                string? __content_503 = null;
                                global::System.Exception? __exception_503 = null;
                                global::FishAudio.GetAsrRealtimeResponse? __value_503 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_503 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_503 = __content_503 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_503, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_503 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_503 = __content_503 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_503, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_503 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.GetAsrRealtimeResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_503 is { Length: > 0 } ? __content_503 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_503,
                                    responseBody: __content_503,
                                    responseObject: __value_503,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // The service did not answer in time (`upstream_timeout`). Retry with backoff.
                            if ((int)__response.StatusCode == 504)
                            {
                                string? __content_504 = null;
                                global::System.Exception? __exception_504 = null;
                                global::FishAudio.GetAsrRealtimeResponse? __value_504 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_504 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_504 = __content_504 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_504, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_504 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_504 = __content_504 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_504, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_504 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.GetAsrRealtimeResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_504 is { Length: > 0 } ? __content_504 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_504,
                                    responseBody: __content_504,
                                    responseObject: __value_504,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            try
                            {
                                __response.EnsureSuccessStatusCode();

                                var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                return new global::FishAudio.AutoSDKHttpResponse<global::System.IO.Stream>(
                                    statusCode: __response.StatusCode,
                                    headers: global::FishAudio.AutoSDKHttpResponse.CreateHeaders(__response),
                                    requestUri: __response.RequestMessage?.RequestUri,
                                    body: new global::FishAudio.ResponseStream(__response, __content));
                            }
                            catch (global::System.OperationCanceledException)
                            {
                                throw;
                            }
                            catch (global::System.Exception __ex)
                            {
                                string? __content = null;
                                try
                                {
                                    __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);
                                }
                                catch (global::System.Exception)
                                {
                                }

                                throw global::FishAudio.ApiException.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __ex,
                                    responseBody: __content,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                }
                catch
                {
                    __response.Dispose();
                    throw;
                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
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
        public async global::System.Threading.Tasks.Task<long> GetAsrRealtimeWriteToAsync(

            global::System.Buffers.IBufferWriter<byte> destination,
            global::FishAudio.GetAsrRealtimeModel? model = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            destination = destination ?? throw new global::System.ArgumentNullException(nameof(destination));

            using var __stream = await GetAsrRealtimeAsStreamAsync(
                model: model,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            long __written = 0;
            while (true)
            {
                var __memory = destination.GetMemory(8192);
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP3_0_OR_GREATER
                var __read = await __stream.ReadAsync(__memory, cancellationToken).ConfigureAwait(false);
#else
                var __rented = global::System.Buffers.ArrayPool<byte>.Shared.Rent(__memory.Length);
                int __read;
                try
                {
                    __read = await __stream.ReadAsync(__rented, 0, __memory.Length, cancellationToken).ConfigureAwait(false);
                    if (__read > 0)
                    {
                        new global::System.ReadOnlySpan<byte>(__rented, 0, __read).CopyTo(__memory.Span);
                    }
                }
                finally
                {
                    global::System.Buffers.ArrayPool<byte>.Shared.Return(__rented);
                }
#endif
                if (__read == 0)
                {
                    break;
                }

                destination.Advance(__read);
                __written += __read;
            }

            return __written;
        }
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
        public async global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<byte[]>> GetAsrRealtimeAsResponseAsync(
            global::FishAudio.GetAsrRealtimeModel? model = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            PrepareArguments(
                client: HttpClient);
            PrepareGetAsrRealtimeArguments(
                httpClient: HttpClient,
                model: ref model);


            var __authorizations = global::FishAudio.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_GetAsrRealtimeSecurityRequirements,
                operationName: "GetAsrRealtimeAsync");

            using var __timeoutCancellationTokenSource = global::FishAudio.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::FishAudio.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::FishAudio.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::FishAudio.PathBuilder(
                                path: "/v1/asr/realtime",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::FishAudio.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Get,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

            foreach (var __authorization in __authorizations)
            {
                if (__authorization.Type == "Http" ||
                    __authorization.Type == "OAuth2" ||
                    __authorization.Type == "OpenIdConnect")
                {
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }
                else if (__authorization.Type == "ApiKey" &&
                         __authorization.Location == "Header")
                {
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                }
            }

            if (model != default)
            {
                __httpRequest.Headers.TryAddWithoutValidation("model", model?.ToValueString() ?? string.Empty);
            }

                global::FishAudio.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareGetAsrRealtimeRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    model: model);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::FishAudio.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "getAsrRealtime",
                                methodName: "GetAsrRealtimeAsync",
                                pathTemplate: "\"/v1/asr/realtime\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::FishAudio.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::FishAudio.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::FishAudio.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "getAsrRealtime",
                                methodName: "GetAsrRealtimeAsync",
                                pathTemplate: "\"/v1/asr/realtime\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::FishAudio.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::FishAudio.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::FishAudio.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::FishAudio.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::FishAudio.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "getAsrRealtime",
                                methodName: "GetAsrRealtimeAsync",
                                pathTemplate: "\"/v1/asr/realtime\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::FishAudio.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessGetAsrRealtimeResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::FishAudio.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "getAsrRealtime",
                                methodName: "GetAsrRealtimeAsync",
                                pathTemplate: "\"/v1/asr/realtime\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::FishAudio.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "getAsrRealtime",
                                methodName: "GetAsrRealtimeAsync",
                                pathTemplate: "\"/v1/asr/realtime\"",
                                httpMethod: "GET",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // Not a valid WebSocket upgrade request; different models named in the `model` header, `?model=` and the subprotocol list (`conflicting_model`); a `?model=` or subprotocol model that is repeated, missing, malformed or looks like a credential (`invalid_model_parameter`); or anything other than an `ek-fish-` token in `?token=`, or an `sk-fish-` key in the subprotocol list (`long_lived_key_in_query_forbidden`). Send a long-lived key only in the `Authorization` header, from a server.
                            if ((int)__response.StatusCode == 400)
                            {
                                string? __content_400 = null;
                                global::System.Exception? __exception_400 = null;
                                global::FishAudio.GetAsrRealtimeResponse? __value_400 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_400, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_400, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_400 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.GetAsrRealtimeResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_400 is { Length: > 0 } ? __content_400 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_400,
                                    responseBody: __content_400,
                                    responseObject: __value_400,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // The API key or token is missing or invalid, or the `Authorization` header does not start with `Bearer `. For an `ek-fish-` token: `invalid_ephemeral_token`, `ephemeral_token_expired` or `ephemeral_token_already_used`.
                            if ((int)__response.StatusCode == 401)
                            {
                                string? __content_401 = null;
                                global::System.Exception? __exception_401 = null;
                                global::FishAudio.GetAsrRealtimeResponse? __value_401 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_401, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_401, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_401 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.GetAsrRealtimeResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_401 is { Length: > 0 } ? __content_401 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_401,
                                    responseBody: __content_401,
                                    responseObject: __value_401,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Insufficient API credit (`insufficient_balance`), or the API key reached its USD spend limit (`api_key_spend_limit_exceeded`).
                            if ((int)__response.StatusCode == 402)
                            {
                                string? __content_402 = null;
                                global::System.Exception? __exception_402 = null;
                                global::FishAudio.GetAsrRealtimeResponse? __value_402 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_402 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_402 = __content_402 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_402, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_402 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_402 = __content_402 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_402, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_402 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.GetAsrRealtimeResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_402 is { Length: > 0 } ? __content_402 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_402,
                                    responseBody: __content_402,
                                    responseObject: __value_402,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // The API key lacks the `stt:write` scope (`insufficient_scope`), or the request's `Origin` is not in the token's `allowed_origins` (`origin_not_allowed`).
                            if ((int)__response.StatusCode == 403)
                            {
                                string? __content_403 = null;
                                global::System.Exception? __exception_403 = null;
                                global::FishAudio.GetAsrRealtimeResponse? __value_403 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_403, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_403, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.GetAsrRealtimeResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_403 is { Length: > 0 } ? __content_403 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_403,
                                    responseBody: __content_403,
                                    responseObject: __value_403,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Your team is at its concurrency limit, or the service is at capacity. Retry with backoff, and honor `Retry-After` when present.
                            if ((int)__response.StatusCode == 429)
                            {
                                string? __content_429 = null;
                                global::System.Exception? __exception_429 = null;
                                global::FishAudio.GetAsrRealtimeResponse? __value_429 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_429, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_429, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_429 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.GetAsrRealtimeResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_429 is { Length: > 0 } ? __content_429 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_429,
                                    responseBody: __content_429,
                                    responseObject: __value_429,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // The service could not be reached (`upstream_connect_failed`). Retry with backoff.
                            if ((int)__response.StatusCode == 502)
                            {
                                string? __content_502 = null;
                                global::System.Exception? __exception_502 = null;
                                global::FishAudio.GetAsrRealtimeResponse? __value_502 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_502 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_502 = __content_502 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_502, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_502 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_502 = __content_502 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_502, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_502 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.GetAsrRealtimeResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_502 is { Length: > 0 } ? __content_502 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_502,
                                    responseBody: __content_502,
                                    responseObject: __value_502,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // The service is restarting or temporarily unavailable, or token authentication is temporarily unavailable (`ephemeral_auth_unavailable`). Retry with backoff.
                            if ((int)__response.StatusCode == 503)
                            {
                                string? __content_503 = null;
                                global::System.Exception? __exception_503 = null;
                                global::FishAudio.GetAsrRealtimeResponse? __value_503 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_503 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_503 = __content_503 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_503, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_503 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_503 = __content_503 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_503, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_503 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.GetAsrRealtimeResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_503 is { Length: > 0 } ? __content_503 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_503,
                                    responseBody: __content_503,
                                    responseObject: __value_503,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // The service did not answer in time (`upstream_timeout`). Retry with backoff.
                            if ((int)__response.StatusCode == 504)
                            {
                                string? __content_504 = null;
                                global::System.Exception? __exception_504 = null;
                                global::FishAudio.GetAsrRealtimeResponse? __value_504 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_504 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_504 = __content_504 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_504, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_504 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_504 = __content_504 is not { Length: > 0 } ? null : global::FishAudio.GetAsrRealtimeResponse.FromJson(__content_504, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_504 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.GetAsrRealtimeResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_504 is { Length: > 0 } ? __content_504 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_504,
                                    responseBody: __content_504,
                                    responseObject: __value_504,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsByteArrayAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessGetAsrRealtimeResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    return new global::FishAudio.AutoSDKHttpResponse<byte[]>(
                                        statusCode: __response.StatusCode,
                                        headers: global::FishAudio.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __content);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::FishAudio.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: null,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    var __content = await __response.Content.ReadAsByteArrayAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    return new global::FishAudio.AutoSDKHttpResponse<byte[]>(
                                        statusCode: __response.StatusCode,
                                        headers: global::FishAudio.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __content);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::FishAudio.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
    }
}