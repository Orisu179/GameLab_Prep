# Developer console

Use the in-game console to print messages and change gameplay settings during Play Mode.

1. Open [Acacie-Debug](../../../Scenes/Acacie-Debug.unity) and press **Play**.
2. Press **Backquote** (above Tab on a US keyboard). The console pauses physics.
3. Type a command such as `/log hey` and press **Enter**. Results and warnings appear in **Window → General → Console**.
4. Press **Backquote** again to close the console and resume play.

## Commands

Each command has a README beside its C# script in `Commands/`. Follow the links for all options, examples, and troubleshooting.

| Command guide | What it does | Basic example |
| --- | --- | --- |
| [`/log`](Commands/LogCommand.README.md) | Prints a message in the Unity Console. | `/log Hello world` |
| [`/addday`](Commands/AddDayCommand.README.md) | Advances the example calendar by a number of days. | `/addday 2` |
| [`/gravity`](Commands/GravityCommand.README.md) | Sets vertical gravity globally or for a single Rigidbody. | `/gravity -5` |

## How it works

[DeveloperConsoleBehaviour](DeveloperConsoleBehaviour.cs) passes the input and the active scene's [CommandContext](CommandContext.cs) to the [parser](DeveloperConsole.cs). The parser removes the `/` prefix, matches one command word ignoring case, and passes the remaining words to its handler. The console displays the returned message once.

- [Add a command](Commands/adding-a-command.md) walks through creating a script, registering its asset, and trying `/greet`.
- [Command context](command-context.md) explains how to connect managers and give scene objects stable IDs.
