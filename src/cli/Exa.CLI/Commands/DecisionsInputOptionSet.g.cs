#nullable enable

using System.CommandLine;

namespace Exa.CLI.Commands;

internal sealed record DecisionsInputOptionSet(
    Option<string?> DecisionPrompt)
{
    public static DecisionsInputOptionSet Create(string? prefix = null)
    {
        var normalizedPrefix = string.IsNullOrWhiteSpace(prefix)
            ? string.Empty
            : prefix.Trim().Trim('-') + "-";
        return new DecisionsInputOptionSet(
                        DecisionPrompt: new Option<string?>($"--{normalizedPrefix}decision-prompt")
                {
                    Description = @"Guidance applied to every question, such as which company the questions are about or which sources count as evidence. At most 5,000 characters.",
                }
        );
    }
}