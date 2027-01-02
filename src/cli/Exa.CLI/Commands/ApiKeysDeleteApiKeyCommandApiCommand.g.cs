#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace Exa.CLI.Commands;

internal static partial class ApiKeysDeleteApiKeyCommandApiCommand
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

                    private static string FormatResponse(ParseResult parseResult, global::Exa.DeletedApiKey value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::Exa.DeletedApiKey value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"delete-api-key", @"Delete an API key
Delete an API key. Requests with it are refused within seconds, and it is no longer listed or readable. A disabled or expired key can be deleted. A retry with the same `Idempotency-Key` returns the original confirmation, and a later delete of the same key returns `404`. Requires an admin key.

Beta: requires the `Exa-Beta: admin-api-2026-12-09` request header.

Required permission: API keys: Delete");
                        command.Arguments.Add(Id);
                        command.Options.Add(IdempotencyKey);
                        command.Options.Add(ExaBeta);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var id = parseResult.GetRequiredValue(Id);
                        var idempotencyKey = parseResult.GetValue(IdempotencyKey);
                        var exaBeta = parseResult.GetRequiredValue(ExaBeta);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.ApiKeys.DeleteApiKeyAsync(
                                    id: id,
                                    idempotencyKey: idempotencyKey,
                                    exaBeta: exaBeta,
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