using System;
using System.Collections.Generic;
using DeveloperConsole.Commands;

namespace DeveloperConsole
{
    public class DeveloperConsole
    {
        private readonly string prefix;
        private readonly IEnumerable<IConsoleCommand> commands;

        public DeveloperConsole(string prefix, IEnumerable<IConsoleCommand> commands)
        {
            this.prefix = prefix;
            this.commands = commands;
        }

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
        {
            IConsoleCommand match = null;
            foreach (var command in commands)
            {
                if (command == null || !commandWord.Equals(command.CommandWord, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (match != null)
                    return CommandResult.Fail($"Duplicate command word '{commandWord}'.");

                match = command;
            }

            return match == null
                ? CommandResult.Fail($"Unknown command '{commandWord}'.")
                : match.Process(args, context);
        }
    }
}
