#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class KnowledgeSourcesAgentsKnowledgeSourcesCreateCommandApiCommand
{
    private static Option<byte[]> Source { get; } = new(
        name: @"--source")
    {
        Description = @"",
        Required = true,
    };

    private static Option<string> Sourcename { get; } = new(
        name: @"--sourcename")
    {
        Description = @"",
        Required = true,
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

    private static Option<string?> FolderId { get; } = new(
        name: @"--folder-id")
    {
        Description = @"If you pass `agent_id`, passing a folder ID returns 400. Omit `folder_id`, pass `root`, or pass an empty string to leave the source outside any folder. For a shared source, you can pass a folder ID from your default workspace. If the folder does not exist there, the request returns 404.",
    };

    private static Option<string?> AgentId { get; } = new(
        name: @"--agent-id")
    {
        Description = @"Create the source as a private knowledge source of this agent, in the agent's own workspace: it is appended to the agent's draft `knowledge_base.knowledge_source_ids` and the draft's `knowledge_base.enabled` is turned on. It reaches the live agent only after the next publish. 404 if the agent does not exist in your team; 400 if the draft already holds the maximum of 100 knowledge sources (nothing is created). Omit it to create a shared knowledge source in your default workspace.",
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

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.AgentsKnowledgeSourcesCreateResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.AgentsKnowledgeSourcesCreateResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"agents-knowledge-sources-create", @"Create Knowledge Source
Upload a plain-text or Markdown file (UTF-8, up to 1 MB) as a knowledge
source. Send `multipart/form-data` with the file in `source`; `name`
defaults to the file name.

Without `agent_id` it creates a shared knowledge source: send `folder_id`
to put it in a knowledge folder (otherwise it is created outside any
folder; `folder_id=root` says so explicitly), and attach it to agents via
the agent config's `knowledge_base.knowledge_source_ids`.

With `agent_id` it creates a private knowledge source of that agent and
mounts it on the agent's draft, so there is nothing to attach afterwards;
publish the agent to put it live. Private sources cannot go in a folder.
Omit `folder_id`, pass `root`, or pass an empty string.");
                        command.Options.Add(Source);
                        command.Options.Add(Sourcename);
                        command.Options.Add(NameOption);
                        command.Options.Add(DescriptionOption);
                        command.Options.Add(FolderId);
                        command.Options.Add(AgentId);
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
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::FishAudio.AgentsKnowledgeSourcesCreateRequest>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::FishAudio.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var source = parseResult.GetRequiredValue(Source);
                        var sourcename = parseResult.GetRequiredValue(Sourcename);
                        var name = CliRuntime.WasSpecified(parseResult, NameOption) ? parseResult.GetValue(NameOption) : (__requestBase is { } __NameBaseValue ? __NameBaseValue.Name : default);
                        var description = CliRuntime.WasSpecified(parseResult, DescriptionOption) ? parseResult.GetValue(DescriptionOption) : (__requestBase is { } __DescriptionBaseValue ? __DescriptionBaseValue.Description : default);
                        var folderId = CliRuntime.WasSpecified(parseResult, FolderId) ? parseResult.GetValue(FolderId) : (__requestBase is { } __FolderIdBaseValue ? __FolderIdBaseValue.FolderId : default);
                        var agentId = CliRuntime.WasSpecified(parseResult, AgentId) ? parseResult.GetValue(AgentId) : (__requestBase is { } __AgentIdBaseValue ? __AgentIdBaseValue.AgentId : default);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.KnowledgeSources.AgentsKnowledgeSourcesCreateAsync(
                                    source: source,
                                    sourcename: sourcename,
                                    name: name,
                                    description: description,
                                    folderId: folderId,
                                    agentId: agentId,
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