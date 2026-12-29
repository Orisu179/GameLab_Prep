using UnityEngine;

namespace DeveloperConsole.Commands
{
    [CreateAssetMenu(fileName = "AddDayCommand", menuName = "Utilities/DeveloperConsole/Commands/Add Day")]
    public sealed class AddDayCommand : ConsoleCommand
    {
        public override CommandResult Process(string[] args, CommandContext context)
        {
            if (args.Length != 1 || !int.TryParse(args[0], out int count) || count <= 0)
                return CommandResult.Fail("Usage: /addday <positive integer>");

            if (context.Days == null)
                return CommandResult.Fail("No active day manager is assigned in this scene.");

            if (!context.Days.TryAdvance(count, out string reason))
                return CommandResult.Fail(reason);

            return CommandResult.Ok($"Current day: {context.Days.CurrentDay}");
        }
    }
}
