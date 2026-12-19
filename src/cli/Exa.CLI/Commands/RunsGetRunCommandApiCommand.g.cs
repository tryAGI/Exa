#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace Exa.CLI.Commands;

internal static partial class RunsGetRunCommandApiCommand
{
    private static Argument<string> Id { get; } = new(
        name: @"id")
    {
        Description = @"The monitor ID",
    };

    private static Argument<string> RunId { get; } = new(
        name: @"run-id")
    {
        Description = @"The run ID",
    };

    private static Option<int?> Limit { get; } = new(
        name: @"--limit")
    {
        Description = @"Maximum number of URL monitor results to return.",
    };

    private static Option<string?> Cursor { get; } = new(
        name: @"--cursor")
    {
        Description = @"The nextCursor from the same run and hasChange filter.",
    };

    private static Option<bool?> HasChange { get; } = CliRuntime.CreateNullableBoolOption(
        name: @"--has-change",
        description: @"Filter results by change status. Set to true for changed URLs only, or false for unchanged and errored URLs. Omit to return all results.");

                    private static string FormatResponse(ParseResult parseResult, global::Exa.OneOf<global::Exa.SearchMonitorRun, global::Exa.UrlMonitorRun> value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::Exa.OneOf<global::Exa.SearchMonitorRun, global::Exa.UrlMonitorRun> value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"get-run", @"Get a run
Retrieves a single run by its ID, including its output if the run is completed. For URL monitors, results are paginated (up to `limit`, default 25) with `hasMore` and `nextCursor`.");
                        command.Arguments.Add(Id);
                        command.Arguments.Add(RunId);
                        command.Options.Add(Limit);
                        command.Options.Add(Cursor);
                        command.Options.Add(HasChange);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var id = parseResult.GetRequiredValue(Id);
                        var runId = parseResult.GetRequiredValue(RunId);
                        var limit = parseResult.GetValue(Limit);
                        var cursor = parseResult.GetValue(Cursor);
                        var hasChange = parseResult.GetValue(HasChange);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Runs.GetRunAsync(
                                    id: id,
                                    runId: runId,
                                    limit: limit,
                                    cursor: cursor,
                                    hasChange: hasChange,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                await CliRuntime.WriteResponseAsync(
                                    parseResult,
                                    response,
                                    global::Exa.SourceGenerationContext.Default,
                                    FormatResponse,
                                    cancellationToken).ConfigureAwait(false);
            }, cancellationToken).ConfigureAwait(false));
        CustomizeCommand(ref command);
        return command;
    }
}