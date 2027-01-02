#nullable enable
#pragma warning disable CS0618

using System.CommandLine;

namespace Exa.CLI.Commands;

internal static partial class BillingGetCostsCommandApiCommand
{
    private static Option<global::System.DateTime> StartDate { get; } = new(
        name: @"--start-date")
    {
        Description = @"First day of the window, inclusive, as `YYYY-MM-DD` in Pacific time (America/Los_Angeles), the billing calendar your invoices use. Costs start on 2025-04-12, and an earlier day is refused with `400`.",
        Required = true,
    };

    private static Option<global::System.DateTime> EndDate { get; } = new(
        name: @"--end-date")
    {
        Description = @"Last day of the window, inclusive, as `YYYY-MM-DD` in Pacific time (America/Los_Angeles), the billing calendar your invoices use. The window spans 1 to 180 days.",
        Required = true,
    };

    private static Option<global::System.Collections.Generic.IList<global::Exa.GetCostsGroupByItem>?> GroupBy { get; } = new(
        name: @"--group-by")
    {
        Description = @"Dimensions to group rows by, each at most once. Every row carries `actor`, which is `null` when not grouped by it, and carries `product` only when grouped by it. Omit for one team total per day. Repeat the parameter once per dimension.",
    };

    private static Option<global::System.Collections.Generic.IList<global::Exa.GetCostsProduct>?> Products { get; } = new(
        name: @"--products")
    {
        Description = @"Only these products. At most 500 values. Repeat the parameter once per value.",
    };

    private static Option<global::System.Collections.Generic.IList<string>?> ActorIds { get; } = new(
        name: @"--actor-ids")
    {
        Description = @"Only requests made by these actors, each named by the `id` its rows return. Each is a user ID or an API key ID. IDs of both kinds can be mixed, and a request matches when its actor's ID is any of them. Requests no actor can be attributed to, and charges billed apart from requests (Websets, fixed fees), never match. At most 500 values. Repeat the parameter once per value.",
    };

    private static Option<int?> Limit { get; } = new(
        name: @"--limit")
    {
        Description = @"Rows per page, from 1 to 10000. Defaults to 10000.",
    };

    private static Option<string?> Cursor { get; } = new(
        name: @"--cursor")
    {
        Description = @"Opaque cursor from the previous page's `nextCursor`. Omit it for the first page.",
    };

    private static Option<string> ExaBeta { get; } = new(
        name: @"--exa-beta")
    {
        Description = @"Beta tokens, comma-separated. Must include `admin-api-2026-12-09`.",
        Required = true,
    };

                    private static string FormatResponse(ParseResult parseResult, global::Exa.Costs value, global::System.Text.Json.Serialization.JsonSerializerContext context, bool truncateLongStrings)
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

                    static partial void CustomizeResponseText(ParseResult parseResult, global::Exa.Costs value, ref string? text);
                    static partial void CustomizeResponseFormatHints(Dictionary<string, CliFormatHint> hints);


    static partial void CustomizeCommand(ref Command command);

    public static Command Create(string? commandName = null)
    {
        var command = new Command(commandName ?? @"get-costs", @"Get costs
Daily costs for your team in US dollars, grouped, filtered and paged like request volume (`GET /admin/usage`). Days are Pacific calendar days (America/Los_Angeles), the billing calendar your invoices use. Amounts are charges before prepaid credit is applied, and credit purchases are not costs, so totals can differ from an invoice's amount due. Each row's `startTime` and `endTime` are the Pacific midnights that bound its day, written with their Pacific offset. Amounts are live pricing of your usage, current to within a few hours. Websets and fixed fees are the products `websets` and `fixedFees`. They have no actor, so an actor filter leaves them out, and they can lag several days. Requires an admin key.

Beta: requires the `Exa-Beta: admin-api-2026-12-09` request header.

Required permissions: Billing: Read and Usage: Read");
                        command.Options.Add(StartDate);
                        command.Options.Add(EndDate);
                        command.Options.Add(GroupBy);
                        command.Options.Add(Products);
                        command.Options.Add(ActorIds);
                        command.Options.Add(Limit);
                        command.Options.Add(Cursor);
                        command.Options.Add(ExaBeta);


        command.SetAction(async (ParseResult parseResult, CancellationToken cancellationToken) =>
            await CliRuntime.RunAsync(async () =>
            {
                        var startDate = parseResult.GetRequiredValue(StartDate);
                        var endDate = parseResult.GetRequiredValue(EndDate);
                        var groupBy = parseResult.GetValue(GroupBy);
                        var products = parseResult.GetValue(Products);
                        var actorIds = parseResult.GetValue(ActorIds);
                        var limit = parseResult.GetValue(Limit);
                        var cursor = parseResult.GetValue(Cursor);
                        var exaBeta = parseResult.GetRequiredValue(ExaBeta);
                using var client = await CliRuntime.CreateClientAsync(parseResult, cancellationToken).ConfigureAwait(false);


                                var response = await client.Billing.GetCostsAsync(
                                    startDate: startDate,
                                    endDate: endDate,
                                    groupBy: groupBy,
                                    products: products,
                                    actorIds: actorIds,
                                    limit: limit,
                                    cursor: cursor,
                                    exaBeta: exaBeta,
                                    cancellationToken: cancellationToken).ConfigureAwait(false);


                                if (!await CliRuntime.TryWriteOutputDirectoryAsync(
                                        parseResult,
                                        response,
                                        global::Exa.SourceGenerationContext.Default,
                                        @"Data",
                                        cancellationToken).ConfigureAwait(false))
                                {
                                await CliRuntime.WriteResponseAsync(
                                    parseResult,
                                    response,
                                    global::Exa.SourceGenerationContext.Default,
                                    FormatResponse,
                                    cancellationToken).ConfigureAwait(false);
                                }
            }, cancellationToken).ConfigureAwait(false));
        CustomizeCommand(ref command);
        return command;
    }
}