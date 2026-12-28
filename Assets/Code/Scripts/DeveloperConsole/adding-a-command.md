# Add a developer console command

This walkthrough creates an example `/greet` command. It becomes available after you complete the steps below.

Each command needs a C# class, a ScriptableObject asset, and a reference in the scene's **Commands** array. The parser needs no changes.

## 1. Write the command

Create `Assets/Code/Scripts/DeveloperConsole/Commands/GreetCommand.cs`. Derive from `ConsoleCommand` in [ConsoleCommands.cs](../ConsoleCommands.cs). It provides the serialized **Command Word** and implements [IConsoleCommand](../IConsoleCommand.cs).

```csharp
using UnityEngine;

namespace DeveloperConsole.Commands
{
    [CreateAssetMenu(fileName = "GreetCommand",
        menuName = "Utilities/DeveloperConsole/Commands/Greet Command")]
    public class GreetCommand : ConsoleCommand
    {
        public override CommandResult Process(string[] args, CommandContext context)
        {
            string displayName = string.Join(" ", args).Trim();
            if (string.IsNullOrEmpty(displayName))
                return CommandResult.Fail("Usage: /greet <name>");

            return CommandResult.Ok($"Hello, {displayName}!");
        }
    }
}
```

## 2. Create the asset

1. Outside Play Mode, wait for Unity to compile. In the Project window, open `Assets/GameData/Utilities/ConsoleCommands/`.
2. Right-click and choose **Create → Utilities → DeveloperConsole → Commands → Greet Command**.
3. Select the new asset and set **Command Word** to `greet`. Leave out the slash because the scene supplies the prefix. Use a unique word.

## 3. Register and test

1. In `Acacie-Debug`, select the **DeveloperConsole** GameObject.
2. In **Developer Console Behaviour → Commands**, add an element and drag `GreetCommand.asset` into it. Keep the existing entries. Save the scene.
3. Enter Play Mode and run `/greet Ada Lovelace`. Expect `Hello, Ada Lovelace!` in the Unity Console. Run `/greet` alone to check the usage warning.

## 4. Document the command

Create `GreetCommand.README.md` beside `GreetCommand.cs` with an example, the expected output, and any invalid inputs. Add a row linking to it in the [developer console README](../README.md). Use the [log guide](LogCommand.README.md) as a reference.

## If nothing happens

- **The field clears but nothing prints.** Check that **On End Edit (String)** targets **DeveloperConsoleBehaviour → ProcessCommand** under **Dynamic string**. A static string binding passes a fixed value, which may be empty. Check that Unity Console log messages are visible.
- **Only the new command fails.** Verify the asset's **Command Word** and its entry in **Commands**. Creating the asset alone does not register it.
- **Unity reports ExtensionOfNativeClass.** Attach only `DeveloperConsoleBehaviour` as the console component. Command assets belong in its array. The interface cannot be attached to a GameObject.
