using System;
using System.Collections.Generic;

namespace DeveloperConsole
{
    public sealed class CommandRegistry
    {
        private readonly Dictionary<string, CommandBuilder> commands = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, string> invalid = new(StringComparer.OrdinalIgnoreCase);
        private readonly List<string> errors = new();
        public IReadOnlyList<string> Errors => errors;

        public CommandRegistry(IEnumerable<CommandDefinition> definitions)
        {
            foreach (var definition in definitions)
            {
                if (definition == null)
                {
                    errors.Add("Missing command asset in the console's Commands list.");
                    continue;
                }

                string word = definition.CommandWord;
                if (string.IsNullOrWhiteSpace(word) || word.StartsWith("/") || Array.Exists(word.ToCharArray(), char.IsWhiteSpace))
                {
                    errors.Add($"{definition.name} needs a command word without spaces or a leading slash.");
                    continue;
                }

                if (commands.ContainsKey(word) || invalid.ContainsKey(word))
                {
                    Reject(word, $"Duplicate command word '{word}'.");
                    continue;
                }

                if (definition.Logic == null)
                {
                    Reject(word, $"{definition.name} has no command logic. Assign a logic script in the Inspector.");
                    continue;
                }

                var builder = new CommandBuilder();
                try
                {
                    definition.Logic.Register(builder);
                    builder.Validate();
                    commands.Add(word, builder);
                }
                catch (InvalidOperationException error)
                {
                    Reject(word, $"{definition.name}: {error.Message}");
                }
            }
        }

        private void Reject(string word, string message)
        {
            commands.Remove(word);
            invalid[word] = message;
            errors.Add(message);
        }

        internal CommandResult Execute(string prefix, string word, string[] args, CommandContext context)
        {
            if (invalid.TryGetValue(word, out var error))
                return CommandResult.Fail(error);

            return commands.TryGetValue(word, out var builder)
                ? builder.Execute(prefix + word, args, context)
                : CommandResult.Fail($"Unknown command '{word}'.");
        }
    }
}
