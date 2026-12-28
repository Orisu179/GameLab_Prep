using UnityEngine;

namespace DeveloperConsole.Commands
{
    public abstract class ConsoleCommand : ScriptableObject, IConsoleCommand
    {
        [SerializeField] private string commandWord = string.Empty;
        public string CommandWord => commandWord;
        public abstract CommandResult Process(string[] args, CommandContext context);
    }
}
