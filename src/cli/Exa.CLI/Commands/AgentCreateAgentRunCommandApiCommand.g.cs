#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace Exa.CLI.Commands;

internal static partial class AgentCreateAgentRunCommandApiCommand
{
    private static Option<global::Exa.CreateAgentRunAccept?> Accept { get; } = new(
        name: @"--accept")
    {
        Description = @"Set to `text/event-stream` to receive server-sent events.",
    };

    private static Option<string?> ExaBeta { get; } = new(
        name: @"--exa-beta")
    {
        Description = @"Comma-separated beta feature tokens for opting into experimental features.",
    };

    private static Option<global::Exa.CreateAgentRunRequestInput?> InputOption { get; } = new(
        name: @"--input")
    {
        Description = @"Records to process and records or entities to exclude from the answer.",
    };

    private static Option<global::System.Collections.Generic.Dictionary<string, global::Exa.JsonValue?>?> OutputSchema { get; } = new(
        name: @"--output-schema")
    {
        Description = @"",
    };

    private static Option<global::System.Collections.Generic.Dictionary<string, string>?> Metadata { get; } = new(
        name: @"--metadata")
    {
        Description = @"Caller-provided metadata stored with the run.",
    };

    private static Option<global::System.Collections.Generic.IList<global::Exa.AgentDataSource>?> DataSources { get; } = new(
        name: @"--data-sources")
    {
        Description = @"Exa Connect data providers to enable for the run. Each entry enables all of that provider's tools.",
    };
    private static readonly CreateAgentRunRequestOptionSet CreateAgentRunRequestOptionSetOptions = CreateAgentRunRequestOptionSet.Create();

    private static readonly AgentBudgetOptionSet BudgetOptions = AgentBudgetOptionSet.Create(@"budget");
      private static Option<string?> RequestInput { get; } = new(@"--request-input")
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
      private static Option<bool> Wait { get; } = new("--wait")
      {
          Description = "Poll the generated wait helper until the resource reaches a terminal state.",
      };

      private static Option<string> PollInterval { get; } = new("--poll-interval")
      {
          Description = "Polling interval, for example 250ms, 2s, 30m, or 01:00:00.",
          DefaultValueFactory = _ => "2s",
      };

      private static Option<string> WaitTimeout { get; } = new("--wait-timeout")
      {
          Description = "Maximum time to wait before timing out, for example 30m or 00:30:00.",
          DefaultValueFactory = _ => "30m",
      };

