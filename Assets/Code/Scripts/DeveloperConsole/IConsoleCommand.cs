namespace DeveloperConsole.Commands
{
    public interface IConsoleCommand
    {
        string CommandWord { get; }
        CommandResult Process(string[] args, CommandContext context);
    }
}
