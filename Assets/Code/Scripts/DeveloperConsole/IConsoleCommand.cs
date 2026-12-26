using UnityEngine;
//https://www.youtube.com/watch?v=usShGWFLvUk
namespace DeveloperConsole.Commands
{
    public interface IConsoleCommand
    {
        string CommandWord {get; }
        bool Process(string[] args);
    }
}
