
#nullable enable

namespace FishAudio
{
    public partial class OpenAPIV1Client
    {


        private static readonly global::FishAudio.EndPointSecurityRequirement s_CreateAsrSecurityRequirement0 =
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
        private static readonly global::FishAudio.EndPointSecurityRequirement[] s_CreateAsrSecurityRequirements =
            new global::FishAudio.EndPointSecurityRequirement[]
            {                s_CreateAsrSecurityRequirement0,
            };
        partial void PrepareCreateAsrArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref global::FishAudio.CreateAsrModel? model,
            global::FishAudio.CreateAsrRequest request);
        partial void PrepareCreateAsrRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            global::FishAudio.CreateAsrModel? model,
            global::FishAudio.CreateAsrRequest request);
        partial void ProcessCreateAsrResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessCreateAsrResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// Speech to Text<br/>
        /// Transcribe one audio file. Send the audio as `multipart/form-data` (a file<br/>
        /// upload) or `application/msgpack`, with the same field names in both;<br/>
        /// multipart values are text, MessagePack values are typed. The request is<br/>
        /// synchronous: the response arrives when the whole file has been transcribed.<br/>
        /// ## Select a model<br/>
        /// Choose the model with the `model` HTTP header, written exactly, in<br/>
        /// lowercase. A `model` field in the body is ignored.<br/>
        /// - `transcribe-2-pro`: default and recommended. Recordings up to 60 minutes,<br/>
        ///   with speaker markers, speaker turns and emotion and vocal-event cues.<br/>
        ///   Adds `text_format`, `verbatim` and `keyterms`, and passes your `language`<br/>
        ///   hint to the model.<br/>
        /// - `transcribe-1-pro`: the previous Pro model. Recordings up to 60 minutes,<br/>
        ///   with speaker markers, speaker turns and cues.<br/>
        /// - `transcribe-1`: retired on December 31, 2026.<br/>
        /// If the header is missing, set to `transcribe-1`, or not an exact match (for<br/>
        /// example `Transcribe-1-Pro` or `transcribe-2`), the request is served and<br/>
        /// billed as `transcribe-2-pro`, without an error. `text_format`, `verbatim`<br/>
        /// and `keyterms` apply only to `transcribe-2-pro`; `transcribe-1-pro` ignores<br/>
        /// them.<br/>
        /// ## Validation<br/>
        /// `tag_audio_events`, `diarize`, the speaker counts, `text_format`,<br/>
        /// `verbatim` and `keyterms` are validated strictly. In multipart forms, send<br/>
        /// each of them at most once, except `keyterms`, which is sent once per term.<br/>
        /// Any other value, a repeated field or a conflicting combination returns 400<br/>
        /// `invalid_parameter`.<br/>
        /// ## Limits<br/>
        /// Up to 60 minutes of audio per request with either Pro model (longer audio<br/>
        /// returns 400 `audio_too_long`). For long recordings, send compressed audio<br/>
        /// such as MP3, Opus or AAC; a request that is too large returns 413.<br/>
        /// Processing time grows with the length of the recording and can take<br/>
        /// several minutes, so set a generous client timeout. Send a whole<br/>
        /// conversation as one request: speaker labels are consistent only within one<br/>
        /// response. Each request holds one of your account's concurrent request<br/>
        /// slots until it is answered. Requests that return an error are not billed.<br/>
        /// See [Speech to Text](https://docs.fish.audio/api-reference/endpoint/openapi-v1/speech-to-text)<br/>
        /// for the full reference.
        /// </summary>
        /// <param name="model">
        /// Default Value: transcribe-2-pro
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/asr \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'model: transcribe-2-pro' \<br/>
        ///   --form 'audio=@interview.mp3' \<br/>
        ///   --form 'ignore_timestamps=false' \<br/>
        ///   --form 'num_speakers=2'
        /// </remarks>
        public async global::System.Threading.Tasks.Task<global::FishAudio.ASRResponseEntity> CreateAsrAsync(

            global::FishAudio.CreateAsrRequest request,
            global::FishAudio.CreateAsrModel? model = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await CreateAsrAsResponseAsync(

                request: request,
                model: model,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// Speech to Text<br/>
        /// Transcribe one audio file. Send the audio as `multipart/form-data` (a file<br/>
        /// upload) or `application/msgpack`, with the same field names in both;<br/>
        /// multipart values are text, MessagePack values are typed. The request is<br/>
        /// synchronous: the response arrives when the whole file has been transcribed.<br/>
        /// ## Select a model<br/>
        /// Choose the model with the `model` HTTP header, written exactly, in<br/>
        /// lowercase. A `model` field in the body is ignored.<br/>
        /// - `transcribe-2-pro`: default and recommended. Recordings up to 60 minutes,<br/>
        ///   with speaker markers, speaker turns and emotion and vocal-event cues.<br/>
        ///   Adds `text_format`, `verbatim` and `keyterms`, and passes your `language`<br/>
        ///   hint to the model.<br/>
        /// - `transcribe-1-pro`: the previous Pro model. Recordings up to 60 minutes,<br/>
        ///   with speaker markers, speaker turns and cues.<br/>
        /// - `transcribe-1`: retired on December 31, 2026.<br/>
        /// If the header is missing, set to `transcribe-1`, or not an exact match (for<br/>
        /// example `Transcribe-1-Pro` or `transcribe-2`), the request is served and<br/>
        /// billed as `transcribe-2-pro`, without an error. `text_format`, `verbatim`<br/>
        /// and `keyterms` apply only to `transcribe-2-pro`; `transcribe-1-pro` ignores<br/>
        /// them.<br/>
        /// ## Validation<br/>
        /// `tag_audio_events`, `diarize`, the speaker counts, `text_format`,<br/>
        /// `verbatim` and `keyterms` are validated strictly. In multipart forms, send<br/>
        /// each of them at most once, except `keyterms`, which is sent once per term.<br/>
        /// Any other value, a repeated field or a conflicting combination returns 400<br/>
        /// `invalid_parameter`.<br/>
        /// ## Limits<br/>
        /// Up to 60 minutes of audio per request with either Pro model (longer audio<br/>
        /// returns 400 `audio_too_long`). For long recordings, send compressed audio<br/>
        /// such as MP3, Opus or AAC; a request that is too large returns 413.<br/>
        /// Processing time grows with the length of the recording and can take<br/>
        /// several minutes, so set a generous client timeout. Send a whole<br/>
        /// conversation as one request: speaker labels are consistent only within one<br/>
        /// response. Each request holds one of your account's concurrent request<br/>
        /// slots until it is answered. Requests that return an error are not billed.<br/>
        /// See [Speech to Text](https://docs.fish.audio/api-reference/endpoint/openapi-v1/speech-to-text)<br/>
        /// for the full reference.
        /// </summary>
        /// <param name="model">
        /// Default Value: transcribe-2-pro
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/asr \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'model: transcribe-2-pro' \<br/>
        ///   --form 'audio=@interview.mp3' \<br/>
        ///   --form 'ignore_timestamps=false' \<br/>
        ///   --form 'num_speakers=2'
        /// </remarks>
        public async global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.ASRResponseEntity>> CreateAsrAsResponseAsync(

            global::FishAudio.CreateAsrRequest request,
            global::FishAudio.CreateAsrModel? model = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareCreateAsrArguments(
                httpClient: HttpClient,
                model: ref model,
                request: request);


            var __authorizations = global::FishAudio.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_CreateAsrSecurityRequirements,
                operationName: "CreateAsrAsync");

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
                supportsRetry: false);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::FishAudio.PathBuilder(
                                path: "/v1/asr",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::FishAudio.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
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


                            var __httpRequestContent = new global::System.Net.Http.MultipartFormDataContent();
                            var __contentAudio = new global::System.Net.Http.ByteArrayContent(request.Audio ?? global::System.Array.Empty<byte>());
                            __contentAudio.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue(
                                request.Audioname is null
                                    ? "application/octet-stream"
                                    : (global::System.IO.Path.GetExtension(request.Audioname) ?? string.Empty).ToLowerInvariant() switch
                                    {
                                        ".aac" => "audio/aac",
                                        ".flac" => "audio/flac",
                                        ".gif" => "image/gif",
                                        ".jpeg" => "image/jpeg",
                                        ".jpg" => "image/jpeg",
                                        ".json" => "application/json",
                                        ".m4a" => "audio/mp4",
                                        ".mp3" => "audio/mpeg",
                                        ".mp4" => "video/mp4",
                                        ".mpeg" => "audio/mpeg",
                                        ".mpga" => "audio/mpeg",
                                        ".oga" => "audio/ogg",
                                        ".ogg" => "audio/ogg",
                                        ".opus" => "audio/ogg",
                                        ".pdf" => "application/pdf",
                                        ".png" => "image/png",
                                        ".txt" => "text/plain",
                                        ".wav" => "audio/wav",
                                        ".weba" => "audio/webm",
                                        ".webm" => "video/webm",
                                        ".webp" => "image/webp",
                                        _ => "application/octet-stream",
                                    });
                            __httpRequestContent.Add(
                                content: __contentAudio,
                                name: "\"audio\"",
                                fileName: request.Audioname != null ? $"\"{request.Audioname}\"" : string.Empty);
                            if (__contentAudio.Headers.ContentDisposition != null)
                            {
                                __contentAudio.Headers.ContentDisposition.FileNameStar = null;
                            }

                            if (request.Language != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.Language ?? string.Empty),
                                    name: "\"language\"");

                            }
                            if (request.IgnoreTimestamps != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.IgnoreTimestamps, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"ignore_timestamps\"");

                            }
                            if (request.TagAudioEvents != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.TagAudioEvents, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"tag_audio_events\"");

                            }
                            if (request.Diarize != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.Diarize.ToString() ?? string.Empty),
                                    name: "\"diarize\"");

                            }
                            if (request.NumSpeakers != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.NumSpeakers, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"num_speakers\"");

                            }
                            if (request.MinSpeakers != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.MinSpeakers, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"min_speakers\"");

                            }
                            if (request.MaxSpeakers != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.MaxSpeakers, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"max_speakers\"");

                            }
                            if (request.TextFormat != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.TextFormat).HasValue ? (request.TextFormat).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"text_format\"");

                            }
                            if (request.Verbatim != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.Verbatim, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"verbatim\"");

                            }
                            if (request.Keyterms != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.Keyterms.ToString() ?? string.Empty),
                                    name: "\"keyterms\"");

                            }

                            __httpRequest.Content = __httpRequestContent;

                global::FishAudio.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareCreateAsrRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    model: model,
                    request: request);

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
                                operationId: "createAsr",
                                methodName: "CreateAsrAsync",
                                pathTemplate: "\"/v1/asr\"",
                                httpMethod: "POST",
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
                                operationId: "createAsr",
                                methodName: "CreateAsrAsync",
                                pathTemplate: "\"/v1/asr\"",
                                httpMethod: "POST",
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
                                operationId: "createAsr",
                                methodName: "CreateAsrAsync",
                                pathTemplate: "\"/v1/asr\"",
                                httpMethod: "POST",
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
                ProcessCreateAsrResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::FishAudio.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "createAsr",
                                methodName: "CreateAsrAsync",
                                pathTemplate: "\"/v1/asr\"",
                                httpMethod: "POST",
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
                                operationId: "createAsr",
                                methodName: "CreateAsrAsync",
                                pathTemplate: "\"/v1/asr\"",
                                httpMethod: "POST",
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
                            // The request was refused; do not retry it unchanged. Pro model `code` values: `invalid_request` (the body could not be parsed, `audio` is missing, or more than one `audio` was sent), `invalid_parameter` (a parameter has a value it does not accept, or parameters conflict), `invalid_audio` (the audio could not be decoded, or the format is not supported, including base64 audio in a JSON body), `audio_too_long` (longer than 60 minutes), `audio_too_short` and, rarely, `upstream_rejected` (the request was rejected during transcription; this code can come with another 4xx status too). A 400 without a `code` means the request body could not be read.
                            if ((int)__response.StatusCode == 400)
                            {
                                string? __content_400 = null;
                                global::System.Exception? __exception_400 = null;
                                global::FishAudio.ASRErrorEntity? __value_400 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_400, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_400, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_400 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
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
                            // No permission -- see authorization schemes
                            if ((int)__response.StatusCode == 401)
                            {
                                string? __content_401 = null;
                                global::System.Exception? __exception_401 = null;
                                global::FishAudio.CreateAsrResponse? __value_401 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_401, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_401, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_401 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.CreateAsrResponse>.Create(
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
                            // No payment -- see charging schemes
                            if ((int)__response.StatusCode == 402)
                            {
                                string? __content_402 = null;
                                global::System.Exception? __exception_402 = null;
                                global::FishAudio.CreateAsrResponse? __value_402 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_402 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_402 = __content_402 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_402, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_402 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_402 = __content_402 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_402, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_402 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.CreateAsrResponse>.Create(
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
                            // Request forbidden -- authorization will not help
                            if ((int)__response.StatusCode == 403)
                            {
                                string? __content_403 = null;
                                global::System.Exception? __exception_403 = null;
                                global::FishAudio.CreateAsrResponse? __value_403 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_403, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_403, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.CreateAsrResponse>.Create(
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
                            // The request is too large (`request_too_large`). It may come from the network edge without a JSON body. Send long recordings as compressed audio, such as MP3, Opus or AAC.
                            if ((int)__response.StatusCode == 413)
                            {
                                string? __content_413 = null;
                                global::System.Exception? __exception_413 = null;
                                global::FishAudio.ASRErrorEntity? __value_413 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_413 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_413 = __content_413 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_413, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_413 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_413 = __content_413 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_413, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_413 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_413 is { Length: > 0 } ? __content_413 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_413,
                                    responseBody: __content_413,
                                    responseObject: __value_413,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Unsupported `Content-Type` (`unsupported_media_type`). Send `multipart/form-data` or `application/msgpack`.
                            if ((int)__response.StatusCode == 415)
                            {
                                string? __content_415 = null;
                                global::System.Exception? __exception_415 = null;
                                global::FishAudio.ASRErrorEntity? __value_415 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_415 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_415 = __content_415 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_415, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_415 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_415 = __content_415 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_415, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_415 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_415 is { Length: > 0 } ? __content_415 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_415,
                                    responseBody: __content_415,
                                    responseObject: __value_415,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Usually your account is at its concurrency limit; rarely `upstream_rejected`. No `Retry-After` header is sent: retry with exponential backoff.
                            if ((int)__response.StatusCode == 429)
                            {
                                string? __content_429 = null;
                                global::System.Exception? __exception_429 = null;
                                global::FishAudio.ASRErrorEntity? __value_429 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_429, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_429, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_429 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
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
                            // Internal error (`internal_error`). Retry with exponential backoff.
                            if ((int)__response.StatusCode == 500)
                            {
                                string? __content_500 = null;
                                global::System.Exception? __exception_500 = null;
                                global::FishAudio.ASRErrorEntity? __value_500 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_500 = __content_500 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_500, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_500 = __content_500 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_500, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_500 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_500 is { Length: > 0 } ? __content_500 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_500,
                                    responseBody: __content_500,
                                    responseObject: __value_500,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // The service could not be reached. Retry with exponential backoff.
                            if ((int)__response.StatusCode == 502)
                            {
                                string? __content_502 = null;
                                global::System.Exception? __exception_502 = null;
                                global::FishAudio.ASRErrorEntity? __value_502 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_502 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_502 = __content_502 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_502, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_502 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_502 = __content_502 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_502, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_502 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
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
                            // Temporarily unavailable; retry with exponential backoff. Pro model `code` values: `upstream_unavailable`, `upstream_timeout` (processing took too long), `excessive_repetition` (the transcription produced unusable repeated output) and `diarization_failed` (speaker identification failed for this recording). A 503 without a `code` also means the service is temporarily unavailable.
                            if ((int)__response.StatusCode == 503)
                            {
                                string? __content_503 = null;
                                global::System.Exception? __exception_503 = null;
                                global::FishAudio.ASRErrorEntity? __value_503 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_503 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_503 = __content_503 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_503, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_503 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_503 = __content_503 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_503, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_503 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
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
                            // Timed out connecting to the service. Retry with exponential backoff.
                            if ((int)__response.StatusCode == 504)
                            {
                                string? __content_504 = null;
                                global::System.Exception? __exception_504 = null;
                                global::FishAudio.ASRErrorEntity? __value_504 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_504 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_504 = __content_504 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_504, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_504 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_504 = __content_504 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_504, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_504 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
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
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessCreateAsrResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::FishAudio.ASRResponseEntity.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::FishAudio.AutoSDKHttpResponse<global::FishAudio.ASRResponseEntity>(
                                        statusCode: __response.StatusCode,
                                        headers: global::FishAudio.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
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
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    var __value = await global::FishAudio.ASRResponseEntity.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::FishAudio.AutoSDKHttpResponse<global::FishAudio.ASRResponseEntity>(
                                        statusCode: __response.StatusCode,
                                        headers: global::FishAudio.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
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
        /// <summary>
        /// Speech to Text<br/>
        /// Transcribe one audio file. Send the audio as `multipart/form-data` (a file<br/>
        /// upload) or `application/msgpack`, with the same field names in both;<br/>
        /// multipart values are text, MessagePack values are typed. The request is<br/>
        /// synchronous: the response arrives when the whole file has been transcribed.<br/>
        /// ## Select a model<br/>
        /// Choose the model with the `model` HTTP header, written exactly, in<br/>
        /// lowercase. A `model` field in the body is ignored.<br/>
        /// - `transcribe-2-pro`: default and recommended. Recordings up to 60 minutes,<br/>
        ///   with speaker markers, speaker turns and emotion and vocal-event cues.<br/>
        ///   Adds `text_format`, `verbatim` and `keyterms`, and passes your `language`<br/>
        ///   hint to the model.<br/>
        /// - `transcribe-1-pro`: the previous Pro model. Recordings up to 60 minutes,<br/>
        ///   with speaker markers, speaker turns and cues.<br/>
        /// - `transcribe-1`: retired on December 31, 2026.<br/>
        /// If the header is missing, set to `transcribe-1`, or not an exact match (for<br/>
        /// example `Transcribe-1-Pro` or `transcribe-2`), the request is served and<br/>
        /// billed as `transcribe-2-pro`, without an error. `text_format`, `verbatim`<br/>
        /// and `keyterms` apply only to `transcribe-2-pro`; `transcribe-1-pro` ignores<br/>
        /// them.<br/>
        /// ## Validation<br/>
        /// `tag_audio_events`, `diarize`, the speaker counts, `text_format`,<br/>
        /// `verbatim` and `keyterms` are validated strictly. In multipart forms, send<br/>
        /// each of them at most once, except `keyterms`, which is sent once per term.<br/>
        /// Any other value, a repeated field or a conflicting combination returns 400<br/>
        /// `invalid_parameter`.<br/>
        /// ## Limits<br/>
        /// Up to 60 minutes of audio per request with either Pro model (longer audio<br/>
        /// returns 400 `audio_too_long`). For long recordings, send compressed audio<br/>
        /// such as MP3, Opus or AAC; a request that is too large returns 413.<br/>
        /// Processing time grows with the length of the recording and can take<br/>
        /// several minutes, so set a generous client timeout. Send a whole<br/>
        /// conversation as one request: speaker labels are consistent only within one<br/>
        /// response. Each request holds one of your account's concurrent request<br/>
        /// slots until it is answered. Requests that return an error are not billed.<br/>
        /// See [Speech to Text](https://docs.fish.audio/api-reference/endpoint/openapi-v1/speech-to-text)<br/>
        /// for the full reference.
        /// </summary>
        /// <param name="model">
        /// Default Value: transcribe-2-pro
        /// </param>
        /// <param name="audio">
        /// The recording, exactly one per request: a file part in a multipart form, or binary (`bin`) bytes in MessagePack. The format is detected from the contents, not the file name. Accepted formats are WAV, MP3, AAC (including M4A/MP4), FLAC, Ogg (Opus or Vorbis), WebM/Matroska and MOV (the first audio track of a video). AIFF, Core Audio Format, WMA, AMR, AC-3 and raw (headerless) PCM are not supported. Base64 audio in a JSON body is not supported either.
        /// </param>
        /// <param name="audioname">
        /// The recording, exactly one per request: a file part in a multipart form, or binary (`bin`) bytes in MessagePack. The format is detected from the contents, not the file name. Accepted formats are WAV, MP3, AAC (including M4A/MP4), FLAC, Ogg (Opus or Vorbis), WebM/Matroska and MOV (the first audio track of a video). AIFF, Core Audio Format, WMA, AMR, AC-3 and raw (headerless) PCM are not supported. Base64 audio in a JSON body is not supported either.
        /// </param>
        /// <param name="language">
        /// Optional language hint, such as `en`, `ja` or `es`. An empty multipart value counts as unset. With `transcribe-1-pro`, send a lowercase ISO 639-1 code: the language is detected automatically either way, and the hint does not force the transcript into it. `transcribe-2-pro` passes the hint to the model as guidance and takes ISO 639-1 and ISO 639-3 codes, English language names and locales such as `pt-BR`, in any letter case. A hint that model does not recognize, such as `auto`, is ignored without an error. Send the language that is actually spoken: a wrong hint can change the transcript.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="ignoreTimestamps">
        /// `true` (the default): no timestamps. `false`: return word-level `segments` and, with the Pro models, `speaker_turns`; timestamps add processing time. In multipart forms, any value other than `true` (case-insensitive), including `1` or an empty value, is read as `false`. In MessagePack, send a boolean.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="tagAudioEvents">
        /// Pro models only. `true` (the default): bracketed emotion and vocal-event cues such as `[laughter]` stay in `text` and in `speaker_turns`. `false`: the cues are removed. Timestamps, `duration` and billing do not change.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="diarize">
        /// Pro models only. `auto` (the default) or `true`: return `speaker_turns` when timestamps are requested, and speaker markers in `text`. `false`: omit `speaker_turns` and the speaker markers in `text`; the rest of the transcript does not change. In multipart forms, send `auto`, `true` or `false`, in any letter case; in MessagePack, a boolean or one of those lowercase strings.<br/>
        /// Default Value: auto
        /// </param>
        /// <param name="numSpeakers">
        /// Pro models only. The expected number of speakers. Cannot be combined with `min_speakers` or `max_speakers`, or sent with `diarize=false`. Speaker-count hints are best effort: they guide speaker identification on longer recordings and may have no effect on short ones. In multipart forms, digits only; in MessagePack, an integer, not a float or a string.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="minSpeakers">
        /// Pro models only. The lowest number of speakers to expect; must not exceed `max_speakers`. Cannot be sent with `diarize=false`. Best effort, as `num_speakers`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="maxSpeakers">
        /// Pro models only. The highest number of speakers to expect; must not be less than `min_speakers`. Cannot be sent with `diarize=false`. Best effort, as `num_speakers`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="textFormat">
        /// `transcribe-2-pro` only; `transcribe-1-pro` ignores it. How numbers, dates, times and amounts are written, for the whole recording. `written` (the default): in digits and symbols, such as `3:30` or `20%`. `spoken`: in words, as they were said, such as `twenty-five dollars`. With `keyterms`, `spoken` is not always followed; for spoken numbers, send the request without key terms. In multipart forms, any letter case.<br/>
        /// Default Value: written
        /// </param>
        /// <param name="verbatim">
        /// `transcribe-2-pro` only; `transcribe-1-pro` ignores it. `true` (the default): filler words, stutters, repetitions and false starts stay in the transcript. `false`: filler sounds, stutters, accidental repetitions and short false starts are left out; nothing is reworded, and meaningful words and short replies such as `Mm-hmm` stay. In multipart forms, `true` or `false` in any letter case; in MessagePack, a boolean.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="keyterms">
        /// `transcribe-2-pro` only; `transcribe-1-pro` ignores it. Up to 128 words or short phrases that may be spoken, such as names, products and technical terms, for the transcript to spell as you list them. List only terms likely to occur. In multipart forms, repeat the field once per term; in MessagePack, send an array of strings (`nil` or an empty array means none). Each term, once leading and trailing whitespace is removed and each run of whitespace inside it is read as one space, is at most 50 characters and 8 words; it cannot be empty, contain an ASCII comma, any of `\ &lt; &gt; [ ] { }`, or control and invisible formatting characters (the zero-width non-joiner and joiner aside), or start with `style:`, `format:`, `verbatim:`, `tags:`, `language hint:` or `glossary:` in any letter case. A term listed twice is used once; two that differ only in letter case or character width are refused. All the terms together must fit in the model's limit of 1024 tokens. A term that breaks a rule returns 400 `invalid_parameter`, naming its position (such as `keyterms[3]`). Key terms do not change the price.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::FishAudio.ASRResponseEntity> CreateAsrAsync(
            byte[] audio,
            string audioname,
            global::FishAudio.CreateAsrModel? model = default,
            string? language = default,
            bool? ignoreTimestamps = default,
            bool? tagAudioEvents = default,
            global::FishAudio.AnyOf<bool?, global::FishAudio.CreateAsrRequestDiarize?>? diarize = default,
            int? numSpeakers = default,
            int? minSpeakers = default,
            int? maxSpeakers = default,
            global::FishAudio.CreateAsrRequestTextFormat? textFormat = default,
            bool? verbatim = default,
            global::System.Collections.Generic.IList<string>? keyterms = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::FishAudio.CreateAsrRequest
            {
                Audio = audio,
                Audioname = audioname,
                Language = language,
                IgnoreTimestamps = ignoreTimestamps,
                TagAudioEvents = tagAudioEvents,
                Diarize = diarize,
                NumSpeakers = numSpeakers,
                MinSpeakers = minSpeakers,
                MaxSpeakers = maxSpeakers,
                TextFormat = textFormat,
                Verbatim = verbatim,
                Keyterms = keyterms,
            };

            return await CreateAsrAsync(
                model: model,
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Speech to Text<br/>
        /// Transcribe one audio file. Send the audio as `multipart/form-data` (a file<br/>
        /// upload) or `application/msgpack`, with the same field names in both;<br/>
        /// multipart values are text, MessagePack values are typed. The request is<br/>
        /// synchronous: the response arrives when the whole file has been transcribed.<br/>
        /// ## Select a model<br/>
        /// Choose the model with the `model` HTTP header, written exactly, in<br/>
        /// lowercase. A `model` field in the body is ignored.<br/>
        /// - `transcribe-2-pro`: default and recommended. Recordings up to 60 minutes,<br/>
        ///   with speaker markers, speaker turns and emotion and vocal-event cues.<br/>
        ///   Adds `text_format`, `verbatim` and `keyterms`, and passes your `language`<br/>
        ///   hint to the model.<br/>
        /// - `transcribe-1-pro`: the previous Pro model. Recordings up to 60 minutes,<br/>
        ///   with speaker markers, speaker turns and cues.<br/>
        /// - `transcribe-1`: retired on December 31, 2026.<br/>
        /// If the header is missing, set to `transcribe-1`, or not an exact match (for<br/>
        /// example `Transcribe-1-Pro` or `transcribe-2`), the request is served and<br/>
        /// billed as `transcribe-2-pro`, without an error. `text_format`, `verbatim`<br/>
        /// and `keyterms` apply only to `transcribe-2-pro`; `transcribe-1-pro` ignores<br/>
        /// them.<br/>
        /// ## Validation<br/>
        /// `tag_audio_events`, `diarize`, the speaker counts, `text_format`,<br/>
        /// `verbatim` and `keyterms` are validated strictly. In multipart forms, send<br/>
        /// each of them at most once, except `keyterms`, which is sent once per term.<br/>
        /// Any other value, a repeated field or a conflicting combination returns 400<br/>
        /// `invalid_parameter`.<br/>
        /// ## Limits<br/>
        /// Up to 60 minutes of audio per request with either Pro model (longer audio<br/>
        /// returns 400 `audio_too_long`). For long recordings, send compressed audio<br/>
        /// such as MP3, Opus or AAC; a request that is too large returns 413.<br/>
        /// Processing time grows with the length of the recording and can take<br/>
        /// several minutes, so set a generous client timeout. Send a whole<br/>
        /// conversation as one request: speaker labels are consistent only within one<br/>
        /// response. Each request holds one of your account's concurrent request<br/>
        /// slots until it is answered. Requests that return an error are not billed.<br/>
        /// See [Speech to Text](https://docs.fish.audio/api-reference/endpoint/openapi-v1/speech-to-text)<br/>
        /// for the full reference.
        /// </summary>
        /// <param name="model">
        /// Default Value: transcribe-2-pro
        /// </param>
        /// <param name="audio">
        /// The recording, exactly one per request: a file part in a multipart form, or binary (`bin`) bytes in MessagePack. The format is detected from the contents, not the file name. Accepted formats are WAV, MP3, AAC (including M4A/MP4), FLAC, Ogg (Opus or Vorbis), WebM/Matroska and MOV (the first audio track of a video). AIFF, Core Audio Format, WMA, AMR, AC-3 and raw (headerless) PCM are not supported. Base64 audio in a JSON body is not supported either.
        /// </param>
        /// <param name="audioname">
        /// The recording, exactly one per request: a file part in a multipart form, or binary (`bin`) bytes in MessagePack. The format is detected from the contents, not the file name. Accepted formats are WAV, MP3, AAC (including M4A/MP4), FLAC, Ogg (Opus or Vorbis), WebM/Matroska and MOV (the first audio track of a video). AIFF, Core Audio Format, WMA, AMR, AC-3 and raw (headerless) PCM are not supported. Base64 audio in a JSON body is not supported either.
        /// </param>
        /// <param name="language">
        /// Optional language hint, such as `en`, `ja` or `es`. An empty multipart value counts as unset. With `transcribe-1-pro`, send a lowercase ISO 639-1 code: the language is detected automatically either way, and the hint does not force the transcript into it. `transcribe-2-pro` passes the hint to the model as guidance and takes ISO 639-1 and ISO 639-3 codes, English language names and locales such as `pt-BR`, in any letter case. A hint that model does not recognize, such as `auto`, is ignored without an error. Send the language that is actually spoken: a wrong hint can change the transcript.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="ignoreTimestamps">
        /// `true` (the default): no timestamps. `false`: return word-level `segments` and, with the Pro models, `speaker_turns`; timestamps add processing time. In multipart forms, any value other than `true` (case-insensitive), including `1` or an empty value, is read as `false`. In MessagePack, send a boolean.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="tagAudioEvents">
        /// Pro models only. `true` (the default): bracketed emotion and vocal-event cues such as `[laughter]` stay in `text` and in `speaker_turns`. `false`: the cues are removed. Timestamps, `duration` and billing do not change.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="diarize">
        /// Pro models only. `auto` (the default) or `true`: return `speaker_turns` when timestamps are requested, and speaker markers in `text`. `false`: omit `speaker_turns` and the speaker markers in `text`; the rest of the transcript does not change. In multipart forms, send `auto`, `true` or `false`, in any letter case; in MessagePack, a boolean or one of those lowercase strings.<br/>
        /// Default Value: auto
        /// </param>
        /// <param name="numSpeakers">
        /// Pro models only. The expected number of speakers. Cannot be combined with `min_speakers` or `max_speakers`, or sent with `diarize=false`. Speaker-count hints are best effort: they guide speaker identification on longer recordings and may have no effect on short ones. In multipart forms, digits only; in MessagePack, an integer, not a float or a string.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="minSpeakers">
        /// Pro models only. The lowest number of speakers to expect; must not exceed `max_speakers`. Cannot be sent with `diarize=false`. Best effort, as `num_speakers`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="maxSpeakers">
        /// Pro models only. The highest number of speakers to expect; must not be less than `min_speakers`. Cannot be sent with `diarize=false`. Best effort, as `num_speakers`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="textFormat">
        /// `transcribe-2-pro` only; `transcribe-1-pro` ignores it. How numbers, dates, times and amounts are written, for the whole recording. `written` (the default): in digits and symbols, such as `3:30` or `20%`. `spoken`: in words, as they were said, such as `twenty-five dollars`. With `keyterms`, `spoken` is not always followed; for spoken numbers, send the request without key terms. In multipart forms, any letter case.<br/>
        /// Default Value: written
        /// </param>
        /// <param name="verbatim">
        /// `transcribe-2-pro` only; `transcribe-1-pro` ignores it. `true` (the default): filler words, stutters, repetitions and false starts stay in the transcript. `false`: filler sounds, stutters, accidental repetitions and short false starts are left out; nothing is reworded, and meaningful words and short replies such as `Mm-hmm` stay. In multipart forms, `true` or `false` in any letter case; in MessagePack, a boolean.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="keyterms">
        /// `transcribe-2-pro` only; `transcribe-1-pro` ignores it. Up to 128 words or short phrases that may be spoken, such as names, products and technical terms, for the transcript to spell as you list them. List only terms likely to occur. In multipart forms, repeat the field once per term; in MessagePack, send an array of strings (`nil` or an empty array means none). Each term, once leading and trailing whitespace is removed and each run of whitespace inside it is read as one space, is at most 50 characters and 8 words; it cannot be empty, contain an ASCII comma, any of `\ &lt; &gt; [ ] { }`, or control and invisible formatting characters (the zero-width non-joiner and joiner aside), or start with `style:`, `format:`, `verbatim:`, `tags:`, `language hint:` or `glossary:` in any letter case. A term listed twice is used once; two that differ only in letter case or character width are refused. All the terms together must fit in the model's limit of 1024 tokens. A term that breaks a rule returns 400 `invalid_parameter`, naming its position (such as `keyterms[3]`). Key terms do not change the price.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/asr \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'model: transcribe-2-pro' \<br/>
        ///   --form 'audio=@interview.mp3' \<br/>
        ///   --form 'ignore_timestamps=false' \<br/>
        ///   --form 'num_speakers=2'
        /// </remarks>
        public async global::System.Threading.Tasks.Task<global::FishAudio.ASRResponseEntity> CreateAsrAsync(
            global::System.IO.Stream audio,
            string audioname,
            global::FishAudio.CreateAsrModel? model = default,
            string? language = default,
            bool? ignoreTimestamps = default,
            bool? tagAudioEvents = default,
            global::FishAudio.AnyOf<bool?, global::FishAudio.CreateAsrRequestDiarize?>? diarize = default,
            int? numSpeakers = default,
            int? minSpeakers = default,
            int? maxSpeakers = default,
            global::FishAudio.CreateAsrRequestTextFormat? textFormat = default,
            bool? verbatim = default,
            global::System.Collections.Generic.IList<string>? keyterms = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {

            audio = audio ?? throw new global::System.ArgumentNullException(nameof(audio));
            var request = new global::FishAudio.CreateAsrRequest
            {
                Audio = global::System.Array.Empty<byte>(),
                Audioname = audioname,
                Language = language,
                IgnoreTimestamps = ignoreTimestamps,
                TagAudioEvents = tagAudioEvents,
                Diarize = diarize,
                NumSpeakers = numSpeakers,
                MinSpeakers = minSpeakers,
                MaxSpeakers = maxSpeakers,
                TextFormat = textFormat,
                Verbatim = verbatim,
                Keyterms = keyterms,
            };
            PrepareArguments(
                client: HttpClient);
            PrepareCreateAsrArguments(
                httpClient: HttpClient,
                model: ref model,
                request: request);


            var __authorizations = global::FishAudio.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_CreateAsrSecurityRequirements,
                operationName: "CreateAsrAsync");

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
                supportsRetry: false);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::FishAudio.PathBuilder(
                                path: "/v1/asr",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::FishAudio.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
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


                            var __httpRequestContent = new global::System.Net.Http.MultipartFormDataContent();
                            var __contentAudio = new global::System.Net.Http.StreamContent(audio);
                            __contentAudio.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue(
                                request.Audioname is null
                                    ? "application/octet-stream"
                                    : (global::System.IO.Path.GetExtension(request.Audioname) ?? string.Empty).ToLowerInvariant() switch
                                    {
                                        ".aac" => "audio/aac",
                                        ".flac" => "audio/flac",
                                        ".gif" => "image/gif",
                                        ".jpeg" => "image/jpeg",
                                        ".jpg" => "image/jpeg",
                                        ".json" => "application/json",
                                        ".m4a" => "audio/mp4",
                                        ".mp3" => "audio/mpeg",
                                        ".mp4" => "video/mp4",
                                        ".mpeg" => "audio/mpeg",
                                        ".mpga" => "audio/mpeg",
                                        ".oga" => "audio/ogg",
                                        ".ogg" => "audio/ogg",
                                        ".opus" => "audio/ogg",
                                        ".pdf" => "application/pdf",
                                        ".png" => "image/png",
                                        ".txt" => "text/plain",
                                        ".wav" => "audio/wav",
                                        ".weba" => "audio/webm",
                                        ".webm" => "video/webm",
                                        ".webp" => "image/webp",
                                        _ => "application/octet-stream",
                                    });
                            __httpRequestContent.Add(
                                content: __contentAudio,
                                name: "\"audio\"",
                                fileName: request.Audioname != null ? $"\"{request.Audioname}\"" : string.Empty);
                            if (__contentAudio.Headers.ContentDisposition != null)
                            {
                                __contentAudio.Headers.ContentDisposition.FileNameStar = null;
                            }

                            if (request.Language != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.Language ?? string.Empty),
                                    name: "\"language\"");

                            }
                            if (request.IgnoreTimestamps != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.IgnoreTimestamps, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"ignore_timestamps\"");

                            }
                            if (request.TagAudioEvents != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.TagAudioEvents, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"tag_audio_events\"");

                            }
                            if (request.Diarize != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.Diarize.ToString() ?? string.Empty),
                                    name: "\"diarize\"");

                            }
                            if (request.NumSpeakers != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.NumSpeakers, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"num_speakers\"");

                            }
                            if (request.MinSpeakers != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.MinSpeakers, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"min_speakers\"");

                            }
                            if (request.MaxSpeakers != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.MaxSpeakers, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"max_speakers\"");

                            }
                            if (request.TextFormat != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.TextFormat).HasValue ? (request.TextFormat).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"text_format\"");

                            }
                            if (request.Verbatim != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.Verbatim, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"verbatim\"");

                            }
                            if (request.Keyterms != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.Keyterms.ToString() ?? string.Empty),
                                    name: "\"keyterms\"");

                            }

                            __httpRequest.Content = __httpRequestContent;

                global::FishAudio.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareCreateAsrRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    model: model,
                    request: request);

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
                                operationId: "createAsr",
                                methodName: "CreateAsrAsync",
                                pathTemplate: "\"/v1/asr\"",
                                httpMethod: "POST",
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
                                operationId: "createAsr",
                                methodName: "CreateAsrAsync",
                                pathTemplate: "\"/v1/asr\"",
                                httpMethod: "POST",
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
                                operationId: "createAsr",
                                methodName: "CreateAsrAsync",
                                pathTemplate: "\"/v1/asr\"",
                                httpMethod: "POST",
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
                ProcessCreateAsrResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::FishAudio.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "createAsr",
                                methodName: "CreateAsrAsync",
                                pathTemplate: "\"/v1/asr\"",
                                httpMethod: "POST",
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
                                operationId: "createAsr",
                                methodName: "CreateAsrAsync",
                                pathTemplate: "\"/v1/asr\"",
                                httpMethod: "POST",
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
                            // The request was refused; do not retry it unchanged. Pro model `code` values: `invalid_request` (the body could not be parsed, `audio` is missing, or more than one `audio` was sent), `invalid_parameter` (a parameter has a value it does not accept, or parameters conflict), `invalid_audio` (the audio could not be decoded, or the format is not supported, including base64 audio in a JSON body), `audio_too_long` (longer than 60 minutes), `audio_too_short` and, rarely, `upstream_rejected` (the request was rejected during transcription; this code can come with another 4xx status too). A 400 without a `code` means the request body could not be read.
                            if ((int)__response.StatusCode == 400)
                            {
                                string? __content_400 = null;
                                global::System.Exception? __exception_400 = null;
                                global::FishAudio.ASRErrorEntity? __value_400 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_400, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_400, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_400 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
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
                            // No permission -- see authorization schemes
                            if ((int)__response.StatusCode == 401)
                            {
                                string? __content_401 = null;
                                global::System.Exception? __exception_401 = null;
                                global::FishAudio.CreateAsrResponse? __value_401 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_401, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_401, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_401 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.CreateAsrResponse>.Create(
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
                            // No payment -- see charging schemes
                            if ((int)__response.StatusCode == 402)
                            {
                                string? __content_402 = null;
                                global::System.Exception? __exception_402 = null;
                                global::FishAudio.CreateAsrResponse? __value_402 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_402 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_402 = __content_402 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_402, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_402 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_402 = __content_402 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_402, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_402 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.CreateAsrResponse>.Create(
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
                            // Request forbidden -- authorization will not help
                            if ((int)__response.StatusCode == 403)
                            {
                                string? __content_403 = null;
                                global::System.Exception? __exception_403 = null;
                                global::FishAudio.CreateAsrResponse? __value_403 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_403, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_403, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.CreateAsrResponse>.Create(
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
                            // The request is too large (`request_too_large`). It may come from the network edge without a JSON body. Send long recordings as compressed audio, such as MP3, Opus or AAC.
                            if ((int)__response.StatusCode == 413)
                            {
                                string? __content_413 = null;
                                global::System.Exception? __exception_413 = null;
                                global::FishAudio.ASRErrorEntity? __value_413 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_413 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_413 = __content_413 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_413, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_413 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_413 = __content_413 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_413, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_413 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_413 is { Length: > 0 } ? __content_413 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_413,
                                    responseBody: __content_413,
                                    responseObject: __value_413,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Unsupported `Content-Type` (`unsupported_media_type`). Send `multipart/form-data` or `application/msgpack`.
                            if ((int)__response.StatusCode == 415)
                            {
                                string? __content_415 = null;
                                global::System.Exception? __exception_415 = null;
                                global::FishAudio.ASRErrorEntity? __value_415 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_415 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_415 = __content_415 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_415, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_415 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_415 = __content_415 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_415, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_415 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_415 is { Length: > 0 } ? __content_415 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_415,
                                    responseBody: __content_415,
                                    responseObject: __value_415,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Usually your account is at its concurrency limit; rarely `upstream_rejected`. No `Retry-After` header is sent: retry with exponential backoff.
                            if ((int)__response.StatusCode == 429)
                            {
                                string? __content_429 = null;
                                global::System.Exception? __exception_429 = null;
                                global::FishAudio.ASRErrorEntity? __value_429 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_429, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_429, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_429 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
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
                            // Internal error (`internal_error`). Retry with exponential backoff.
                            if ((int)__response.StatusCode == 500)
                            {
                                string? __content_500 = null;
                                global::System.Exception? __exception_500 = null;
                                global::FishAudio.ASRErrorEntity? __value_500 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_500 = __content_500 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_500, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_500 = __content_500 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_500, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_500 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_500 is { Length: > 0 } ? __content_500 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_500,
                                    responseBody: __content_500,
                                    responseObject: __value_500,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // The service could not be reached. Retry with exponential backoff.
                            if ((int)__response.StatusCode == 502)
                            {
                                string? __content_502 = null;
                                global::System.Exception? __exception_502 = null;
                                global::FishAudio.ASRErrorEntity? __value_502 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_502 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_502 = __content_502 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_502, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_502 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_502 = __content_502 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_502, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_502 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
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
                            // Temporarily unavailable; retry with exponential backoff. Pro model `code` values: `upstream_unavailable`, `upstream_timeout` (processing took too long), `excessive_repetition` (the transcription produced unusable repeated output) and `diarization_failed` (speaker identification failed for this recording). A 503 without a `code` also means the service is temporarily unavailable.
                            if ((int)__response.StatusCode == 503)
                            {
                                string? __content_503 = null;
                                global::System.Exception? __exception_503 = null;
                                global::FishAudio.ASRErrorEntity? __value_503 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_503 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_503 = __content_503 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_503, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_503 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_503 = __content_503 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_503, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_503 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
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
                            // Timed out connecting to the service. Retry with exponential backoff.
                            if ((int)__response.StatusCode == 504)
                            {
                                string? __content_504 = null;
                                global::System.Exception? __exception_504 = null;
                                global::FishAudio.ASRErrorEntity? __value_504 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_504 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_504 = __content_504 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_504, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_504 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_504 = __content_504 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_504, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_504 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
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
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessCreateAsrResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    return
                                        global::FishAudio.ASRResponseEntity.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                }
                                catch (global::System.Exception __ex)
                                {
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
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    return
                                        await global::FishAudio.ASRResponseEntity.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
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
        /// <summary>
        /// Speech to Text<br/>
        /// Transcribe one audio file. Send the audio as `multipart/form-data` (a file<br/>
        /// upload) or `application/msgpack`, with the same field names in both;<br/>
        /// multipart values are text, MessagePack values are typed. The request is<br/>
        /// synchronous: the response arrives when the whole file has been transcribed.<br/>
        /// ## Select a model<br/>
        /// Choose the model with the `model` HTTP header, written exactly, in<br/>
        /// lowercase. A `model` field in the body is ignored.<br/>
        /// - `transcribe-2-pro`: default and recommended. Recordings up to 60 minutes,<br/>
        ///   with speaker markers, speaker turns and emotion and vocal-event cues.<br/>
        ///   Adds `text_format`, `verbatim` and `keyterms`, and passes your `language`<br/>
        ///   hint to the model.<br/>
        /// - `transcribe-1-pro`: the previous Pro model. Recordings up to 60 minutes,<br/>
        ///   with speaker markers, speaker turns and cues.<br/>
        /// - `transcribe-1`: retired on December 31, 2026.<br/>
        /// If the header is missing, set to `transcribe-1`, or not an exact match (for<br/>
        /// example `Transcribe-1-Pro` or `transcribe-2`), the request is served and<br/>
        /// billed as `transcribe-2-pro`, without an error. `text_format`, `verbatim`<br/>
        /// and `keyterms` apply only to `transcribe-2-pro`; `transcribe-1-pro` ignores<br/>
        /// them.<br/>
        /// ## Validation<br/>
        /// `tag_audio_events`, `diarize`, the speaker counts, `text_format`,<br/>
        /// `verbatim` and `keyterms` are validated strictly. In multipart forms, send<br/>
        /// each of them at most once, except `keyterms`, which is sent once per term.<br/>
        /// Any other value, a repeated field or a conflicting combination returns 400<br/>
        /// `invalid_parameter`.<br/>
        /// ## Limits<br/>
        /// Up to 60 minutes of audio per request with either Pro model (longer audio<br/>
        /// returns 400 `audio_too_long`). For long recordings, send compressed audio<br/>
        /// such as MP3, Opus or AAC; a request that is too large returns 413.<br/>
        /// Processing time grows with the length of the recording and can take<br/>
        /// several minutes, so set a generous client timeout. Send a whole<br/>
        /// conversation as one request: speaker labels are consistent only within one<br/>
        /// response. Each request holds one of your account's concurrent request<br/>
        /// slots until it is answered. Requests that return an error are not billed.<br/>
        /// See [Speech to Text](https://docs.fish.audio/api-reference/endpoint/openapi-v1/speech-to-text)<br/>
        /// for the full reference.
        /// </summary>
        /// <param name="model">
        /// Default Value: transcribe-2-pro
        /// </param>
        /// <param name="audio">
        /// The recording, exactly one per request: a file part in a multipart form, or binary (`bin`) bytes in MessagePack. The format is detected from the contents, not the file name. Accepted formats are WAV, MP3, AAC (including M4A/MP4), FLAC, Ogg (Opus or Vorbis), WebM/Matroska and MOV (the first audio track of a video). AIFF, Core Audio Format, WMA, AMR, AC-3 and raw (headerless) PCM are not supported. Base64 audio in a JSON body is not supported either.
        /// </param>
        /// <param name="audioname">
        /// The recording, exactly one per request: a file part in a multipart form, or binary (`bin`) bytes in MessagePack. The format is detected from the contents, not the file name. Accepted formats are WAV, MP3, AAC (including M4A/MP4), FLAC, Ogg (Opus or Vorbis), WebM/Matroska and MOV (the first audio track of a video). AIFF, Core Audio Format, WMA, AMR, AC-3 and raw (headerless) PCM are not supported. Base64 audio in a JSON body is not supported either.
        /// </param>
        /// <param name="language">
        /// Optional language hint, such as `en`, `ja` or `es`. An empty multipart value counts as unset. With `transcribe-1-pro`, send a lowercase ISO 639-1 code: the language is detected automatically either way, and the hint does not force the transcript into it. `transcribe-2-pro` passes the hint to the model as guidance and takes ISO 639-1 and ISO 639-3 codes, English language names and locales such as `pt-BR`, in any letter case. A hint that model does not recognize, such as `auto`, is ignored without an error. Send the language that is actually spoken: a wrong hint can change the transcript.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="ignoreTimestamps">
        /// `true` (the default): no timestamps. `false`: return word-level `segments` and, with the Pro models, `speaker_turns`; timestamps add processing time. In multipart forms, any value other than `true` (case-insensitive), including `1` or an empty value, is read as `false`. In MessagePack, send a boolean.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="tagAudioEvents">
        /// Pro models only. `true` (the default): bracketed emotion and vocal-event cues such as `[laughter]` stay in `text` and in `speaker_turns`. `false`: the cues are removed. Timestamps, `duration` and billing do not change.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="diarize">
        /// Pro models only. `auto` (the default) or `true`: return `speaker_turns` when timestamps are requested, and speaker markers in `text`. `false`: omit `speaker_turns` and the speaker markers in `text`; the rest of the transcript does not change. In multipart forms, send `auto`, `true` or `false`, in any letter case; in MessagePack, a boolean or one of those lowercase strings.<br/>
        /// Default Value: auto
        /// </param>
        /// <param name="numSpeakers">
        /// Pro models only. The expected number of speakers. Cannot be combined with `min_speakers` or `max_speakers`, or sent with `diarize=false`. Speaker-count hints are best effort: they guide speaker identification on longer recordings and may have no effect on short ones. In multipart forms, digits only; in MessagePack, an integer, not a float or a string.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="minSpeakers">
        /// Pro models only. The lowest number of speakers to expect; must not exceed `max_speakers`. Cannot be sent with `diarize=false`. Best effort, as `num_speakers`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="maxSpeakers">
        /// Pro models only. The highest number of speakers to expect; must not be less than `min_speakers`. Cannot be sent with `diarize=false`. Best effort, as `num_speakers`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="textFormat">
        /// `transcribe-2-pro` only; `transcribe-1-pro` ignores it. How numbers, dates, times and amounts are written, for the whole recording. `written` (the default): in digits and symbols, such as `3:30` or `20%`. `spoken`: in words, as they were said, such as `twenty-five dollars`. With `keyterms`, `spoken` is not always followed; for spoken numbers, send the request without key terms. In multipart forms, any letter case.<br/>
        /// Default Value: written
        /// </param>
        /// <param name="verbatim">
        /// `transcribe-2-pro` only; `transcribe-1-pro` ignores it. `true` (the default): filler words, stutters, repetitions and false starts stay in the transcript. `false`: filler sounds, stutters, accidental repetitions and short false starts are left out; nothing is reworded, and meaningful words and short replies such as `Mm-hmm` stay. In multipart forms, `true` or `false` in any letter case; in MessagePack, a boolean.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="keyterms">
        /// `transcribe-2-pro` only; `transcribe-1-pro` ignores it. Up to 128 words or short phrases that may be spoken, such as names, products and technical terms, for the transcript to spell as you list them. List only terms likely to occur. In multipart forms, repeat the field once per term; in MessagePack, send an array of strings (`nil` or an empty array means none). Each term, once leading and trailing whitespace is removed and each run of whitespace inside it is read as one space, is at most 50 characters and 8 words; it cannot be empty, contain an ASCII comma, any of `\ &lt; &gt; [ ] { }`, or control and invisible formatting characters (the zero-width non-joiner and joiner aside), or start with `style:`, `format:`, `verbatim:`, `tags:`, `language hint:` or `glossary:` in any letter case. A term listed twice is used once; two that differ only in letter case or character width are refused. All the terms together must fit in the model's limit of 1024 tokens. A term that breaks a rule returns 400 `invalid_parameter`, naming its position (such as `keyterms[3]`). Key terms do not change the price.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/asr \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'model: transcribe-2-pro' \<br/>
        ///   --form 'audio=@interview.mp3' \<br/>
        ///   --form 'ignore_timestamps=false' \<br/>
        ///   --form 'num_speakers=2'
        /// </remarks>
        public async global::System.Threading.Tasks.Task<global::FishAudio.AutoSDKHttpResponse<global::FishAudio.ASRResponseEntity>> CreateAsrAsResponseAsync(
            global::System.IO.Stream audio,
            string audioname,
            global::FishAudio.CreateAsrModel? model = default,
            string? language = default,
            bool? ignoreTimestamps = default,
            bool? tagAudioEvents = default,
            global::FishAudio.AnyOf<bool?, global::FishAudio.CreateAsrRequestDiarize?>? diarize = default,
            int? numSpeakers = default,
            int? minSpeakers = default,
            int? maxSpeakers = default,
            global::FishAudio.CreateAsrRequestTextFormat? textFormat = default,
            bool? verbatim = default,
            global::System.Collections.Generic.IList<string>? keyterms = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {

            audio = audio ?? throw new global::System.ArgumentNullException(nameof(audio));
            var request = new global::FishAudio.CreateAsrRequest
            {
                Audio = global::System.Array.Empty<byte>(),
                Audioname = audioname,
                Language = language,
                IgnoreTimestamps = ignoreTimestamps,
                TagAudioEvents = tagAudioEvents,
                Diarize = diarize,
                NumSpeakers = numSpeakers,
                MinSpeakers = minSpeakers,
                MaxSpeakers = maxSpeakers,
                TextFormat = textFormat,
                Verbatim = verbatim,
                Keyterms = keyterms,
            };
            PrepareArguments(
                client: HttpClient);
            PrepareCreateAsrArguments(
                httpClient: HttpClient,
                model: ref model,
                request: request);


            var __authorizations = global::FishAudio.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_CreateAsrSecurityRequirements,
                operationName: "CreateAsrAsync");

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
                supportsRetry: false);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::FishAudio.PathBuilder(
                                path: "/v1/asr",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::FishAudio.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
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


                            var __httpRequestContent = new global::System.Net.Http.MultipartFormDataContent();
                            var __contentAudio = new global::System.Net.Http.StreamContent(audio);
                            __contentAudio.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue(
                                request.Audioname is null
                                    ? "application/octet-stream"
                                    : (global::System.IO.Path.GetExtension(request.Audioname) ?? string.Empty).ToLowerInvariant() switch
                                    {
                                        ".aac" => "audio/aac",
                                        ".flac" => "audio/flac",
                                        ".gif" => "image/gif",
                                        ".jpeg" => "image/jpeg",
                                        ".jpg" => "image/jpeg",
                                        ".json" => "application/json",
                                        ".m4a" => "audio/mp4",
                                        ".mp3" => "audio/mpeg",
                                        ".mp4" => "video/mp4",
                                        ".mpeg" => "audio/mpeg",
                                        ".mpga" => "audio/mpeg",
                                        ".oga" => "audio/ogg",
                                        ".ogg" => "audio/ogg",
                                        ".opus" => "audio/ogg",
                                        ".pdf" => "application/pdf",
                                        ".png" => "image/png",
                                        ".txt" => "text/plain",
                                        ".wav" => "audio/wav",
                                        ".weba" => "audio/webm",
                                        ".webm" => "video/webm",
                                        ".webp" => "image/webp",
                                        _ => "application/octet-stream",
                                    });
                            __httpRequestContent.Add(
                                content: __contentAudio,
                                name: "\"audio\"",
                                fileName: request.Audioname != null ? $"\"{request.Audioname}\"" : string.Empty);
                            if (__contentAudio.Headers.ContentDisposition != null)
                            {
                                __contentAudio.Headers.ContentDisposition.FileNameStar = null;
                            }

                            if (request.Language != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.Language ?? string.Empty),
                                    name: "\"language\"");

                            }
                            if (request.IgnoreTimestamps != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.IgnoreTimestamps, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"ignore_timestamps\"");

                            }
                            if (request.TagAudioEvents != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.TagAudioEvents, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"tag_audio_events\"");

                            }
                            if (request.Diarize != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.Diarize.ToString() ?? string.Empty),
                                    name: "\"diarize\"");

                            }
                            if (request.NumSpeakers != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.NumSpeakers, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"num_speakers\"");

                            }
                            if (request.MinSpeakers != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.MinSpeakers, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"min_speakers\"");

                            }
                            if (request.MaxSpeakers != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.MaxSpeakers, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"max_speakers\"");

                            }
                            if (request.TextFormat != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.TextFormat).HasValue ? (request.TextFormat).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"text_format\"");

                            }
                            if (request.Verbatim != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.Verbatim, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"verbatim\"");

                            }
                            if (request.Keyterms != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.Keyterms.ToString() ?? string.Empty),
                                    name: "\"keyterms\"");

                            }

                            __httpRequest.Content = __httpRequestContent;

                global::FishAudio.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareCreateAsrRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    model: model,
                    request: request);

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
                                operationId: "createAsr",
                                methodName: "CreateAsrAsync",
                                pathTemplate: "\"/v1/asr\"",
                                httpMethod: "POST",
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
                                operationId: "createAsr",
                                methodName: "CreateAsrAsync",
                                pathTemplate: "\"/v1/asr\"",
                                httpMethod: "POST",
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
                                operationId: "createAsr",
                                methodName: "CreateAsrAsync",
                                pathTemplate: "\"/v1/asr\"",
                                httpMethod: "POST",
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
                ProcessCreateAsrResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::FishAudio.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "createAsr",
                                methodName: "CreateAsrAsync",
                                pathTemplate: "\"/v1/asr\"",
                                httpMethod: "POST",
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
                                operationId: "createAsr",
                                methodName: "CreateAsrAsync",
                                pathTemplate: "\"/v1/asr\"",
                                httpMethod: "POST",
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
                            // The request was refused; do not retry it unchanged. Pro model `code` values: `invalid_request` (the body could not be parsed, `audio` is missing, or more than one `audio` was sent), `invalid_parameter` (a parameter has a value it does not accept, or parameters conflict), `invalid_audio` (the audio could not be decoded, or the format is not supported, including base64 audio in a JSON body), `audio_too_long` (longer than 60 minutes), `audio_too_short` and, rarely, `upstream_rejected` (the request was rejected during transcription; this code can come with another 4xx status too). A 400 without a `code` means the request body could not be read.
                            if ((int)__response.StatusCode == 400)
                            {
                                string? __content_400 = null;
                                global::System.Exception? __exception_400 = null;
                                global::FishAudio.ASRErrorEntity? __value_400 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_400, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_400, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_400 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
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
                            // No permission -- see authorization schemes
                            if ((int)__response.StatusCode == 401)
                            {
                                string? __content_401 = null;
                                global::System.Exception? __exception_401 = null;
                                global::FishAudio.CreateAsrResponse? __value_401 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_401, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_401, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_401 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.CreateAsrResponse>.Create(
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
                            // No payment -- see charging schemes
                            if ((int)__response.StatusCode == 402)
                            {
                                string? __content_402 = null;
                                global::System.Exception? __exception_402 = null;
                                global::FishAudio.CreateAsrResponse? __value_402 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_402 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_402 = __content_402 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_402, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_402 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_402 = __content_402 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_402, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_402 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.CreateAsrResponse>.Create(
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
                            // Request forbidden -- authorization will not help
                            if ((int)__response.StatusCode == 403)
                            {
                                string? __content_403 = null;
                                global::System.Exception? __exception_403 = null;
                                global::FishAudio.CreateAsrResponse? __value_403 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_403, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_403, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.CreateAsrResponse>.Create(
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
                            // The request is too large (`request_too_large`). It may come from the network edge without a JSON body. Send long recordings as compressed audio, such as MP3, Opus or AAC.
                            if ((int)__response.StatusCode == 413)
                            {
                                string? __content_413 = null;
                                global::System.Exception? __exception_413 = null;
                                global::FishAudio.ASRErrorEntity? __value_413 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_413 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_413 = __content_413 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_413, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_413 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_413 = __content_413 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_413, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_413 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_413 is { Length: > 0 } ? __content_413 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_413,
                                    responseBody: __content_413,
                                    responseObject: __value_413,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Unsupported `Content-Type` (`unsupported_media_type`). Send `multipart/form-data` or `application/msgpack`.
                            if ((int)__response.StatusCode == 415)
                            {
                                string? __content_415 = null;
                                global::System.Exception? __exception_415 = null;
                                global::FishAudio.ASRErrorEntity? __value_415 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_415 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_415 = __content_415 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_415, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_415 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_415 = __content_415 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_415, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_415 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_415 is { Length: > 0 } ? __content_415 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_415,
                                    responseBody: __content_415,
                                    responseObject: __value_415,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Usually your account is at its concurrency limit; rarely `upstream_rejected`. No `Retry-After` header is sent: retry with exponential backoff.
                            if ((int)__response.StatusCode == 429)
                            {
                                string? __content_429 = null;
                                global::System.Exception? __exception_429 = null;
                                global::FishAudio.ASRErrorEntity? __value_429 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_429, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_429, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_429 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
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
                            // Internal error (`internal_error`). Retry with exponential backoff.
                            if ((int)__response.StatusCode == 500)
                            {
                                string? __content_500 = null;
                                global::System.Exception? __exception_500 = null;
                                global::FishAudio.ASRErrorEntity? __value_500 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_500 = __content_500 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_500, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_500 = __content_500 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_500, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_500 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_500 is { Length: > 0 } ? __content_500 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_500,
                                    responseBody: __content_500,
                                    responseObject: __value_500,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // The service could not be reached. Retry with exponential backoff.
                            if ((int)__response.StatusCode == 502)
                            {
                                string? __content_502 = null;
                                global::System.Exception? __exception_502 = null;
                                global::FishAudio.ASRErrorEntity? __value_502 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_502 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_502 = __content_502 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_502, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_502 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_502 = __content_502 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_502, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_502 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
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
                            // Temporarily unavailable; retry with exponential backoff. Pro model `code` values: `upstream_unavailable`, `upstream_timeout` (processing took too long), `excessive_repetition` (the transcription produced unusable repeated output) and `diarization_failed` (speaker identification failed for this recording). A 503 without a `code` also means the service is temporarily unavailable.
                            if ((int)__response.StatusCode == 503)
                            {
                                string? __content_503 = null;
                                global::System.Exception? __exception_503 = null;
                                global::FishAudio.ASRErrorEntity? __value_503 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_503 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_503 = __content_503 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_503, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_503 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_503 = __content_503 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_503, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_503 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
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
                            // Timed out connecting to the service. Retry with exponential backoff.
                            if ((int)__response.StatusCode == 504)
                            {
                                string? __content_504 = null;
                                global::System.Exception? __exception_504 = null;
                                global::FishAudio.ASRErrorEntity? __value_504 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_504 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_504 = __content_504 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_504, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_504 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_504 = __content_504 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_504, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_504 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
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
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessCreateAsrResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::FishAudio.ASRResponseEntity.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::FishAudio.AutoSDKHttpResponse<global::FishAudio.ASRResponseEntity>(
                                        statusCode: __response.StatusCode,
                                        headers: global::FishAudio.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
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
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    var __value = await global::FishAudio.ASRResponseEntity.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::FishAudio.AutoSDKHttpResponse<global::FishAudio.ASRResponseEntity>(
                                        statusCode: __response.StatusCode,
                                        headers: global::FishAudio.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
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

        /// <summary>
        /// Speech to Text<br/>
        /// Transcribe one audio file. Send the audio as `multipart/form-data` (a file<br/>
        /// upload) or `application/msgpack`, with the same field names in both;<br/>
        /// multipart values are text, MessagePack values are typed. The request is<br/>
        /// synchronous: the response arrives when the whole file has been transcribed.<br/>
        /// ## Select a model<br/>
        /// Choose the model with the `model` HTTP header, written exactly, in<br/>
        /// lowercase. A `model` field in the body is ignored.<br/>
        /// - `transcribe-2-pro`: default and recommended. Recordings up to 60 minutes,<br/>
        ///   with speaker markers, speaker turns and emotion and vocal-event cues.<br/>
        ///   Adds `text_format`, `verbatim` and `keyterms`, and passes your `language`<br/>
        ///   hint to the model.<br/>
        /// - `transcribe-1-pro`: the previous Pro model. Recordings up to 60 minutes,<br/>
        ///   with speaker markers, speaker turns and cues.<br/>
        /// - `transcribe-1`: retired on December 31, 2026.<br/>
        /// If the header is missing, set to `transcribe-1`, or not an exact match (for<br/>
        /// example `Transcribe-1-Pro` or `transcribe-2`), the request is served and<br/>
        /// billed as `transcribe-2-pro`, without an error. `text_format`, `verbatim`<br/>
        /// and `keyterms` apply only to `transcribe-2-pro`; `transcribe-1-pro` ignores<br/>
        /// them.<br/>
        /// ## Validation<br/>
        /// `tag_audio_events`, `diarize`, the speaker counts, `text_format`,<br/>
        /// `verbatim` and `keyterms` are validated strictly. In multipart forms, send<br/>
        /// each of them at most once, except `keyterms`, which is sent once per term.<br/>
        /// Any other value, a repeated field or a conflicting combination returns 400<br/>
        /// `invalid_parameter`.<br/>
        /// ## Limits<br/>
        /// Up to 60 minutes of audio per request with either Pro model (longer audio<br/>
        /// returns 400 `audio_too_long`). For long recordings, send compressed audio<br/>
        /// such as MP3, Opus or AAC; a request that is too large returns 413.<br/>
        /// Processing time grows with the length of the recording and can take<br/>
        /// several minutes, so set a generous client timeout. Send a whole<br/>
        /// conversation as one request: speaker labels are consistent only within one<br/>
        /// response. Each request holds one of your account's concurrent request<br/>
        /// slots until it is answered. Requests that return an error are not billed.<br/>
        /// See [Speech to Text](https://docs.fish.audio/api-reference/endpoint/openapi-v1/speech-to-text)<br/>
        /// for the full reference.
        /// </summary>
        /// <param name="model">
        /// Default Value: transcribe-2-pro
        /// </param>
        /// <param name="audio">
        /// The memory to send as the multipart 'audio' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="audioname">
        /// The recording, exactly one per request: a file part in a multipart form, or binary (`bin`) bytes in MessagePack. The format is detected from the contents, not the file name. Accepted formats are WAV, MP3, AAC (including M4A/MP4), FLAC, Ogg (Opus or Vorbis), WebM/Matroska and MOV (the first audio track of a video). AIFF, Core Audio Format, WMA, AMR, AC-3 and raw (headerless) PCM are not supported. Base64 audio in a JSON body is not supported either.
        /// </param>
        /// <param name="language">
        /// Optional language hint, such as `en`, `ja` or `es`. An empty multipart value counts as unset. With `transcribe-1-pro`, send a lowercase ISO 639-1 code: the language is detected automatically either way, and the hint does not force the transcript into it. `transcribe-2-pro` passes the hint to the model as guidance and takes ISO 639-1 and ISO 639-3 codes, English language names and locales such as `pt-BR`, in any letter case. A hint that model does not recognize, such as `auto`, is ignored without an error. Send the language that is actually spoken: a wrong hint can change the transcript.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="ignoreTimestamps">
        /// `true` (the default): no timestamps. `false`: return word-level `segments` and, with the Pro models, `speaker_turns`; timestamps add processing time. In multipart forms, any value other than `true` (case-insensitive), including `1` or an empty value, is read as `false`. In MessagePack, send a boolean.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="tagAudioEvents">
        /// Pro models only. `true` (the default): bracketed emotion and vocal-event cues such as `[laughter]` stay in `text` and in `speaker_turns`. `false`: the cues are removed. Timestamps, `duration` and billing do not change.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="diarize">
        /// Pro models only. `auto` (the default) or `true`: return `speaker_turns` when timestamps are requested, and speaker markers in `text`. `false`: omit `speaker_turns` and the speaker markers in `text`; the rest of the transcript does not change. In multipart forms, send `auto`, `true` or `false`, in any letter case; in MessagePack, a boolean or one of those lowercase strings.<br/>
        /// Default Value: auto
        /// </param>
        /// <param name="numSpeakers">
        /// Pro models only. The expected number of speakers. Cannot be combined with `min_speakers` or `max_speakers`, or sent with `diarize=false`. Speaker-count hints are best effort: they guide speaker identification on longer recordings and may have no effect on short ones. In multipart forms, digits only; in MessagePack, an integer, not a float or a string.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="minSpeakers">
        /// Pro models only. The lowest number of speakers to expect; must not exceed `max_speakers`. Cannot be sent with `diarize=false`. Best effort, as `num_speakers`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="maxSpeakers">
        /// Pro models only. The highest number of speakers to expect; must not be less than `min_speakers`. Cannot be sent with `diarize=false`. Best effort, as `num_speakers`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="textFormat">
        /// `transcribe-2-pro` only; `transcribe-1-pro` ignores it. How numbers, dates, times and amounts are written, for the whole recording. `written` (the default): in digits and symbols, such as `3:30` or `20%`. `spoken`: in words, as they were said, such as `twenty-five dollars`. With `keyterms`, `spoken` is not always followed; for spoken numbers, send the request without key terms. In multipart forms, any letter case.<br/>
        /// Default Value: written
        /// </param>
        /// <param name="verbatim">
        /// `transcribe-2-pro` only; `transcribe-1-pro` ignores it. `true` (the default): filler words, stutters, repetitions and false starts stay in the transcript. `false`: filler sounds, stutters, accidental repetitions and short false starts are left out; nothing is reworded, and meaningful words and short replies such as `Mm-hmm` stay. In multipart forms, `true` or `false` in any letter case; in MessagePack, a boolean.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="keyterms">
        /// `transcribe-2-pro` only; `transcribe-1-pro` ignores it. Up to 128 words or short phrases that may be spoken, such as names, products and technical terms, for the transcript to spell as you list them. List only terms likely to occur. In multipart forms, repeat the field once per term; in MessagePack, send an array of strings (`nil` or an empty array means none). Each term, once leading and trailing whitespace is removed and each run of whitespace inside it is read as one space, is at most 50 characters and 8 words; it cannot be empty, contain an ASCII comma, any of `\ &lt; &gt; [ ] { }`, or control and invisible formatting characters (the zero-width non-joiner and joiner aside), or start with `style:`, `format:`, `verbatim:`, `tags:`, `language hint:` or `glossary:` in any letter case. A term listed twice is used once; two that differ only in letter case or character width are refused. All the terms together must fit in the model's limit of 1024 tokens. A term that breaks a rule returns 400 `invalid_parameter`, naming its position (such as `keyterms[3]`). Key terms do not change the price.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/asr \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'model: transcribe-2-pro' \<br/>
        ///   --form 'audio=@interview.mp3' \<br/>
        ///   --form 'ignore_timestamps=false' \<br/>
        ///   --form 'num_speakers=2'
        /// </remarks>
        public async global::System.Threading.Tasks.Task<global::FishAudio.ASRResponseEntity> CreateAsrAsync(
            global::System.ReadOnlyMemory<byte> audio,
            string audioname,
            global::FishAudio.CreateAsrModel? model = default,
            string? language = default,
            bool? ignoreTimestamps = default,
            bool? tagAudioEvents = default,
            global::FishAudio.AnyOf<bool?, global::FishAudio.CreateAsrRequestDiarize?>? diarize = default,
            int? numSpeakers = default,
            int? minSpeakers = default,
            int? maxSpeakers = default,
            global::FishAudio.CreateAsrRequestTextFormat? textFormat = default,
            bool? verbatim = default,
            global::System.Collections.Generic.IList<string>? keyterms = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {


            var request = new global::FishAudio.CreateAsrRequest
            {
                Audio = global::System.Array.Empty<byte>(),
                Audioname = audioname,
                Language = language,
                IgnoreTimestamps = ignoreTimestamps,
                TagAudioEvents = tagAudioEvents,
                Diarize = diarize,
                NumSpeakers = numSpeakers,
                MinSpeakers = minSpeakers,
                MaxSpeakers = maxSpeakers,
                TextFormat = textFormat,
                Verbatim = verbatim,
                Keyterms = keyterms,
            };
            PrepareArguments(
                client: HttpClient);
            PrepareCreateAsrArguments(
                httpClient: HttpClient,
                model: ref model,
                request: request);


            var __authorizations = global::FishAudio.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_CreateAsrSecurityRequirements,
                operationName: "CreateAsrAsync");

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
                                path: "/v1/asr",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::FishAudio.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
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


                            var __httpRequestContent = new global::System.Net.Http.MultipartFormDataContent();
                            var __contentAudio = new global::FishAudio.AutoSDKReadOnlyMemoryContent(audio);
                            __contentAudio.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue(
                                request.Audioname is null
                                    ? "application/octet-stream"
                                    : (global::System.IO.Path.GetExtension(request.Audioname) ?? string.Empty).ToLowerInvariant() switch
                                    {
                                        ".aac" => "audio/aac",
                                        ".flac" => "audio/flac",
                                        ".gif" => "image/gif",
                                        ".jpeg" => "image/jpeg",
                                        ".jpg" => "image/jpeg",
                                        ".json" => "application/json",
                                        ".m4a" => "audio/mp4",
                                        ".mp3" => "audio/mpeg",
                                        ".mp4" => "video/mp4",
                                        ".mpeg" => "audio/mpeg",
                                        ".mpga" => "audio/mpeg",
                                        ".oga" => "audio/ogg",
                                        ".ogg" => "audio/ogg",
                                        ".opus" => "audio/ogg",
                                        ".pdf" => "application/pdf",
                                        ".png" => "image/png",
                                        ".txt" => "text/plain",
                                        ".wav" => "audio/wav",
                                        ".weba" => "audio/webm",
                                        ".webm" => "video/webm",
                                        ".webp" => "image/webp",
                                        _ => "application/octet-stream",
                                    });
                            __httpRequestContent.Add(
                                content: __contentAudio,
                                name: "\"audio\"",
                                fileName: request.Audioname != null ? $"\"{request.Audioname}\"" : string.Empty);
                            if (__contentAudio.Headers.ContentDisposition != null)
                            {
                                __contentAudio.Headers.ContentDisposition.FileNameStar = null;
                            }

                            if (request.Language != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.Language ?? string.Empty),
                                    name: "\"language\"");

                            }
                            if (request.IgnoreTimestamps != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.IgnoreTimestamps, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"ignore_timestamps\"");

                            }
                            if (request.TagAudioEvents != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.TagAudioEvents, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"tag_audio_events\"");

                            }
                            if (request.Diarize != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.Diarize.ToString() ?? string.Empty),
                                    name: "\"diarize\"");

                            }
                            if (request.NumSpeakers != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.NumSpeakers, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"num_speakers\"");

                            }
                            if (request.MinSpeakers != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.MinSpeakers, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"min_speakers\"");

                            }
                            if (request.MaxSpeakers != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.MaxSpeakers, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"max_speakers\"");

                            }
                            if (request.TextFormat != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.TextFormat).HasValue ? (request.TextFormat).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"text_format\"");

                            }
                            if (request.Verbatim != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.Verbatim, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"verbatim\"");

                            }
                            if (request.Keyterms != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.Keyterms.ToString() ?? string.Empty),
                                    name: "\"keyterms\"");

                            }

                            __httpRequest.Content = __httpRequestContent;

                global::FishAudio.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareCreateAsrRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    model: model,
                    request: request);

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
                                operationId: "createAsr",
                                methodName: "CreateAsrAsync",
                                pathTemplate: "\"/v1/asr\"",
                                httpMethod: "POST",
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
                                operationId: "createAsr",
                                methodName: "CreateAsrAsync",
                                pathTemplate: "\"/v1/asr\"",
                                httpMethod: "POST",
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
                                operationId: "createAsr",
                                methodName: "CreateAsrAsync",
                                pathTemplate: "\"/v1/asr\"",
                                httpMethod: "POST",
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
                ProcessCreateAsrResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::FishAudio.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "createAsr",
                                methodName: "CreateAsrAsync",
                                pathTemplate: "\"/v1/asr\"",
                                httpMethod: "POST",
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
                                operationId: "createAsr",
                                methodName: "CreateAsrAsync",
                                pathTemplate: "\"/v1/asr\"",
                                httpMethod: "POST",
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
                            // The request was refused; do not retry it unchanged. Pro model `code` values: `invalid_request` (the body could not be parsed, `audio` is missing, or more than one `audio` was sent), `invalid_parameter` (a parameter has a value it does not accept, or parameters conflict), `invalid_audio` (the audio could not be decoded, or the format is not supported, including base64 audio in a JSON body), `audio_too_long` (longer than 60 minutes), `audio_too_short` and, rarely, `upstream_rejected` (the request was rejected during transcription; this code can come with another 4xx status too). A 400 without a `code` means the request body could not be read.
                            if ((int)__response.StatusCode == 400)
                            {
                                string? __content_400 = null;
                                global::System.Exception? __exception_400 = null;
                                global::FishAudio.ASRErrorEntity? __value_400 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_400, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_400, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_400 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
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
                            // No permission -- see authorization schemes
                            if ((int)__response.StatusCode == 401)
                            {
                                string? __content_401 = null;
                                global::System.Exception? __exception_401 = null;
                                global::FishAudio.CreateAsrResponse? __value_401 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_401, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_401, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_401 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.CreateAsrResponse>.Create(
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
                            // No payment -- see charging schemes
                            if ((int)__response.StatusCode == 402)
                            {
                                string? __content_402 = null;
                                global::System.Exception? __exception_402 = null;
                                global::FishAudio.CreateAsrResponse? __value_402 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_402 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_402 = __content_402 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_402, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_402 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_402 = __content_402 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_402, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_402 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.CreateAsrResponse>.Create(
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
                            // Request forbidden -- authorization will not help
                            if ((int)__response.StatusCode == 403)
                            {
                                string? __content_403 = null;
                                global::System.Exception? __exception_403 = null;
                                global::FishAudio.CreateAsrResponse? __value_403 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_403, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_403, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.CreateAsrResponse>.Create(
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
                            // The request is too large (`request_too_large`). It may come from the network edge without a JSON body. Send long recordings as compressed audio, such as MP3, Opus or AAC.
                            if ((int)__response.StatusCode == 413)
                            {
                                string? __content_413 = null;
                                global::System.Exception? __exception_413 = null;
                                global::FishAudio.ASRErrorEntity? __value_413 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_413 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_413 = __content_413 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_413, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_413 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_413 = __content_413 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_413, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_413 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_413 is { Length: > 0 } ? __content_413 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_413,
                                    responseBody: __content_413,
                                    responseObject: __value_413,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Unsupported `Content-Type` (`unsupported_media_type`). Send `multipart/form-data` or `application/msgpack`.
                            if ((int)__response.StatusCode == 415)
                            {
                                string? __content_415 = null;
                                global::System.Exception? __exception_415 = null;
                                global::FishAudio.ASRErrorEntity? __value_415 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_415 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_415 = __content_415 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_415, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_415 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_415 = __content_415 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_415, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_415 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_415 is { Length: > 0 } ? __content_415 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_415,
                                    responseBody: __content_415,
                                    responseObject: __value_415,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Usually your account is at its concurrency limit; rarely `upstream_rejected`. No `Retry-After` header is sent: retry with exponential backoff.
                            if ((int)__response.StatusCode == 429)
                            {
                                string? __content_429 = null;
                                global::System.Exception? __exception_429 = null;
                                global::FishAudio.ASRErrorEntity? __value_429 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_429, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_429, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_429 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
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
                            // Internal error (`internal_error`). Retry with exponential backoff.
                            if ((int)__response.StatusCode == 500)
                            {
                                string? __content_500 = null;
                                global::System.Exception? __exception_500 = null;
                                global::FishAudio.ASRErrorEntity? __value_500 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_500 = __content_500 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_500, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_500 = __content_500 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_500, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_500 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_500 is { Length: > 0 } ? __content_500 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_500,
                                    responseBody: __content_500,
                                    responseObject: __value_500,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // The service could not be reached. Retry with exponential backoff.
                            if ((int)__response.StatusCode == 502)
                            {
                                string? __content_502 = null;
                                global::System.Exception? __exception_502 = null;
                                global::FishAudio.ASRErrorEntity? __value_502 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_502 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_502 = __content_502 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_502, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_502 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_502 = __content_502 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_502, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_502 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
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
                            // Temporarily unavailable; retry with exponential backoff. Pro model `code` values: `upstream_unavailable`, `upstream_timeout` (processing took too long), `excessive_repetition` (the transcription produced unusable repeated output) and `diarization_failed` (speaker identification failed for this recording). A 503 without a `code` also means the service is temporarily unavailable.
                            if ((int)__response.StatusCode == 503)
                            {
                                string? __content_503 = null;
                                global::System.Exception? __exception_503 = null;
                                global::FishAudio.ASRErrorEntity? __value_503 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_503 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_503 = __content_503 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_503, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_503 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_503 = __content_503 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_503, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_503 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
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
                            // Timed out connecting to the service. Retry with exponential backoff.
                            if ((int)__response.StatusCode == 504)
                            {
                                string? __content_504 = null;
                                global::System.Exception? __exception_504 = null;
                                global::FishAudio.ASRErrorEntity? __value_504 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_504 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_504 = __content_504 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_504, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_504 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_504 = __content_504 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_504, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_504 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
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
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessCreateAsrResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    return
                                        global::FishAudio.ASRResponseEntity.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                }
                                catch (global::System.Exception __ex)
                                {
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
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    return
                                        await global::FishAudio.ASRResponseEntity.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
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
        /// <summary>
        /// Speech to Text<br/>
        /// Transcribe one audio file. Send the audio as `multipart/form-data` (a file<br/>
        /// upload) or `application/msgpack`, with the same field names in both;<br/>
        /// multipart values are text, MessagePack values are typed. The request is<br/>
        /// synchronous: the response arrives when the whole file has been transcribed.<br/>
        /// ## Select a model<br/>
        /// Choose the model with the `model` HTTP header, written exactly, in<br/>
        /// lowercase. A `model` field in the body is ignored.<br/>
        /// - `transcribe-2-pro`: default and recommended. Recordings up to 60 minutes,<br/>
        ///   with speaker markers, speaker turns and emotion and vocal-event cues.<br/>
        ///   Adds `text_format`, `verbatim` and `keyterms`, and passes your `language`<br/>
        ///   hint to the model.<br/>
        /// - `transcribe-1-pro`: the previous Pro model. Recordings up to 60 minutes,<br/>
        ///   with speaker markers, speaker turns and cues.<br/>
        /// - `transcribe-1`: retired on December 31, 2026.<br/>
        /// If the header is missing, set to `transcribe-1`, or not an exact match (for<br/>
        /// example `Transcribe-1-Pro` or `transcribe-2`), the request is served and<br/>
        /// billed as `transcribe-2-pro`, without an error. `text_format`, `verbatim`<br/>
        /// and `keyterms` apply only to `transcribe-2-pro`; `transcribe-1-pro` ignores<br/>
        /// them.<br/>
        /// ## Validation<br/>
        /// `tag_audio_events`, `diarize`, the speaker counts, `text_format`,<br/>
        /// `verbatim` and `keyterms` are validated strictly. In multipart forms, send<br/>
        /// each of them at most once, except `keyterms`, which is sent once per term.<br/>
        /// Any other value, a repeated field or a conflicting combination returns 400<br/>
        /// `invalid_parameter`.<br/>
        /// ## Limits<br/>
        /// Up to 60 minutes of audio per request with either Pro model (longer audio<br/>
        /// returns 400 `audio_too_long`). For long recordings, send compressed audio<br/>
        /// such as MP3, Opus or AAC; a request that is too large returns 413.<br/>
        /// Processing time grows with the length of the recording and can take<br/>
        /// several minutes, so set a generous client timeout. Send a whole<br/>
        /// conversation as one request: speaker labels are consistent only within one<br/>
        /// response. Each request holds one of your account's concurrent request<br/>
        /// slots until it is answered. Requests that return an error are not billed.<br/>
        /// See [Speech to Text](https://docs.fish.audio/api-reference/endpoint/openapi-v1/speech-to-text)<br/>
        /// for the full reference.
        /// </summary>
        /// <param name="model">
        /// Default Value: transcribe-2-pro
        /// </param>
        /// <param name="audio">
        /// The sequence to send as the multipart 'audio' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="audioname">
        /// The recording, exactly one per request: a file part in a multipart form, or binary (`bin`) bytes in MessagePack. The format is detected from the contents, not the file name. Accepted formats are WAV, MP3, AAC (including M4A/MP4), FLAC, Ogg (Opus or Vorbis), WebM/Matroska and MOV (the first audio track of a video). AIFF, Core Audio Format, WMA, AMR, AC-3 and raw (headerless) PCM are not supported. Base64 audio in a JSON body is not supported either.
        /// </param>
        /// <param name="language">
        /// Optional language hint, such as `en`, `ja` or `es`. An empty multipart value counts as unset. With `transcribe-1-pro`, send a lowercase ISO 639-1 code: the language is detected automatically either way, and the hint does not force the transcript into it. `transcribe-2-pro` passes the hint to the model as guidance and takes ISO 639-1 and ISO 639-3 codes, English language names and locales such as `pt-BR`, in any letter case. A hint that model does not recognize, such as `auto`, is ignored without an error. Send the language that is actually spoken: a wrong hint can change the transcript.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="ignoreTimestamps">
        /// `true` (the default): no timestamps. `false`: return word-level `segments` and, with the Pro models, `speaker_turns`; timestamps add processing time. In multipart forms, any value other than `true` (case-insensitive), including `1` or an empty value, is read as `false`. In MessagePack, send a boolean.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="tagAudioEvents">
        /// Pro models only. `true` (the default): bracketed emotion and vocal-event cues such as `[laughter]` stay in `text` and in `speaker_turns`. `false`: the cues are removed. Timestamps, `duration` and billing do not change.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="diarize">
        /// Pro models only. `auto` (the default) or `true`: return `speaker_turns` when timestamps are requested, and speaker markers in `text`. `false`: omit `speaker_turns` and the speaker markers in `text`; the rest of the transcript does not change. In multipart forms, send `auto`, `true` or `false`, in any letter case; in MessagePack, a boolean or one of those lowercase strings.<br/>
        /// Default Value: auto
        /// </param>
        /// <param name="numSpeakers">
        /// Pro models only. The expected number of speakers. Cannot be combined with `min_speakers` or `max_speakers`, or sent with `diarize=false`. Speaker-count hints are best effort: they guide speaker identification on longer recordings and may have no effect on short ones. In multipart forms, digits only; in MessagePack, an integer, not a float or a string.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="minSpeakers">
        /// Pro models only. The lowest number of speakers to expect; must not exceed `max_speakers`. Cannot be sent with `diarize=false`. Best effort, as `num_speakers`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="maxSpeakers">
        /// Pro models only. The highest number of speakers to expect; must not be less than `min_speakers`. Cannot be sent with `diarize=false`. Best effort, as `num_speakers`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="textFormat">
        /// `transcribe-2-pro` only; `transcribe-1-pro` ignores it. How numbers, dates, times and amounts are written, for the whole recording. `written` (the default): in digits and symbols, such as `3:30` or `20%`. `spoken`: in words, as they were said, such as `twenty-five dollars`. With `keyterms`, `spoken` is not always followed; for spoken numbers, send the request without key terms. In multipart forms, any letter case.<br/>
        /// Default Value: written
        /// </param>
        /// <param name="verbatim">
        /// `transcribe-2-pro` only; `transcribe-1-pro` ignores it. `true` (the default): filler words, stutters, repetitions and false starts stay in the transcript. `false`: filler sounds, stutters, accidental repetitions and short false starts are left out; nothing is reworded, and meaningful words and short replies such as `Mm-hmm` stay. In multipart forms, `true` or `false` in any letter case; in MessagePack, a boolean.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="keyterms">
        /// `transcribe-2-pro` only; `transcribe-1-pro` ignores it. Up to 128 words or short phrases that may be spoken, such as names, products and technical terms, for the transcript to spell as you list them. List only terms likely to occur. In multipart forms, repeat the field once per term; in MessagePack, send an array of strings (`nil` or an empty array means none). Each term, once leading and trailing whitespace is removed and each run of whitespace inside it is read as one space, is at most 50 characters and 8 words; it cannot be empty, contain an ASCII comma, any of `\ &lt; &gt; [ ] { }`, or control and invisible formatting characters (the zero-width non-joiner and joiner aside), or start with `style:`, `format:`, `verbatim:`, `tags:`, `language hint:` or `glossary:` in any letter case. A term listed twice is used once; two that differ only in letter case or character width are refused. All the terms together must fit in the model's limit of 1024 tokens. A term that breaks a rule returns 400 `invalid_parameter`, naming its position (such as `keyterms[3]`). Key terms do not change the price.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::FishAudio.ApiException"></exception>
        /// <remarks>
        /// curl --request POST \<br/>
        ///   --url https://api.fish.audio/v1/asr \<br/>
        ///   --header 'Authorization: Bearer &lt;token&gt;' \<br/>
        ///   --header 'model: transcribe-2-pro' \<br/>
        ///   --form 'audio=@interview.mp3' \<br/>
        ///   --form 'ignore_timestamps=false' \<br/>
        ///   --form 'num_speakers=2'
        /// </remarks>
        public async global::System.Threading.Tasks.Task<global::FishAudio.ASRResponseEntity> CreateAsrAsync(
            global::System.Buffers.ReadOnlySequence<byte> audio,
            string audioname,
            global::FishAudio.CreateAsrModel? model = default,
            string? language = default,
            bool? ignoreTimestamps = default,
            bool? tagAudioEvents = default,
            global::FishAudio.AnyOf<bool?, global::FishAudio.CreateAsrRequestDiarize?>? diarize = default,
            int? numSpeakers = default,
            int? minSpeakers = default,
            int? maxSpeakers = default,
            global::FishAudio.CreateAsrRequestTextFormat? textFormat = default,
            bool? verbatim = default,
            global::System.Collections.Generic.IList<string>? keyterms = default,
            global::FishAudio.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {


            var request = new global::FishAudio.CreateAsrRequest
            {
                Audio = global::System.Array.Empty<byte>(),
                Audioname = audioname,
                Language = language,
                IgnoreTimestamps = ignoreTimestamps,
                TagAudioEvents = tagAudioEvents,
                Diarize = diarize,
                NumSpeakers = numSpeakers,
                MinSpeakers = minSpeakers,
                MaxSpeakers = maxSpeakers,
                TextFormat = textFormat,
                Verbatim = verbatim,
                Keyterms = keyterms,
            };
            PrepareArguments(
                client: HttpClient);
            PrepareCreateAsrArguments(
                httpClient: HttpClient,
                model: ref model,
                request: request);


            var __authorizations = global::FishAudio.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_CreateAsrSecurityRequirements,
                operationName: "CreateAsrAsync");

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
                                path: "/v1/asr",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::FishAudio.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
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


                            var __httpRequestContent = new global::System.Net.Http.MultipartFormDataContent();
                            var __contentAudio = new global::FishAudio.AutoSDKReadOnlySequenceContent(audio);
                            __contentAudio.Headers.ContentType = new global::System.Net.Http.Headers.MediaTypeHeaderValue(
                                request.Audioname is null
                                    ? "application/octet-stream"
                                    : (global::System.IO.Path.GetExtension(request.Audioname) ?? string.Empty).ToLowerInvariant() switch
                                    {
                                        ".aac" => "audio/aac",
                                        ".flac" => "audio/flac",
                                        ".gif" => "image/gif",
                                        ".jpeg" => "image/jpeg",
                                        ".jpg" => "image/jpeg",
                                        ".json" => "application/json",
                                        ".m4a" => "audio/mp4",
                                        ".mp3" => "audio/mpeg",
                                        ".mp4" => "video/mp4",
                                        ".mpeg" => "audio/mpeg",
                                        ".mpga" => "audio/mpeg",
                                        ".oga" => "audio/ogg",
                                        ".ogg" => "audio/ogg",
                                        ".opus" => "audio/ogg",
                                        ".pdf" => "application/pdf",
                                        ".png" => "image/png",
                                        ".txt" => "text/plain",
                                        ".wav" => "audio/wav",
                                        ".weba" => "audio/webm",
                                        ".webm" => "video/webm",
                                        ".webp" => "image/webp",
                                        _ => "application/octet-stream",
                                    });
                            __httpRequestContent.Add(
                                content: __contentAudio,
                                name: "\"audio\"",
                                fileName: request.Audioname != null ? $"\"{request.Audioname}\"" : string.Empty);
                            if (__contentAudio.Headers.ContentDisposition != null)
                            {
                                __contentAudio.Headers.ContentDisposition.FileNameStar = null;
                            }

                            if (request.Language != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.Language ?? string.Empty),
                                    name: "\"language\"");

                            }
                            if (request.IgnoreTimestamps != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.IgnoreTimestamps, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"ignore_timestamps\"");

                            }
                            if (request.TagAudioEvents != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.TagAudioEvents, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"tag_audio_events\"");

                            }
                            if (request.Diarize != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.Diarize.ToString() ?? string.Empty),
                                    name: "\"diarize\"");

                            }
                            if (request.NumSpeakers != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.NumSpeakers, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"num_speakers\"");

                            }
                            if (request.MinSpeakers != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.MinSpeakers, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"min_speakers\"");

                            }
                            if (request.MaxSpeakers != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(global::System.Convert.ToString(request.MaxSpeakers, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty),
                                    name: "\"max_speakers\"");

                            }
                            if (request.TextFormat != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((request.TextFormat).HasValue ? (request.TextFormat).GetValueOrDefault().ToValueString() : string.Empty),
                                    name: "\"text_format\"");

                            }
                            if (request.Verbatim != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent((global::System.Convert.ToString(request.Verbatim, global::System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty).ToLowerInvariant()),
                                    name: "\"verbatim\"");

                            }
                            if (request.Keyterms != default)
                            {

                                __httpRequestContent.Add(
                                    content: new global::System.Net.Http.StringContent(request.Keyterms.ToString() ?? string.Empty),
                                    name: "\"keyterms\"");

                            }

                            __httpRequest.Content = __httpRequestContent;

                global::FishAudio.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareCreateAsrRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    model: model,
                    request: request);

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
                                operationId: "createAsr",
                                methodName: "CreateAsrAsync",
                                pathTemplate: "\"/v1/asr\"",
                                httpMethod: "POST",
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
                                operationId: "createAsr",
                                methodName: "CreateAsrAsync",
                                pathTemplate: "\"/v1/asr\"",
                                httpMethod: "POST",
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
                                operationId: "createAsr",
                                methodName: "CreateAsrAsync",
                                pathTemplate: "\"/v1/asr\"",
                                httpMethod: "POST",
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
                ProcessCreateAsrResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::FishAudio.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::FishAudio.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "createAsr",
                                methodName: "CreateAsrAsync",
                                pathTemplate: "\"/v1/asr\"",
                                httpMethod: "POST",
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
                                operationId: "createAsr",
                                methodName: "CreateAsrAsync",
                                pathTemplate: "\"/v1/asr\"",
                                httpMethod: "POST",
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
                            // The request was refused; do not retry it unchanged. Pro model `code` values: `invalid_request` (the body could not be parsed, `audio` is missing, or more than one `audio` was sent), `invalid_parameter` (a parameter has a value it does not accept, or parameters conflict), `invalid_audio` (the audio could not be decoded, or the format is not supported, including base64 audio in a JSON body), `audio_too_long` (longer than 60 minutes), `audio_too_short` and, rarely, `upstream_rejected` (the request was rejected during transcription; this code can come with another 4xx status too). A 400 without a `code` means the request body could not be read.
                            if ((int)__response.StatusCode == 400)
                            {
                                string? __content_400 = null;
                                global::System.Exception? __exception_400 = null;
                                global::FishAudio.ASRErrorEntity? __value_400 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_400, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_400 = __content_400 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_400, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_400 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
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
                            // No permission -- see authorization schemes
                            if ((int)__response.StatusCode == 401)
                            {
                                string? __content_401 = null;
                                global::System.Exception? __exception_401 = null;
                                global::FishAudio.CreateAsrResponse? __value_401 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_401, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_401 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_401 = __content_401 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_401, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_401 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.CreateAsrResponse>.Create(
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
                            // No payment -- see charging schemes
                            if ((int)__response.StatusCode == 402)
                            {
                                string? __content_402 = null;
                                global::System.Exception? __exception_402 = null;
                                global::FishAudio.CreateAsrResponse? __value_402 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_402 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_402 = __content_402 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_402, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_402 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_402 = __content_402 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_402, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_402 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.CreateAsrResponse>.Create(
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
                            // Request forbidden -- authorization will not help
                            if ((int)__response.StatusCode == 403)
                            {
                                string? __content_403 = null;
                                global::System.Exception? __exception_403 = null;
                                global::FishAudio.CreateAsrResponse? __value_403 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_403, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_403 = __content_403 is not { Length: > 0 } ? null : global::FishAudio.CreateAsrResponse.FromJson(__content_403, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.CreateAsrResponse>.Create(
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
                            // The request is too large (`request_too_large`). It may come from the network edge without a JSON body. Send long recordings as compressed audio, such as MP3, Opus or AAC.
                            if ((int)__response.StatusCode == 413)
                            {
                                string? __content_413 = null;
                                global::System.Exception? __exception_413 = null;
                                global::FishAudio.ASRErrorEntity? __value_413 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_413 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_413 = __content_413 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_413, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_413 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_413 = __content_413 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_413, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_413 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_413 is { Length: > 0 } ? __content_413 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_413,
                                    responseBody: __content_413,
                                    responseObject: __value_413,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Unsupported `Content-Type` (`unsupported_media_type`). Send `multipart/form-data` or `application/msgpack`.
                            if ((int)__response.StatusCode == 415)
                            {
                                string? __content_415 = null;
                                global::System.Exception? __exception_415 = null;
                                global::FishAudio.ASRErrorEntity? __value_415 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_415 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_415 = __content_415 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_415, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_415 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_415 = __content_415 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_415, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_415 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_415 is { Length: > 0 } ? __content_415 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_415,
                                    responseBody: __content_415,
                                    responseObject: __value_415,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // Usually your account is at its concurrency limit; rarely `upstream_rejected`. No `Retry-After` header is sent: retry with exponential backoff.
                            if ((int)__response.StatusCode == 429)
                            {
                                string? __content_429 = null;
                                global::System.Exception? __exception_429 = null;
                                global::FishAudio.ASRErrorEntity? __value_429 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_429, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_429 = __content_429 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_429, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_429 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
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
                            // Internal error (`internal_error`). Retry with exponential backoff.
                            if ((int)__response.StatusCode == 500)
                            {
                                string? __content_500 = null;
                                global::System.Exception? __exception_500 = null;
                                global::FishAudio.ASRErrorEntity? __value_500 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_500 = __content_500 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_500, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_500 = __content_500 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_500, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_500 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_500 is { Length: > 0 } ? __content_500 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_500,
                                    responseBody: __content_500,
                                    responseObject: __value_500,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // The service could not be reached. Retry with exponential backoff.
                            if ((int)__response.StatusCode == 502)
                            {
                                string? __content_502 = null;
                                global::System.Exception? __exception_502 = null;
                                global::FishAudio.ASRErrorEntity? __value_502 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_502 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_502 = __content_502 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_502, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_502 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_502 = __content_502 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_502, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_502 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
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
                            // Temporarily unavailable; retry with exponential backoff. Pro model `code` values: `upstream_unavailable`, `upstream_timeout` (processing took too long), `excessive_repetition` (the transcription produced unusable repeated output) and `diarization_failed` (speaker identification failed for this recording). A 503 without a `code` also means the service is temporarily unavailable.
                            if ((int)__response.StatusCode == 503)
                            {
                                string? __content_503 = null;
                                global::System.Exception? __exception_503 = null;
                                global::FishAudio.ASRErrorEntity? __value_503 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_503 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_503 = __content_503 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_503, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_503 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_503 = __content_503 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_503, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_503 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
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
                            // Timed out connecting to the service. Retry with exponential backoff.
                            if ((int)__response.StatusCode == 504)
                            {
                                string? __content_504 = null;
                                global::System.Exception? __exception_504 = null;
                                global::FishAudio.ASRErrorEntity? __value_504 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_504 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_504 = __content_504 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_504, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_504 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_504 = __content_504 is not { Length: > 0 } ? null : global::FishAudio.ASRErrorEntity.FromJson(__content_504, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_504 = __ex;
                                }


                                throw global::FishAudio.ApiException<global::FishAudio.ASRErrorEntity>.Create(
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
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessCreateAsrResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    return
                                        global::FishAudio.ASRResponseEntity.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                }
                                catch (global::System.Exception __ex)
                                {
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
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    return
                                        await global::FishAudio.ASRResponseEntity.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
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