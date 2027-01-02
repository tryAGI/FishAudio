#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class KnowledgeSourcesAgentsKnowledgeSourcesUpdateCommandApiCommand
{
    private static Argument<string> SourceId { get; } = new(
        name: @"source-id")
    {
        Description = @"",
    };

    private static Option<byte[]?> Source { get; } = new(
        name: @"--source")
    {
        Description = @"",
    };

    private static Option<string?> Sourcename { get; } = new(
        name: @"--sourcename")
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

    private static Option<string?> RefreshFrequency { get; } = new(
        name: @"--refresh-frequency")
    {
        Description = @"Change how often the web page is read again by itself: `off`, `daily` or `weekly`. The next read is counted from now, and a refresh that was paused after failed reads starts again. Omit to leave it as it is. Any value but `off` for a source made from a file returns 400.",
    };

    private static Option<string?> FolderId { get; } = new(
        name: @"--folder-id")
    {
        Description = @"Move the source into this knowledge folder, which must be in the source's own workspace. `root` (or an empty value) takes it out of its folder; omit to leave it where it is. Moving never creates a new revision. 404 if the folder does not exist there. A private knowledge source cannot be moved into a folder (400); `root` is accepted.",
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

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.AgentsKnowledgeSourcesUpdateResponse value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.AgentsKnowledgeSourcesUpdateResponse value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"agents-knowledge-sources-update", @"Update Knowledge Source
Rename the source and/or replace its content by uploading a new file in
`source` (multipart). Replacing content increments `revision_number` while
the id stays stable, and every attached agent's draft picks it up
immediately; published versions pin the revision they were published with,
so republish each affected agent to put the new content live — that
two-step (sync content, republish) is the nightly content-sync recipe.
Send `folder_id` to move the source into a knowledge folder, or
`folder_id=root` to take it out of its folder; a move alone does not create
a revision. Works the same for a private knowledge source, except that it
cannot be put in a folder. Uploading the bytes the current revision already
holds does not create a new revision.

A source imported from a web page (`source_url` is set) can be renamed and
moved, but not given a file: sending `source` returns 400. Its content
changes through Refresh Knowledge Source, or by itself when
`refresh_frequency` is `daily` or `weekly`.");
                        command.Arguments.Add(SourceId);
                        command.Options.Add(Source);
                        command.Options.Add(Sourcename);
                        command.Options.Add(NameOption);
                        command.Options.Add(DescriptionOption);
                        command.Options.Add(RefreshFrequency);
                        command.Options.Add(FolderId);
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
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::FishAudio.AgentsKnowledgeSourcesUpdateRequest>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::FishAudio.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var sourceId = parseResult.GetRequiredValue(SourceId);
                        var source = CliRuntime.WasSpecified(parseResult, Source) ? parseResult.GetValue(Source) : (__requestBase is { } __SourceBaseValue ? __SourceBaseValue.Source : default);
                        var sourcename = CliRuntime.WasSpecified(parseResult, Sourcename) ? parseResult.GetValue(Sourcename) : (__requestBase is { } __SourcenameBaseValue ? __SourcenameBaseValue.Sourcename : default);
                        var name = CliRuntime.WasSpecified(parseResult, NameOption) ? parseResult.GetValue(NameOption) : (__requestBase is { } __NameBaseValue ? __NameBaseValue.Name : default);
                        var description = CliRuntime.WasSpecified(parseResult, DescriptionOption) ? parseResult.GetValue(DescriptionOption) : (__requestBase is { } __DescriptionBaseValue ? __DescriptionBaseValue.Description : default);
                        var refreshFrequency = CliRuntime.WasSpecified(parseResult, RefreshFrequency) ? parseResult.GetValue(RefreshFrequency) : (__requestBase is { } __RefreshFrequencyBaseValue ? __RefreshFrequencyBaseValue.RefreshFrequency : default);
                        var folderId = CliRuntime.WasSpecified(parseResult, FolderId) ? parseResult.GetValue(FolderId) : (__requestBase is { } __FolderIdBaseValue ? __FolderIdBaseValue.FolderId : default);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.KnowledgeSources.AgentsKnowledgeSourcesUpdateAsync(
                                    sourceId: sourceId,
                                    source: source,
                                    sourcename: sourcename,
                                    name: name,
                                    description: description,
                                    refreshFrequency: refreshFrequency,
                                    folderId: folderId,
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