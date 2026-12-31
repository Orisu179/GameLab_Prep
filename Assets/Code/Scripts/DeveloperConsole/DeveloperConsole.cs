using System;
using System.Collections.Generic;

namespace DeveloperConsole
{
    public sealed class DeveloperConsole
    {
        private readonly string prefix;
        private readonly CommandRegistry registry;

        public DeveloperConsole(string prefix, IEnumerable<CommandDefinition> commands)
        {
            this.prefix = prefix;
            registry = new CommandRegistry(commands);
        }

        public IReadOnlyList<string> ConfigurationErrors => registry.Errors;

        public CommandResult ProcessCommand(string inputValue, CommandContext context)
        {
            if (!inputValue.StartsWith(prefix, StringComparison.Ordinal))
                return CommandResult.Fail($"Commands must start with '{prefix}'.");

            string[] parts = inputValue.Substring(prefix.Length).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
                return CommandResult.Fail("Enter a command word.");

            return ProcessCommand(parts[0], parts[1..], context);
        }

        public CommandResult ProcessCommand(string commandWord, string[] args, CommandContext context)
            => registry.Execute(prefix, commandWord, args, context);
    }
}
