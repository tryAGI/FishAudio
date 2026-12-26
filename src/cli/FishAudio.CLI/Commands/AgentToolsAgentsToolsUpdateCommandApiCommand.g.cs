#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class AgentToolsAgentsToolsUpdateCommandApiCommand
{
    private static Argument<string> ToolId { get; } = new(
        name: @"tool-id")
    {
        Description = @"",
    };

    private static Option<string?> NameOption { get; } = new(
        name: @"--name")
    {
        Description = @"",
    };

    private static Option<string?> DescriptionOption { get; } = new(
        name: @"--description")
    {
        Description = @"",
    };

    private static Option<global::System.Collections.Generic.IList<global::FishAudio.AgentWebhookArgumentPayload>?> ArgumentsOption { get; } = new(
        name: @"--arguments")
    {
        Description = @"Older shape of `parameters`: each entry becomes a required string parameter. Mutually exclusive with `parameters` in one request. Reads return both, `arguments` being the string parameters of the schema.",
    };

    private static Option<object?> Parameters { get; } = new(
        name: @"--parameters")
    {
        Description = @"Call parameters as a JSON Schema object (draft 2020-12): `type: object` (filled in when omitted), `properties`, `required`. Standard meaning throughout: `required` means the key must be present, `type: [""string"", ""null""]` allows null, `minLength: 1` makes a string non-empty, `enum` and `pattern` constrain the value, `default` fills a key the model left out. Mutually exclusive with `arguments` in one request. A tool created with `parameters` starts in `parameter_mode: strict`.",
    };

    private static Option<global::FishAudio.PublicAgentToolUpdatePayloadParameterMode?> ParameterMode { get; } = new(
        name: @"--parameter-mode")
    {
        Description = @"Whether the agent runtime checks each call's arguments against `parameters` before running the tool. `legacy` (the default for tools created with `arguments`, and every tool from before this field existed): no check, the model's arguments run as sent. `strict` (the default for tools created with `parameters`): a call that does not satisfy the schema is refused and the model is told to ask the caller for the missing information, and the LLM provider's constrained decoding is turned on where the model supports it (OpenAI models and a custom OpenAI-compatible endpoint receive the tool with `strict: true`, Gemini on the platform's native channel runs validated function calling). Changing `parameters` never changes the mode, and the mode can be changed on its own.",
    };

    private static Option<global::FishAudio.PublicAgentToolUpdatePayloadMethod?> Method { get; } = new(
        name: @"--method")
    {
        Description = @"",
    };

    private static Option<string?> Url { get; } = new(
        name: @"--url")
    {
        Description = @"",
    };

    private static Option<string?> ContentType { get; } = new(
        name: @"--content-type")
    {
        Description = @"",
    };

    private static Option<string?> BodyTemplate { get; } = new(
        name: @"--body-template")
    {
        Description = @"Request body sent for non-GET calls. `{{argument}}`, `{{system.*}}` and custom session variable placeholders are filled in at call time; a missing or null value becomes empty, except outside a JSON string, as described next. When the body's content type is JSON (the default `application/json`, any `+json` type, or a `Content-Type` header saying so), a placeholder inside a JSON string, such as `{""note"": ""{{note}}""}`, is JSON-escaped, so quotes, backslashes and newlines in the value keep the body valid JSON. A placeholder outside a string, such as `{""count"": {{count}}}`, is inserted as is, so it can carry a number, boolean or object; when its value is missing or null it becomes `null`, as in `{""count"": null}`, so an optional parameter the agent leaves out keeps the body valid JSON; a template that is only one placeholder sends no body then. Other content types are filled in as is. The body is only this template: parameters are not added on their own. With an empty template a non-GET call sends no body, and a parameter that `url` and `headers` do not reference either never reaches the endpoint.",
    };

    private static Option<global::System.Collections.Generic.IList<global::FishAudio.PublicToolHeaderInput>?> Headers { get; } = new(
        name: @"--headers")
    {
        Description = @"Replaces the whole header list; a header left out is deleted. Send back what Get Tool returned, changed where you want: a write-only header read back with `value: null` keeps its stored value.",
    };

    private static Option<int?> TimeoutSeconds { get; } = new(
        name: @"--timeout-seconds")
    {
        Description = @"",
    };

    private static Option<global::FishAudio.PublicAgentToolUpdatePayloadErrorHandling?> ErrorHandling { get; } = new(
        name: @"--error-handling")
    {
        Description = @"",
    };

    private static Option<global::System.Collections.Generic.IList<global::FishAudio.AgentWebhookMockResponsePayload>?> MockResponses { get; } = new(
        name: @"--mock-responses")
    {
        Description = @"",
    };

    private static Option<bool?> ExpectsResponse { get; } = CliRuntime.CreateNullableBoolOption(
        name: @"--expects-response",
        description: @"");

    private static Option<global::FishAudio.PublicAgentToolUpdatePayloadExecutionMode?> ExecutionMode { get; } = new(
        name: @"--execution-mode")
    {
        Description = @"",
    };
    private static readonly AgentToolPreToolSpeechOptionSet PreToolSpeechOptions = AgentToolPreToolSpeechOptionSet.Create(@"pre-tool-speech");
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

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.AgentsToolsUpdateResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.AgentsToolsUpdateResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"agents-tools-update", @"Update Tool
Patch tool fields; omitted fields keep their value (null is rejected —
send an empty string to clear a text field). `headers` replaces the header
list wholesale, and a header left out is deleted. To change one header,
take the `headers` that Get Tool returned, change that one and send the
whole list back: write-only headers (credentials) come back with
`value: null`, and sending that null keeps the stored value, matched by
name (case-insensitive) and kind. To replace a credential give its new
value; to clear it send an empty string. Sending null for a header with
no stored value of that name and kind returns 422, as does null on a
header that is not write-only. Attached agents' drafts pick up the change
immediately; published versions stay frozen until re-published, except
for credential values: a new authorization_bearer / authorization_basic
value reaches published versions at their next session, as long as the
header keeps its name and kind. Calls already in progress keep the value
they started with.");
                        command.Arguments.Add(ToolId);
                        command.Options.Add(NameOption);
                        command.Options.Add(DescriptionOption);
                        command.Options.Add(ArgumentsOption);
                        command.Options.Add(Parameters);
                        command.Options.Add(ParameterMode);
                        command.Options.Add(Method);
                        command.Options.Add(Url);
                        command.Options.Add(ContentType);
                        command.Options.Add(BodyTemplate);
                        command.Options.Add(Headers);
                        command.Options.Add(TimeoutSeconds);
                        command.Options.Add(ErrorHandling);
                        command.Options.Add(MockResponses);
                        command.Options.Add(ExpectsResponse);
                        command.Options.Add(ExecutionMode);                        command.Options.Add(PreToolSpeechOptions.Mode);
                        command.Options.Add(PreToolSpeechOptions.Message);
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
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::FishAudio.PublicAgentToolUpdatePayload>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::FishAudio.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var toolId = parseResult.GetRequiredValue(ToolId);
                        var name = CliRuntime.WasSpecified(parseResult, NameOption) ? parseResult.GetValue(NameOption) : (__requestBase is { } __NameBaseValue ? __NameBaseValue.Name : default);
                        var description = CliRuntime.WasSpecified(parseResult, DescriptionOption) ? parseResult.GetValue(DescriptionOption) : (__requestBase is { } __DescriptionBaseValue ? __DescriptionBaseValue.Description : default);
                        var arguments = CliRuntime.WasSpecified(parseResult, ArgumentsOption) ? parseResult.GetValue(ArgumentsOption) : (__requestBase is { } __ArgumentsBaseValue ? __ArgumentsBaseValue.Arguments : default);
                        var parameters = CliRuntime.WasSpecified(parseResult, Parameters) ? parseResult.GetValue(Parameters) : (__requestBase is { } __ParametersBaseValue ? __ParametersBaseValue.Parameters : default);
                        var parameterMode = CliRuntime.WasSpecified(parseResult, ParameterMode) ? parseResult.GetValue(ParameterMode) : (__requestBase is { } __ParameterModeBaseValue ? __ParameterModeBaseValue.ParameterMode : default);
                        var method = CliRuntime.WasSpecified(parseResult, Method) ? parseResult.GetValue(Method) : (__requestBase is { } __MethodBaseValue ? __MethodBaseValue.Method : default);
                        var url = CliRuntime.WasSpecified(parseResult, Url) ? parseResult.GetValue(Url) : (__requestBase is { } __UrlBaseValue ? __UrlBaseValue.Url : default);
                        var contentType = CliRuntime.WasSpecified(parseResult, ContentType) ? parseResult.GetValue(ContentType) : (__requestBase is { } __ContentTypeBaseValue ? __ContentTypeBaseValue.ContentType : default);
                        var bodyTemplate = CliRuntime.WasSpecified(parseResult, BodyTemplate) ? parseResult.GetValue(BodyTemplate) : (__requestBase is { } __BodyTemplateBaseValue ? __BodyTemplateBaseValue.BodyTemplate : default);
                        var headers = CliRuntime.WasSpecified(parseResult, Headers) ? parseResult.GetValue(Headers) : (__requestBase is { } __HeadersBaseValue ? __HeadersBaseValue.Headers : default);
                        var timeoutSeconds = CliRuntime.WasSpecified(parseResult, TimeoutSeconds) ? parseResult.GetValue(TimeoutSeconds) : (__requestBase is { } __TimeoutSecondsBaseValue ? __TimeoutSecondsBaseValue.TimeoutSeconds : default);
                        var errorHandling = CliRuntime.WasSpecified(parseResult, ErrorHandling) ? parseResult.GetValue(ErrorHandling) : (__requestBase is { } __ErrorHandlingBaseValue ? __ErrorHandlingBaseValue.ErrorHandling : default);
                        var mockResponses = CliRuntime.WasSpecified(parseResult, MockResponses) ? parseResult.GetValue(MockResponses) : (__requestBase is { } __MockResponsesBaseValue ? __MockResponsesBaseValue.MockResponses : default);
                        var expectsResponse = CliRuntime.WasSpecified(parseResult, ExpectsResponse) ? parseResult.GetValue(ExpectsResponse) : (__requestBase is { } __ExpectsResponseBaseValue ? __ExpectsResponseBaseValue.ExpectsResponse : default);
                        var executionMode = CliRuntime.WasSpecified(parseResult, ExecutionMode) ? parseResult.GetValue(ExecutionMode) : (__requestBase is { } __ExecutionModeBaseValue ? __ExecutionModeBaseValue.ExecutionMode : default);

                        var __PreToolSpeechBase = __requestBase is { } __PreToolSpeechBaseValue ? __PreToolSpeechBaseValue.PreToolSpeech : default;                        var preToolSpeechMode = parseResult.GetValue(PreToolSpeechOptions.Mode);
                        var preToolSpeechMessage = CliRuntime.WasSpecified(parseResult, PreToolSpeechOptions.Message) ? parseResult.GetValue(PreToolSpeechOptions.Message) : (__PreToolSpeechBase is { } __PreToolSpeechmessageBaseValue ? __PreToolSpeechmessageBaseValue.Message : default);
                        var __PreToolSpeechSpecified = CliRuntime.WasSpecified(parseResult, PreToolSpeechOptions.Mode) || CliRuntime.WasSpecified(parseResult, PreToolSpeechOptions.Message);
                        var preToolSpeech =
                            __PreToolSpeechSpecified || __PreToolSpeechBase is not null
                                ? new global::FishAudio.AgentToolPreToolSpeech
                                {
	                                Mode = preToolSpeechMode!,
                                Message = preToolSpeechMessage,

                                }
                                : __PreToolSpeechBase;
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.AgentTools.AgentsToolsUpdateAsync(
                                    toolId: toolId,
                                    name: name,
                                    description: description,
                                    arguments: arguments,
                                    parameters: parameters,
                                    parameterMode: parameterMode,
                                    method: method,
                                    url: url,
                                    contentType: contentType,
                                    bodyTemplate: bodyTemplate,
                                    headers: headers,
                                    timeoutSeconds: timeoutSeconds,
                                    errorHandling: errorHandling,
                                    mockResponses: mockResponses,
                                    expectsResponse: expectsResponse,
                                    executionMode: executionMode,
                                    preToolSpeech: preToolSpeech,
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