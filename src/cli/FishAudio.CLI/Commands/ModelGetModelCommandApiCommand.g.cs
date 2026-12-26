#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class ModelGetModelCommandApiCommand
{
    private static Option<int?> PageSize { get; } = new(
        name: @"--page-size")
    {
        Description = @"Page size",
    };

    private static Option<int?> PageNumber { get; } = new(
        name: @"--page-number")
    {
        Description = @"Page number",
    };

    private static Option<string?> Title { get; } = new(
        name: @"--title")
    {
        Description = @"Search term. Matches the voice title, description and tags; with self, the title only.",
    };

    private static Option<global::FishAudio.AnyOf<global::System.Collections.Generic.IList<string>, string>?> Tag { get; } = new(
        name: @"--tag")
    {
        Description = @"Tag to filter models",
    };

    private static Option<bool?> Self { get; } = CliRuntime.CreateNullableBoolOption(
        name: @"--self",
        description: @"If True, return models owned by the active workspace");

    private static Option<string?> AuthorId { get; } = new(
        name: @"--author-id")
    {
        Description = @"Author ID to filter public models; ignored if self is True",
    };

    private static Option<global::FishAudio.AnyOf<global::System.Collections.Generic.IList<string>, string>?> Language { get; } = new(
        name: @"--language")
    {
        Description = @"Language to filter models. Repeatable; a voice in any of the given languages is returned.",
    };

    private static Option<global::FishAudio.AnyOf<global::System.Collections.Generic.IList<string>, string>?> TitleLanguage { get; } = new(
        name: @"--title-language")
    {
        Description = @"Title language to filter models",
    };

    private static Option<global::FishAudio.GetModelVisibility?> Visibility { get; } = new(
        name: @"--visibility")
    {
        Description = @"Visibility to filter workspace models; ignored unless self is True",
    };

    private static Option<bool?> Licensed { get; } = CliRuntime.CreateNullableBoolOption(
        name: @"--licensed",
        description: @"If True, only voices licensed by Fish Audio (rights secured from the voice owner) are returned; ignored if self is True");

    private static Option<global::FishAudio.AnyOf<global::System.Collections.Generic.IList<global::FishAudio.GetModelSourceItem>, global::FishAudio.GetModelSource2?>?> Source { get; } = new(
        name: @"--source")
    {
        Description = @"Filter by how a voice was made: pvc (professional voice clone), licensed, voice_design (AI-designed from a text description), or normal (everything else). Repeatable; a voice matching any value is returned. Combines with the other filters; ignored if self is True. With the default sort_by=score and no title, the results are the 200 top-ranked matches; sort by created_at or task_count to page past them.",
    };

    private static Option<global::FishAudio.GetModelSortBy?> SortBy { get; } = new(
        name: @"--sort-by")
    {
        Description = @"",
    };

                    private static string FormatResponse(ParseResult parseResult, global::FishAudio.GetModelResponse4 value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::FishAudio.GetModelResponse4 value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"get-model", @"List Models");
                        command.Options.Add(PageSize);
                        command.Options.Add(PageNumber);
                        command.Options.Add(Title);
                        command.Options.Add(Tag);
                        command.Options.Add(Self);
                        command.Options.Add(AuthorId);
                        command.Options.Add(Language);
                        command.Options.Add(TitleLanguage);
                        command.Options.Add(Visibility);
                        command.Options.Add(Licensed);
                        command.Options.Add(Source);
                        command.Options.Add(SortBy);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var pageSize = parseResult.GetValue(PageSize);
                        var pageNumber = parseResult.GetValue(PageNumber);
                        var title = parseResult.GetValue(Title);
                        var tag = parseResult.GetValue(Tag);
                        var self = parseResult.GetValue(Self);
                        var authorId = parseResult.GetValue(AuthorId);
                        var language = parseResult.GetValue(Language);
                        var titleLanguage = parseResult.GetValue(TitleLanguage);
                        var visibility = parseResult.GetValue(Visibility);
                        var licensed = parseResult.GetValue(Licensed);
                        var source = parseResult.GetValue(Source);
                        var sortBy = parseResult.GetValue(SortBy);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Model.GetModelAsync(
                                    pageSize: pageSize,
                                    pageNumber: pageNumber,
                                    title: title,
                                    tag: tag,
                                    self: self,
                                    authorId: authorId,
                                    language: language,
                                    titleLanguage: titleLanguage,
                                    visibility: visibility,
                                    licensed: licensed,
                                    source: source,
                                    sortBy: sortBy,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                if (!await CliRuntime.TryWriteOutputDirectoryAsync(
                                        parseResult,
                                        response,
                                        global::FishAudio.SourceGenerationContext.Default,
                                        @"Items",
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