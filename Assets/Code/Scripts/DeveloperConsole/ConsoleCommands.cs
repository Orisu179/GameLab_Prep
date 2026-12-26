using UnityEngine;
//https://www.youtube.com/watch?v=usShGWFLvUk
namespace DeveloperConsole.Commands
{
    public abstract class ConsoleCommand: ScriptableObject, IConsoleCommand
    {
        [SerializeField] private string commandWorD = string.Empty;
        public string CommandWord => commandWorD;
        //child class will do the command logic
        public abstract bool Process(string[] args);
    }
}
