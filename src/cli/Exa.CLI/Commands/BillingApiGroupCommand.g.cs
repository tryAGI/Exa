#nullable enable

using System.CommandLine;

namespace Exa.CLI.Commands;

internal static partial class BillingApiGroupCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command(@"billing", @"Billing endpoint commands.");
                         command.Subcommands.Add(BillingGetBalanceCommandApiCommand.Create());
                         command.Subcommands.Add(BillingGetCostsCommandApiCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}