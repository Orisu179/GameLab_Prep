using System;
using System.Collections.Generic;
using System.Linq;
using DeveloperConsole.Commands;
//https://www.youtube.com/watch?v=usShGWFLvUk
namespace DeveloperConsole
{
    public class DeveloperConsole
    {
        private readonly string prefix;
        private readonly IEnumerable<IConsoleCommand> commands;
        //prefix for your command like /
        public DeveloperConsole(string prefix, IEnumerable<IConsoleCommand> commands)
        {
            this.prefix = prefix;
            this.commands = commands;
        }
        //This is the command used in the UI
        //Ex: ProcessCommand("/give 1 apple")
        public void ProcessCommand(string inputValue)
        {
            if(!inputValue.StartsWith(prefix)){ return; }
            //prep command
            inputValue = inputValue.Remove(0, prefix.Length);
            string[] inputSplit = inputValue.Split(' ');
            string commandInput = inputSplit[0];
            string[] args = inputSplit.Skip(1).ToArray();

            ProcessCommand(commandInput, args);
        }
        //Ex: ProcessCommand("give", [1, "apple"])
        public void ProcessCommand(string commandInput, string[] args)
        {
            foreach(var command in commands)
            {
                if(!commandInput.Equals(command.CommandWord, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                //so the command is equal to the commandInput then do it.
                if (command.Process(args))
                {
                    return;
                }
            }
        }

        
    }
}
