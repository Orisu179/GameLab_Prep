using System;
using UnityEngine;
using UnityEngine.Scripting;

namespace DeveloperConsole.Commands
{
    [Serializable, Preserve]
    public sealed class AddDayLogic : ICommandLogic
    {
        [SerializeField, Min(0), Tooltip("Maximum days per invocation. Zero means no extra limit.")]
        private int maximumDays = 30;

        public void Register(CommandBuilder builder)
            => builder.Value<int>("count", AddDays);

        private CommandResult AddDays(CommandContext context, int count)
        {
            if (count <= 0)
                return CommandResult.Fail("The number of days must be positive.");

            if (maximumDays > 0 && count > maximumDays)
                return CommandResult.Fail($"Advance at most {maximumDays} days at a time.");

            if (context.Days == null)
                return CommandResult.Fail("No active day manager is assigned in this scene.");

            if (!context.Days.TryAdvance(count, out string reason))
                return CommandResult.Fail(reason);

            return CommandResult.Ok($"Current day: {context.Days.CurrentDay}");
        }
    }
}
