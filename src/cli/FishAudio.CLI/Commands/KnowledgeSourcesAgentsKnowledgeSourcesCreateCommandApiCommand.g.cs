#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class KnowledgeSourcesAgentsKnowledgeSourcesCreateCommandApiCommand
{
    private static Option<byte[]?> Source { get; } = new(
        name: @"--source")
    {
        Description = @"The file to import: plain text or Markdown, UTF-8, up to 1 MB. Send this or `url`, not both (422).",
    };

    private static Option<string?> Sourcename { get; } = new(
        name: @"--sourcename")
    {
        Description = @"The file to import: plain text or Markdown, UTF-8, up to 1 MB. Send this or `url`, not both (422).",
    };

    private static Option<string?> Url { get; } = new(
        name: @"--url")
    {
        Description = @"The address of a public web page to import instead of a file. The page is fetched once, now, and its text is stored as the source's content: headings, lists and tables are kept, scripts are not run. An address without a scheme is read as https. Send this or `source`, not both (422). 400 with the reason when the page cannot be imported: it cannot be reached, needs a sign-in, is not a web page, its robots.txt does not allow `FishAudioBot`, it has almost no text without JavaScript, or its text is over 1 MB.",
    };

    private static Option<string?> RefreshFrequency { get; } = new(
        name: @"--refresh-frequency")
    {
        Description = @"How often the web page is read again by itself: `off` (the default), `daily` or `weekly`. Only for a source imported with `url`; any value but `off` with a file returns 400. While it is `daily` or `weekly`, sessions use the source's newest text without the agent being published again.",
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

Or import a public web page: send its address in `url` instead of a file.
The page is fetched during the request and its text becomes the source's
content; `name` defaults to the page's title, and `source_url` keeps the
address. Send `refresh_frequency` (`daily` or `weekly`) to have the page
read again by itself; without it the source changes only when Refresh
Knowledge Source is called. Page imports and refreshes together are
limited to 120 a minute per team (429).

A web page is imported once per place: the shared sources of a workspace
are one place, and the private sources of each agent another. Importing
an address whose page is already a source there returns 409 with
`reason: knowledge_source_url_exists` and the existing source's id in
`knowledge_source_id`, and nothing is created; call Refresh Knowledge Source on
that source to read the page again. Two addresses are one page when they
differ only in `http`/`https`, a slash at the end, the `#` fragment,
tracking parameters (`utm_*`, `gclid`, `fbclid` and the like), or
capitals in the host name.

To import a whole website, call this once per page, a second or so apart.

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
                        command.Options.Add(Url);
                        command.Options.Add(RefreshFrequency);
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
                        var source = CliRuntime.WasSpecified(parseResult, Source) ? parseResult.GetValue(Source) : (__requestBase is { } __SourceBaseValue ? __SourceBaseValue.Source : default);
                        var sourcename = CliRuntime.WasSpecified(parseResult, Sourcename) ? parseResult.GetValue(Sourcename) : (__requestBase is { } __SourcenameBaseValue ? __SourcenameBaseValue.Sourcename : default);
                        var url = CliRuntime.WasSpecified(parseResult, Url) ? parseResult.GetValue(Url) : (__requestBase is { } __UrlBaseValue ? __UrlBaseValue.Url : default);
                        var refreshFrequency = CliRuntime.WasSpecified(parseResult, RefreshFrequency) ? parseResult.GetValue(RefreshFrequency) : (__requestBase is { } __RefreshFrequencyBaseValue ? __RefreshFrequencyBaseValue.RefreshFrequency : default);
                        var name = CliRuntime.WasSpecified(parseResult, NameOption) ? parseResult.GetValue(NameOption) : (__requestBase is { } __NameBaseValue ? __NameBaseValue.Name : default);
                        var description = CliRuntime.WasSpecified(parseResult, DescriptionOption) ? parseResult.GetValue(DescriptionOption) : (__requestBase is { } __DescriptionBaseValue ? __DescriptionBaseValue.Description : default);
                        var folderId = CliRuntime.WasSpecified(parseResult, FolderId) ? parseResult.GetValue(FolderId) : (__requestBase is { } __FolderIdBaseValue ? __FolderIdBaseValue.FolderId : default);
                        var agentId = CliRuntime.WasSpecified(parseResult, AgentId) ? parseResult.GetValue(AgentId) : (__requestBase is { } __AgentIdBaseValue ? __AgentIdBaseValue.AgentId : default);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.KnowledgeSources.AgentsKnowledgeSourcesCreateAsync(
                                    source: source,
                                    sourcename: sourcename,
                                    url: url,
                                    refreshFrequency: refreshFrequency,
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