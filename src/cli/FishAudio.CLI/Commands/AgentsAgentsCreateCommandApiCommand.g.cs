#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class AgentsAgentsCreateCommandApiCommand
{
    private static Argument<string> NameOption { get; } = new(
        name: @"name")
    {
        Description = @"",
    };

    private static Option<string?> ExpectedWorkspaceId { get; } = new(
        name: @"--expected-workspace-id")
    {
        Description = @"Guard creation against a changed default workspace. A mismatch returns 409 before writing.",
    };

    private static Option<string?> ImportId { get; } = new(
        name: @"--import-id")
    {
        Description = @"Optional random 32-character lowercase hex transfer ID. Reuse for retries. Only one agent can be created for this ID per team. Replays return 409. After a timeout, GET the first 32 hex digits of SHA-256 of the UTF-8 string agent-import-v1:{team_id}:{import_id} as the agent ID and verify the draft.",
    };

    private static Option<string?> DescriptionOption { get; } = new(
        name: @"--description")
    {
        Description = @"",
    };

    private static Option<global::FishAudio.PublicAgentCreateTemplate?> Template { get; } = new(
        name: @"--template")
    {
        Description = @"Start from a published template. The agent's config is laid in this order, each layer over the one before: the platform defaults, the template's `config` in `template.language`, then this request's `config` (a setting you send replaces the template's setting, a list replaces the whole list, `variables.defaults` replaces the whole map, and `llm.custom`, `llm.fallback` and `webhooks.conversation_init` are replaced whole; a `null` means what it means in the config PATCH, which is to leave the template's value except where the PATCH clears the setting). The field values in `template.fields` are written into `variables.defaults` last, key by key. The result goes through the same checks as a `config` sent without a template, before anything is created. The agent records `{key, version}` and returns it as `template`. The console's own rules (speaking language, engine, voice, opener mode, summary language) are not added: write them in `config`. The template's test cases are not created.",
    };

    private static Option<global::FishAudio.PublicAgentConfigPatchPayload?> Config { get; } = new(
        name: @"--config")
    {
        Description = @"Optional initial draft configuration, applied atop the platform defaults (and atop the template's config, when `template` is sent); one call provisions a fully configured agent.",
    };

    private static Option<global::FishAudio.AvatarVariant17?> Avatar { get; } = new(
        name: @"--avatar")
    {
        Description = @"Optional custom avatar for the agent: either a two-color gradient orb or an HTTPS image URL. Omit or send null for the default avatar.",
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

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.AgentsCreateResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.AgentsCreateResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"create", @"Create Agent
Create an agent, optionally with its full initial configuration inline —
one call provisions a ready-to-publish agent. The agent starts as a draft:
publish it before creating sessions with it.

Send `template` to start from a published template (see
`GET /v1/agent/templates`). The config is laid in this order, each layer
over the one before it, the way `PATCH /v1/agent/agents/{agent_id}/config`
applies a body: the platform defaults, the template's config in
`template.language` (`en` when omitted), then the `config` of this request.
A setting you send in `config` replaces the template's setting; a list
replaces the whole list; `variables.defaults` replaces the whole map; the
objects `llm.custom`, `llm.fallback` and `webhooks.conversation_init` are
replaced whole. The values in `template.fields` are then written into
`variables.defaults` one key at a time, over any default of the same name;
an optional field you leave out is written as an empty string, so its
`{{placeholder}}` renders as empty text instead of being read out as
written. The result goes through the same checks as a `config` sent
without a template, before anything is created. The agent records the
template's key and current version, which every read of the agent returns
as `template`.

A create that fails leaves no agent behind. Errors: 422 when the template
does not exist or is not published, has no content in the language (the
message lists the languages it has), when `fields` has a key the template
does not declare or leaves a required field out or blank, and when the
laid config is not valid. 409 when `template.version` is sent and is not
the template's current version (the message has the current one); only the
latest version is supported for now, and earlier versions will be
supported later.

The console adds a few rules of its own when it creates an agent from a
template: it sets `voice.speaking_language` and the summary language to
the conversation language, switches `voice.engine` to `fish_tts` for a
language Live 3 does not support, picks a voice for the language when the
template names none, sets `first_message_mode` to `fixed` when there is a
first message and no mode, and fills in `company_name`-like fields. This
endpoint does not: write what you want in `config`. For example, a
template used in `zh` without `voice.speaking_language` set in `config`
makes an agent that listens and speaks in the default `en`. The
template's test cases are not created either; take them from the template
and create them with `POST /v1/agent/tests`.");
                        command.Arguments.Add(NameOption);
                        command.Options.Add(ExpectedWorkspaceId);
                        command.Options.Add(ImportId);
                        command.Options.Add(DescriptionOption);
                        command.Options.Add(Template);
                        command.Options.Add(Config);
                        command.Options.Add(Avatar);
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
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::FishAudio.PublicAgentCreatePayload>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::FishAudio.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var name = parseResult.GetRequiredValue(NameOption);
                        var expectedWorkspaceId = CliRuntime.WasSpecified(parseResult, ExpectedWorkspaceId) ? parseResult.GetValue(ExpectedWorkspaceId) : (__requestBase is { } __ExpectedWorkspaceIdBaseValue ? __ExpectedWorkspaceIdBaseValue.ExpectedWorkspaceId : default);
                        var importId = CliRuntime.WasSpecified(parseResult, ImportId) ? parseResult.GetValue(ImportId) : (__requestBase is { } __ImportIdBaseValue ? __ImportIdBaseValue.ImportId : default);
                        var description = CliRuntime.WasSpecified(parseResult, DescriptionOption) ? parseResult.GetValue(DescriptionOption) : (__requestBase is { } __DescriptionBaseValue ? __DescriptionBaseValue.Description : default);
                        var template = CliRuntime.WasSpecified(parseResult, Template) ? parseResult.GetValue(Template) : (__requestBase is { } __TemplateBaseValue ? __TemplateBaseValue.Template : default);
                        var config = CliRuntime.WasSpecified(parseResult, Config) ? parseResult.GetValue(Config) : (__requestBase is { } __ConfigBaseValue ? __ConfigBaseValue.Config : default);
                        var avatar = CliRuntime.WasSpecified(parseResult, Avatar) ? parseResult.GetValue(Avatar) : (__requestBase is { } __AvatarBaseValue ? __AvatarBaseValue.Avatar : default);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Agents.AgentsCreateAsync(
                                    name: name,
                                    expectedWorkspaceId: expectedWorkspaceId,
                                    importId: importId,
                                    description: description,
                                    template: template,
                                    config: config,
                                    avatar: avatar,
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