# Add a developer console command

To reuse existing behavior, follow the [README example](README.md#create-or-edit-a-command). To add new behavior, write a plain C# class implementing [ICommandLogic](ICommandLogic.cs). Every command uses the same asset type.

## 1. Write the logic

Create `Assets/Code/Scripts/DeveloperConsole/Commands/GreetLogic.cs`. This example accepts the remaining text as a name. The greeting is editable independently on each asset.

```csharp
using System;
using UnityEngine;
using UnityEngine.Scripting;

namespace DeveloperConsole.Commands
{
    [Serializable, Preserve]
    public sealed class GreetLogic : ICommandLogic
    {
        [SerializeField] private string greeting = "Hello";

        public void Register(CommandBuilder builder)
            => builder.RemainingText("name", Greet);

        private CommandResult Greet(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return CommandResult.Fail("Enter a name to greet.");

            return CommandResult.Ok($"{greeting}, {name}!");
        }
    }
}
```

Keep one concrete, serializable logic class per file with the same name as the file. Use a public parameterless constructor (the implicit one works). Keep the script outside Editor folders. Avoid storing live scene references on the asset. Resolve them through the command context when the handler runs.

## 2. Create and register the asset

1. Wait for compilation. Outside Play Mode, open [ConsoleCommands](../../../GameData/Utilities/ConsoleCommands) in the Project window.
2. Choose **Create → Developer Console → New Command** and name the asset `GreetCommand`.
3. Set **Command Word** to `greet` and **Description** to `Greet someone by name.` Words must be unique ignoring case, with no spaces or leading slash.
4. Drop `GreetLogic.cs` onto **Command Logic**. Set **Logic Settings → Greeting** to `Welcome`.
5. Add the asset to **DeveloperConsole → Developer Console Behaviour → Commands** in the debug scene. Save the scene and enter Play Mode.
6. Run `/greet Ada Lovelace`. Expect `Welcome, Ada Lovelace!` in the Unity Console. Run `/greet` to check the warning.

## 3. Choose the argument pattern

The [builder](CommandBuilder.cs) prepares the arguments. Every handler returns [CommandResult](CommandResult.cs). Register methods without invoking them or changing the game during registration.

| Declaration | Handler receives | Example |
| --- | --- | --- |
| `RemainingText("message", Log)` | A single string including all remaining words, possibly empty | [LogLogic](Commands/LogLogic.cs) |
| `Value<int>("count", AddDays)` | An integer, optionally preceded by `CommandContext` | [AddDayLogic](Commands/AddDayLogic.cs) |
| `Value<float>("Y", SetGlobal)` | A finite float | [GravityLogic](Commands/GravityLogic.cs) |
| `TargetValue<Rigidbody, float>("Y", SetLocal)` | A Rigidbody and float, optionally preceded by the target ID string | [GravityLogic](Commands/GravityLogic.cs) |

Supported single values are `int`, finite `float`, `bool`, one-word `string`, and named enum values. Use a decimal point. Enum names ignore case. Register multiple distinct forms for the same word on one asset. If two forms match the same input, execution stops with a warning. Avoid combining a catch-all text form with other forms.

## 4. Document and troubleshoot

Put `GreetCommand.README.md` beside the logic script. Include usage, expected output and invalid input. Link it in the [main command table](README.md#commands).

- **Drop rejected** — Check for compilation errors, an incorrect file name, or a missing `[Serializable]` or `ICommandLogic`. MonoBehaviours and ScriptableObjects cannot serve as logic instances.
- **Missing logic after a class rename** — Restore the original type before saving the asset if you need to recover settings. Plan a serialized type migration for changes to class names, namespaces, or assemblies.
- **Unknown command** — Check the asset's word and registration. Restart Play Mode after changing the list or logic. Missing entries, duplicate words, and invalid registrations generate warnings and fail validation for consoles in built scenes.
- **The field clears but nothing prints** — Check the Unity Console log filter and the TMP **On End Edit (String)** event. It must use **Dynamic string → DeveloperConsoleBehaviour.ProcessCommand**.
