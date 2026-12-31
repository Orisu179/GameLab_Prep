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

## Create or edit a command

All three assets in [ConsoleCommands](../../../GameData/Utilities/ConsoleCommands) use the same [CommandDefinition](CommandDefinition.cs) type. To try a new configuration without writing code, make a second version of `/addday`.

1. Outside Play Mode, right-click in that folder and choose **Create → Developer Console → New Command**.
2. Set **Command Word** to `shortskip` without a slash. Enter a **Description**.
3. Drag [AddDayLogic.cs](Commands/AddDayLogic.cs) from the Project window onto **Command Logic**. Set **Logic Settings → Maximum Days** to 3. Settings belong to this asset.
4. In [Acacie-Debug](../../../Scenes/Acacie-Debug.unity), add the new asset to **DeveloperConsole → Developer Console Behaviour → Commands**. Keep the existing entries and save the scene.
5. In Play Mode, try `/shortskip 2` and `/shortskip 4`. The first advances two days. The second warns and leaves the date unchanged. The original `/addday` still has no extra limit.

Dropping the same script again keeps the settings. Replacing it with a different type asks for confirmation and resets only the logic settings. Use Undo to reverse a replacement. Commands without serialized settings show only the logic drop area and common fields.

## How it works

At startup [DeveloperConsoleBehaviour](DeveloperConsoleBehaviour.cs) registers each asset's typed handlers. On submission the [parser](DeveloperConsole.cs) and [registry](CommandRegistry.cs) match the word, convert arguments, and resolve any named target through the active scene's [CommandContext](CommandContext.cs). Results appear in the Unity Console. Restart Play Mode after changing registrations.

- [Add a command](adding-a-command.md) shows how to write and assign a new logic class.
- [Architecture and alternatives](simplifying-commands.md) explains the shared asset, Inspector, and typed handlers.
- [Command context](command-context.md) explains scene bindings. In the debug scene, select **Scene → Scene Command Context** to edit the calendar and target list.
