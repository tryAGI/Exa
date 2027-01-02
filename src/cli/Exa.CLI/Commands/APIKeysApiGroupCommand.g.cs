#nullable enable

using System.CommandLine;

namespace Exa.CLI.Commands;

internal static partial class APIKeysApiGroupCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command(@"api-keys", @"API Keys endpoint commands.");
                         command.Subcommands.Add(ApiKeysCreateApiKeyCommandApiCommand.Create());
                         command.Subcommands.Add(ApiKeysDeleteApiKeyCommandApiCommand.Create());
                         command.Subcommands.Add(ApiKeysGetApiKeyCommandApiCommand.Create());
                         command.Subcommands.Add(ApiKeysListApiKeysCommandApiCommand.Create());
                         command.Subcommands.Add(ApiKeysRevokePreviousApiKeySecretCommandApiCommand.Create());
                         command.Subcommands.Add(ApiKeysRotateApiKeyCommandApiCommand.Create());
                         command.Subcommands.Add(ApiKeysUpdateApiKeyCommandApiCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}