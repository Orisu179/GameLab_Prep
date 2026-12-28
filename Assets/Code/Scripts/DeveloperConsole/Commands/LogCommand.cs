using UnityEngine;

namespace DeveloperConsole.Commands
{
    [CreateAssetMenu(fileName = "New Log Command", menuName = "Utilities/DeveloperConsole/Commands/Log Command")]
    public class LogCommand : ConsoleCommand
    {
        public override CommandResult Process(string[] args, CommandContext context)
        {
            return CommandResult.Ok(string.Join(" ", args));
        }
    }
}
