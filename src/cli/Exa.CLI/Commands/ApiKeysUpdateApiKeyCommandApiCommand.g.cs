#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace Exa.CLI.Commands;

internal static partial class ApiKeysUpdateApiKeyCommandApiCommand
{
    private static Argument<string> Id { get; } = new(
        name: @"id")
    {
        Description = @"API key ID, exactly as a key's `id` returns it. Treat it as opaque. 1 to 128 characters.",
    };

    private static Option<string?> IdempotencyKey { get; } = new(
        name: @"--idempotency-key")
    {
        Description = @"A unique key for safely retrying this request without performing the operation twice. Reuse the same key when retrying a failed request; use a new key for each logical operation. 1 to 255 printable ASCII characters (space through `~`).",
    };

    private static Option<string> ExaBeta { get; } = new(
        name: @"--exa-beta")
    {
        Description = @"Beta tokens, comma-separated. Must include `admin-api-2026-12-09`.",
        Required = true,
    };

    private static Option<string?> NameOption { get; } = new(
        name: @"--name")
    {
        Description = @"Display name, 1 to 100 characters after trimming. Names need not be unique. Can't be `null`.",
    };

    private static Option<int?> RateLimit { get; } = new(
        name: @"--rate-limit")
    {
        Description = @"Requests per second. Setting the team's current limit stores `null` and inherits future changes. Omit to leave unchanged. `null` clears the value, and a value sets it.",
    };

    private static Option<double?> BudgetDollars { get; } = new(
        name: @"--budget-dollars")
    {
        Description = @"Spending limit per billing cycle in USD, with up to two decimal places. Budget changes can take up to an hour to take effect. Omit to leave unchanged. `null` clears the value, and a value sets it.",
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

                    private static string FormatResponse(ParseResult parseResult, global::Exa.ApiKey value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::Exa.ApiKey value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"update-api-key", @"Update an API key
Change the fields sent and leave the rest unchanged. Send at least one field. Requires an admin key.

Beta: requires the `Exa-Beta: admin-api-2026-12-09` request header.

Required permission: API keys: Write");
                        command.Arguments.Add(Id);
                        command.Options.Add(IdempotencyKey);
                        command.Options.Add(ExaBeta);
                        command.Options.Add(NameOption);
                        command.Options.Add(RateLimit);
                        command.Options.Add(BudgetDollars);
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
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::Exa.UpdateApiKeyRequest>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::Exa.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var id = parseResult.GetRequiredValue(Id);
                        var idempotencyKey = parseResult.GetValue(IdempotencyKey);
                        var exaBeta = parseResult.GetRequiredValue(ExaBeta);
                        var name = CliRuntime.WasSpecified(parseResult, NameOption) ? parseResult.GetValue(NameOption) : (__requestBase is { } __NameBaseValue ? __NameBaseValue.Name : default);
                        var rateLimit = CliRuntime.WasSpecified(parseResult, RateLimit) ? parseResult.GetValue(RateLimit) : (__requestBase is { } __RateLimitBaseValue ? __RateLimitBaseValue.RateLimit : default);
                        var budgetDollars = CliRuntime.WasSpecified(parseResult, BudgetDollars) ? parseResult.GetValue(BudgetDollars) : (__requestBase is { } __BudgetDollarsBaseValue ? __BudgetDollarsBaseValue.BudgetDollars : default);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.ApiKeys.UpdateApiKeyAsync(
                                    id: id,
                                    idempotencyKey: idempotencyKey,
                                    exaBeta: exaBeta,
                                    name: name,
                                    rateLimit: rateLimit,
                                    budgetDollars: budgetDollars,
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