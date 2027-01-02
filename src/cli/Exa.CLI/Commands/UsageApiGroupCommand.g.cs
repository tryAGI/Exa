#nullable enable

using System.CommandLine;

namespace Exa.CLI.Commands;

internal static partial class UsageApiGroupCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command(@"usage", @"Usage endpoint commands.");
                         command.Subcommands.Add(UsageGetUsageCommandApiCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}