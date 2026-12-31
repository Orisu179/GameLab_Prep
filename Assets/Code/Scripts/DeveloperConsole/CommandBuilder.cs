using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

namespace DeveloperConsole
{
    // Bind arguments without executing handlers. Only a unique match may change the game.
    public sealed class CommandBuilder
    {
        private delegate CommandResult Handler(CommandContext context);
        private delegate Handler Bind(string[] args);

        private readonly List<(string usage, Bind bind)> forms = new();
        private readonly HashSet<(int count, Type type)> signatures = new();

        internal CommandBuilder() { }

        public void Value<T>(string name, Func<T, CommandResult> run)
            => Value<T>(name, (_, value) => run(value));

        public void Value<T>(string name, Func<CommandContext, T, CommandResult> run)
        {
            Add(1, typeof(T), Argument<T>(name), args =>
            {
                if (args.Length != 1 || !TryParse<T>(args[0], out var value)) return null;
                return context => run(context, value);
            });
        }

        public void TargetValue<TComponent, T>(string name, Func<TComponent, T, CommandResult> run)
            where TComponent : Component
            => TargetValue<TComponent, T>(name, (_, component, value) => run(component, value));

        public void TargetValue<TComponent, T>(string name, Func<string, TComponent, T, CommandResult> run)
            where TComponent : Component
        {
            Add(2, typeof(T), $"<target-id> {Argument<T>(name)}", args =>
            {
                if (args.Length != 2 || !TryParse<T>(args[1], out var value)) return null;
                string id = args[0];
                return context =>
                {
                    if (context.Targets == null)
                        return CommandResult.Fail("No console targets are configured in this scene.");
                    if (!context.Targets.TryFind(id, out var target, out string reason))
                        return CommandResult.Fail(reason);
                    if (!target.TryGetComponent<TComponent>(out var component))
                        return CommandResult.Fail($"Target '{id}' has no {typeof(TComponent).Name}.");

                    return run(id, component, value);
                };
            });
        }

        public void RemainingText(string name, Func<string, CommandResult> run)
            => Add(-1, typeof(string), $"[{name}...]", args => _ => run(string.Join(" ", args)));

        private void Add(int count, Type type, string usage, Bind bind)
        {
            if (!signatures.Add((count, type)))
                throw new InvalidOperationException($"Duplicate argument pattern {usage}.");

            forms.Add((usage, bind));
        }

        internal void Validate()
        {
            if (forms.Count == 0)
                throw new InvalidOperationException("No command handlers registered.");
        }

        internal CommandResult Execute(string command, string[] args, CommandContext context)
        {
            Handler selected = null;
            foreach (var form in forms)
            {
                var handler = form.bind(args);
                if (handler == null) continue;
                if (selected != null)
                    return CommandResult.Fail($"Ambiguous arguments for {command}.");

                selected = handler;
            }

            if (selected != null) return selected(context);

            var usage = forms.Select(form => $"{command} {form.usage}");
            return CommandResult.Fail("Usage: " + string.Join(" or ", usage));
        }

        private static string Argument<T>(string name)
        {
            var type = typeof(T);
            if (type.IsEnum)
                return "<" + string.Join("|", Enum.GetNames(type)).ToLowerInvariant() + ">";
            if (type == typeof(bool)) return "<true|false>";
            if (type == typeof(int) || type == typeof(float) || type == typeof(string))
                return $"<{name}>";

            throw new InvalidOperationException($"Unsupported argument type {type.Name}.");
        }

        private static bool TryParse<T>(string text, out T value)
        {
            object parsed = null;
            var type = typeof(T);
            if (type == typeof(string))
                parsed = text;
            else if (type == typeof(int) && int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int i))
                parsed = i;
            else if (type == typeof(float) && float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float f) && float.IsFinite(f))
                parsed = f;
            else if (type == typeof(bool) && bool.TryParse(text, out bool b))
                parsed = b;
            else if (type.IsEnum)
            {
                // Enum.TryParse also accepts numbers, which would compete with numeric forms.
                foreach (string option in Enum.GetNames(type))
                {
                    if (!option.Equals(text, StringComparison.OrdinalIgnoreCase)) continue;
                    parsed = Enum.Parse(type, option);
                    break;
                }
            }

            value = parsed == null ? default : (T)parsed;
            return parsed != null;
        }
    }
}