                    private static string FormatResponse(ParseResult parseResult, global::Exa.AgentRun value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::Exa.AgentRun value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"create-agent-run", @"Create a run
Create an asynchronous Agent run. By default, the API returns the run object immediately. Set `Accept: text/event-stream` to stream run lifecycle events until the run reaches a terminal status.");
                        command.Options.Add(Accept);
                        command.Options.Add(ExaBeta);
                        command.Options.Add(InputOption);
                        command.Options.Add(OutputSchema);
                        command.Options.Add(Metadata);
                        command.Options.Add(DataSources);                        command.Options.Add(CreateAgentRunRequestOptionSetOptions.Query);
                        command.Options.Add(CreateAgentRunRequestOptionSetOptions.SystemPrompt);
                        command.Options.Add(CreateAgentRunRequestOptionSetOptions.Effort);
                        command.Options.Add(CreateAgentRunRequestOptionSetOptions.PreviousRunId);
                        command.Options.Add(CreateAgentRunRequestOptionSetOptions.UserIdentifier);
                        command.Options.Add(CreateAgentRunRequestOptionSetOptions.Browse);                        command.Options.Add(BudgetOptions.MaxCostDollars);
                        command.Options.Add(BudgetOptions.MaxDurationSeconds);
          command.Options.Add(RequestInput);
          command.Options.Add(RequestJson);
          command.Options.Add(RequestFile);
          command.Validators.Add(result =>
          {
              var hasInput = result.GetResult(RequestInput) is not null;
              var hasRequestJson = result.GetResult(RequestJson) is not null;
              var hasRequestFile = result.GetResult(RequestFile) is not null;
              var specifiedCount = (hasInput ? 1 : 0) + (hasRequestJson ? 1 : 0) + (hasRequestFile ? 1 : 0);
              if (specifiedCount > 1)
              {
                  result.AddError(@"Specify at most one of --request-input, --request-json, or --request-file.");
              }
          });
          command.Options.Add(Wait);
          command.Options.Add(PollInterval);
          command.Options.Add(WaitTimeout);
        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::Exa.CreateAgentRunRequest>(
                            parseResult,
                            RequestInput,
                            RequestJson,
                            RequestFile,
                            global::Exa.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var accept = parseResult.GetValue(Accept);
                        var exaBeta = parseResult.GetValue(ExaBeta);
                        var input = CliRuntime.WasSpecified(parseResult, InputOption) ? parseResult.GetValue(InputOption) : (__requestBase is { } __InputBaseValue ? __InputBaseValue.Input : default);
                        var outputSchema = CliRuntime.WasSpecified(parseResult, OutputSchema) ? parseResult.GetValue(OutputSchema) : (__requestBase is { } __OutputSchemaBaseValue ? __OutputSchemaBaseValue.OutputSchema : default);
                        var metadata = CliRuntime.WasSpecified(parseResult, Metadata) ? parseResult.GetValue(Metadata) : (__requestBase is { } __MetadataBaseValue ? __MetadataBaseValue.Metadata : default);
                        var dataSources = CliRuntime.WasSpecified(parseResult, DataSources) ? parseResult.GetValue(DataSources) : (__requestBase is { } __DataSourcesBaseValue ? __DataSourcesBaseValue.DataSources : default);                        var query = parseResult.GetRequiredValue(CreateAgentRunRequestOptionSetOptions.Query);
                        var systemPrompt = CliRuntime.WasSpecified(parseResult, CreateAgentRunRequestOptionSetOptions.SystemPrompt) ? parseResult.GetValue(CreateAgentRunRequestOptionSetOptions.SystemPrompt) : (__requestBase is { } __SystemPromptBaseValue ? __SystemPromptBaseValue.SystemPrompt : default);
                        var effort = CliRuntime.WasSpecified(parseResult, CreateAgentRunRequestOptionSetOptions.Effort) ? parseResult.GetValue(CreateAgentRunRequestOptionSetOptions.Effort) : (__requestBase is { } __EffortBaseValue ? __EffortBaseValue.Effort : default);
                        var previousRunId = CliRuntime.WasSpecified(parseResult, CreateAgentRunRequestOptionSetOptions.PreviousRunId) ? parseResult.GetValue(CreateAgentRunRequestOptionSetOptions.PreviousRunId) : (__requestBase is { } __PreviousRunIdBaseValue ? __PreviousRunIdBaseValue.PreviousRunId : default);
                        var userIdentifier = CliRuntime.WasSpecified(parseResult, CreateAgentRunRequestOptionSetOptions.UserIdentifier) ? parseResult.GetValue(CreateAgentRunRequestOptionSetOptions.UserIdentifier) : (__requestBase is { } __UserIdentifierBaseValue ? __UserIdentifierBaseValue.UserIdentifier : default);
                        var browse = CliRuntime.WasSpecified(parseResult, CreateAgentRunRequestOptionSetOptions.Browse) ? parseResult.GetValue(CreateAgentRunRequestOptionSetOptions.Browse) : (__requestBase is { } __BrowseBaseValue ? __BrowseBaseValue.Browse : default);

                        var __BudgetBase = __requestBase is { } __BudgetBaseValue ? __BudgetBaseValue.Budget : default;                        var budgetMaxCostDollars = CliRuntime.WasSpecified(parseResult, BudgetOptions.MaxCostDollars) ? parseResult.GetValue(BudgetOptions.MaxCostDollars) : (__BudgetBase is { } __BudgetmaxCostDollarsBaseValue ? __BudgetmaxCostDollarsBaseValue.MaxCostDollars : default);
                        var budgetMaxDurationSeconds = CliRuntime.WasSpecified(parseResult, BudgetOptions.MaxDurationSeconds) ? parseResult.GetValue(BudgetOptions.MaxDurationSeconds) : (__BudgetBase is { } __BudgetmaxDurationSecondsBaseValue ? __BudgetmaxDurationSecondsBaseValue.MaxDurationSeconds : default);
                        var __BudgetSpecified = CliRuntime.WasSpecified(parseResult, BudgetOptions.MaxCostDollars) || CliRuntime.WasSpecified(parseResult, BudgetOptions.MaxDurationSeconds);
                        var budget =
                            __BudgetSpecified || __BudgetBase is not null
                                ? new global::Exa.AgentBudget
                                {
	                                MaxCostDollars = budgetMaxCostDollars,
                                MaxDurationSeconds = budgetMaxDurationSeconds,

                                }
                                : __BudgetBase;          var wait = parseResult.GetValue(Wait);
          var pollInterval = wait ? CliRuntime.ParseDuration(parseResult.GetRequiredValue(PollInterval), PollInterval.Name) : default;
          var waitTimeout = wait ? CliRuntime.ParseDuration(parseResult.GetRequiredValue(WaitTimeout), WaitTimeout.Name) : default;
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);

                                if (wait)
                                {
                                var createResponse = await client.Agent.CreateAgentRunAsync(
                                    accept: accept,
                                    exaBeta: exaBeta,
                                    input: input,
                                    outputSchema: outputSchema,
                                    metadata: metadata,
                                    dataSources: dataSources,
                                    query: query,
                                    systemPrompt: systemPrompt,
                                    effort: effort,
                                    previousRunId: previousRunId,
                                    userIdentifier: userIdentifier,
                                    browse: browse,
                                    budget: budget,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);
                                    var resourceId = global::System.Convert.ToString(
                                        createResponse.Id,
                                        global::System.Globalization.CultureInfo.InvariantCulture);
                                    if (string.IsNullOrWhiteSpace(resourceId))
                                    {
                                        throw new CliException("The create response did not contain a job id.");
                                    }

                                    var waitResponse = await CliRuntime.PollUntilTerminalAsync(
                                        fetchAsync: token => client.Agent.GetAgentRunAsync(
                                            id: resourceId,
                                            cancellationToken: token),
                                        pollInterval: pollInterval,
                                        waitTimeout: waitTimeout,
                                        context: global::Exa.SourceGenerationContext.Default,
                                        cancellationToken: cancellationToken).ConfigureAwait(false);
                                    await CliRuntime.WriteResponseAsync(
                                        parseResult,
                                        waitResponse,
                                        global::Exa.SourceGenerationContext.Default,
                                        cancellationToken: cancellationToken).ConfigureAwait(false);
                                    return;
                                }

                                var response = await client.Agent.CreateAgentRunAsync(
                                    accept: accept,
                                    exaBeta: exaBeta,
                                    input: input,
                                    outputSchema: outputSchema,
                                    metadata: metadata,
                                    dataSources: dataSources,
                                    query: query,
                                    systemPrompt: systemPrompt,
                                    effort: effort,
                                    previousRunId: previousRunId,
                                    userIdentifier: userIdentifier,
                                    browse: browse,
                                    budget: budget,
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