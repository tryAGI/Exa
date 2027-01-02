#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace Exa.CLI.Commands;

internal static partial class ApiKeysCreateApiKeyCommandApiCommand
{
    private static Argument<string> NameOption { get; } = new(
        name: @"name")
    {
        Description = @"Display name, 1 to 100 characters after trimming. Names need not be unique.",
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

    private static Option<int?> RateLimit { get; } = new(
        name: @"--rate-limit")
    {
        Description = @"Requests per second. Omit or set to the team's current limit to inherit future changes. `null` is treated as omitted.",
    };

    private static Option<double?> BudgetDollars { get; } = new(
        name: @"--budget-dollars")
    {
        Description = @"Spending limit per billing cycle in USD, with up to two decimal places. Omit for no budget. `null` is treated as omitted.",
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

                    private static string FormatResponse(ParseResult parseResult, global::Exa.ApiKeyWithSecret value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::Exa.ApiKeyWithSecret value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"create-api-key", @"Create an API key
Create a team API key, with the settings sent. The response is the only time the `secret` is returned. A retry with the same `Idempotency-Key` and the same request returns the original response without `secret`. To get a new secret, rotate the key. Requires an admin key.

Beta: requires the `Exa-Beta: admin-api-2026-12-09` request header.

Required permission: API keys: Write");
                        command.Arguments.Add(NameOption);
                        command.Options.Add(IdempotencyKey);
                        command.Options.Add(ExaBeta);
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
                        var __requestBase = await CliRuntime.ReadRequestOrDefaultAsync<global::Exa.CreateApiKeyRequest>(
                            parseResult,
                            Input,
                            RequestJson,
                            RequestFile,
                            global::Exa.SourceGenerationContext.Default,
                            cancellationToken).ConfigureAwait(false);
                        var name = parseResult.GetRequiredValue(NameOption);
                        var idempotencyKey = parseResult.GetValue(IdempotencyKey);
                        var exaBeta = parseResult.GetRequiredValue(ExaBeta);
                        var rateLimit = CliRuntime.WasSpecified(parseResult, RateLimit) ? parseResult.GetValue(RateLimit) : (__requestBase is { } __RateLimitBaseValue ? __RateLimitBaseValue.RateLimit : default);
                        var budgetDollars = CliRuntime.WasSpecified(parseResult, BudgetDollars) ? parseResult.GetValue(BudgetDollars) : (__requestBase is { } __BudgetDollarsBaseValue ? __BudgetDollarsBaseValue.BudgetDollars : default);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.ApiKeys.CreateApiKeyAsync(
                                    name: name,
                                    idempotencyKey: idempotencyKey,
                                    exaBeta: exaBeta,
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