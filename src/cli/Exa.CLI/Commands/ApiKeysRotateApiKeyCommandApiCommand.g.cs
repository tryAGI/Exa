#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace Exa.CLI.Commands;

internal static partial class ApiKeysRotateApiKeyCommandApiCommand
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

    private static Option<int> GracePeriodSeconds { get; } = new(
        name: @"--grace-period-seconds")
    {
        Description = @"How long the current secret keeps working after it is replaced, in whole seconds, from 0 to 7776000 (90 days). With `0`, it stops working within seconds. A key has at most one previous secret. While one still works, only `0` is accepted, and it doesn't revoke that previous secret.",
        Required = true,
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
        var command = new Command(commandName ?? @"rotate-api-key", @"Rotate an API key
Replace an API key's current secret with a new one. The key keeps its ID, settings and history. The secret it had becomes its previous secret and keeps working for `gracePeriodSeconds`.

The response is the only time the new `secret` is returned. A retry with the same `Idempotency-Key` and the same request returns the original response without `secret`. If you lose it, rotate again with `gracePeriodSeconds: 0`. Requires an admin key.

Beta: requires the `Exa-Beta: admin-api-2026-12-09` request header.

Required permission: API keys: Write");
                        command.Arguments.Add(Id);
                        command.Options.Add(IdempotencyKey);
                        command.Options.Add(ExaBeta);
                        command.Options.Add(GracePeriodSeconds);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var id = parseResult.GetRequiredValue(Id);
                        var idempotencyKey = parseResult.GetValue(IdempotencyKey);
                        var exaBeta = parseResult.GetRequiredValue(ExaBeta);
                        var gracePeriodSeconds = parseResult.GetRequiredValue(GracePeriodSeconds);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.ApiKeys.RotateApiKeyAsync(
                                    id: id,
                                    idempotencyKey: idempotencyKey,
                                    exaBeta: exaBeta,
                                    gracePeriodSeconds: gracePeriodSeconds,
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