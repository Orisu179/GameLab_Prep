# Simplifying commands

**Implemented design — one ScriptableObject type, drag-and-drop logic, and editable settings.** Keep the command word and description editable in Unity. Drop a C# script onto the asset to choose its behavior. The Inspector then shows the settings declared by that script.

The three built-in assets use [CommandDefinition](CommandDefinition.cs). The original design alternatives are kept below for comparison. See [Add a command](adding-a-command.md) for the current workflow.

## Can we combine drag-and-drop and editable settings?

**Yes. Use 4B and 5 together. The dropdown in 4A is optional.** These numbers refer to the Inspector ideas in our discussion. Options 1–3 below describe how the console executes commands.

| Inspector idea | What it does | Decision |
| --- | --- | --- |
| 4A. Dropdown | Pick a logic class from a list. | Skip it. A long list gets harder to browse as more commands are added. |
| 4B. Script drop area | Find the script in the Project window and drag it onto the command asset. | Use this to select the logic. |
| 5. Logic settings | Display the selected instance's serialized fields below the drop area. | Use this to configure each asset independently. |

The picker only determines **which class to instantiate**. The settings come from **the instance saved in the asset**. Drawing those fields does not depend on having a dropdown.

## How to reuse a behavior

1. Use **Create → Developer Console → New Command**. Name the new asset `ShortSkip.asset`.
2. Enter the word `shortskip` and a description.
3. Search for `AddDayLogic` in the Project window and drag `AddDayLogic.cs` onto **Command Logic**. The custom Inspector displays **Maximum Days** immediately.
4. Set **Maximum Days** to 3, save the asset, and add it to **DeveloperConsole → Commands**.

```text
ShortSkip.asset                             CommandDefinition
─────────────────────────────────────────────────────────────
Command Word         [ shortskip                            ]
Description          [ Advance the calendar by whole days.  ]
Command Logic        [ AddDayLogic.cs     Drop to replace   ]

Logic Settings
    Maximum Days     [ 3                                    ]
```

For example, two assets can use the same script with different limits. The limit applies **per invocation**. It does not cap the calendar's final day.

| Asset | Word | Logic | Maximum Days | Result when asked to advance 10 days |
| --- | --- | --- | --- | --- |
| `AddDayCommand.asset` | `addday` | `AddDayLogic` | 0 (no extra limit) | `/addday 10` advances 10 days. |
| `ShortSkip.asset` | `shortskip` | `AddDayLogic` | 3 | `/shortskip 10` returns a warning and leaves the day unchanged. |

Both assets call the same scene calendar. Each has its own settings. New instances of [AddDayLogic](Commands/AddDayLogic.cs) start with a limit of 30. The migrated `/addday` uses 0 to preserve existing behavior.

## What belongs where

- [CommandDefinition](CommandDefinition.cs) stores the word, description, and a serialized instance of [ICommandLogic](ICommandLogic.cs). Each asset has its own settings.
- [CommandRegistry](CommandRegistry.cs) indexes the console's configured assets once. Matching ignores case. Two assets with the same word disable that word and generate a diagnostic.
- [CommandBuilder](CommandBuilder.cs) records the argument patterns and methods supplied by each logic instance. Registering handlers must have no gameplay side effects.
- [SceneCommandContext](SceneCommandContext.cs) supplies the active calendar and target list for each invocation. Command assets should never cache scene objects.

## What happens when a script is dropped?

This workflow requires a custom Inspector. Adding `[SerializeReference]` alone does not provide a script drop area.

1. **Resolve the type in the Editor.** [CommandDefinitionEditor](Editor/CommandDefinitionEditor.cs) accepts a script dropped from the Project window. Use [MonoScript.GetClass](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/MonoScript.GetClass.html) to identify the compiled class. Keep one matching class per file. If that returns no class, the Inspector looks for a unique matching logic class by file name in the same player assembly. If it cannot resolve one, it keeps the previous assignment.
2. **Validate before replacing anything.** Accept a concrete, serializable, runtime C# class implementing `ICommandLogic` that the Inspector can construct. Reject unrelated scripts, abstract classes, Editor-only types, and Unity object types such as MonoBehaviours.
3. **Create and save the instance.** Assign it through [SerializedProperty.managedReferenceValue](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/SerializedProperty-managedReferenceValue.html) and apply the serialized changes. Draw the instance's child properties. Unity's [SerializeReference](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/SerializeReference.html) supports an interface field and stores the concrete instance inside its host asset.
4. **Protect existing settings.** Dropping the same type again keeps the current instance. For a different type, show which settings would be replaced, allow cancellation, and support Undo. Keep the command word and description. Reopening the Inspector should read the saved instance without constructing a fresh one.
5. **Run the compiled logic.** The script file is the Editor's selection tool. A player build uses the saved instance and compiled class. Keep `MonoScript` and `UnityEditor` APIs in the Editor folder. [CommandBuildValidator](Editor/CommandBuildValidator.cs) checks console registrations in scenes during a build.

## Example execution

[GravityLogic](Commands/GravityLogic.cs) registers three forms for the same word.

```csharp
builder.Value<float>("Y", SetGlobalGravity);
builder.TargetValue<Rigidbody, float>("Y", SetLocalGravity);
builder.TargetValue<Rigidbody, GravityMode>("mode", SetMode);
```

For `/gravity lab.ball-a 9`, two arguments rule out the global form. The last token matches a finite number. Enum conversion only accepts named modes, so the number cannot also match `On` or `Off`. Only after one pattern matches does the builder resolve the current sphere's Rigidbody and invoke `SetLocalGravity("lab.ball-a", body, 9f)`. Invalid or ambiguous input leaves the game untouched.

[LogLogic](Commands/LogLogic.cs) uses `RemainingText` to accept an entire message. [AddDayLogic](Commands/AddDayLogic.cs) uses `Value<int>` with a context-aware handler to get the clock and enforce the asset's limit.

## How much work does a new command take?

Suppose a teammate wants `/mass lab.ball-a 5`. This is an example only. The same target and number handling already exists for gravity. The new command only declares one form and supplies its own rule.

```csharp
[System.Serializable, UnityEngine.Scripting.Preserve]
public sealed class MassLogic : ICommandLogic
{
    public void Register(CommandBuilder builder)
        => builder.TargetValue<Rigidbody, float>("kg", SetMass);

    private CommandResult SetMass(Rigidbody body, float kg)
    {
        if (kg <= 0)
            return CommandResult.Fail("Mass must be positive.");

        body.mass = kg;
        return CommandResult.Ok($"Mass set to {kg} kg");
    }
}
```

The console rejects `heavy` because it cannot convert it to a number. The handler rejects `-2` because mass must be positive. That division keeps gameplay decisions in the command.

Create a `CommandDefinition` asset, set its word and description, drop in `MassLogic.cs`, and add the asset to **Commands**. The sphere's existing ID works immediately. No new parser branch, target registration, or central list of C# functions is needed.

## Original alternatives for comparison

These are historical proposals. The code in this section illustrates alternatives and does not describe the current API. The hybrid above combines the Inspector workflow of Option 1 with the typed parameter preparation of Option 2.

| What you do to add `/mass` | 1. Command assets | 2. Registered methods | 3. Attributed methods |
| --- | --- | --- | --- |
| Write the behavior | A command class | A method in `PhysicsCommands.cs` | The same method |
| Decide its name | Set **Command Word** on the asset | Write `"mass"` in a registration call | Write `[DevCommand("mass")]` above the method |
| Create `MassCommand.asset` | Yes | No | No |
| Make it available | Rebuild the proposed asset catalog | Register the method in code | Compile the annotated method with the proposed generator |

## One example for all three options

Imagine typing `/mass lab.ball-a 5` to set sphere A's Rigidbody mass to 5 and leave sphere B alone. There are two separate lookups.

- **Which command should run?** The word `mass` selects an asset or a C# method.
- **Which object should change?** The ID `lab.ball-a` selects a GameObject through [SceneCommandContext](SceneCommandContext.cs). The command needs its Rigidbody.

All three options keep the second lookup. You still assign scene objects in Unity. Once a sphere has an ID, both `/gravity` and a future `/mass` can use it. Registering a new command should never require registering that sphere again.

## Option 1 — Keep ScriptableObjects and share the repetitive work

The original gravity command checked the target list, resolved the ID, found a Rigidbody, and parsed a number. A mass command would repeat each step. This option moves those checks into reusable helpers and leaves the rule that mass must be positive in the command.

### What a programmer would write

```csharp
[CreateAssetMenu(menuName = "Utilities/DeveloperConsole/Commands/Mass")]
public sealed class MassCommand : ConsoleCommand
{
    public override CommandResult Process(string[] args, CommandContext context)
    {
        if (args.Length != 2 || !CommandArgs.TryFloat(args[1], out float mass))
            return CommandResult.Fail("Usage: /mass <id> <number>");

        if (mass <= 0)
            return CommandResult.Fail("Mass must be positive.");

        if (!context.TryGetTarget<Rigidbody>(args[0], out var body, out var reason))
            return CommandResult.Fail(reason);

        body.mass = mass;
        return CommandResult.Ok($"Mass set to {mass}");
    }
}
```

`CommandArgs.TryFloat` would accept finite numbers using a decimal point. `TryGetTarget<T>` would reuse the existing scene lookup and report a missing component. A future light command could ask for `Light` instead of `Rigidbody`.

I would start with helpers because `/gravity` has both global and targeted forms. It can call the target helper only when an ID is supplied. If several commands eventually share exactly the same argument pattern, a base class such as `TargetCommand<T>` could handle that pattern for them.

### What a programmer would do in Unity

1. Create `MassCommand.asset` in `Assets/GameData/Utilities/ConsoleCommands/` and set **Command Word** to `mass`.
2. Run a proposed **Rebuild Command Catalog** Editor action. It finds command assets in that folder and updates one shared list. It reports blank names and duplicates such as `mass` and `MASS` before replacing the list.
3. Enter Play Mode and run `/mass lab.ball-a 5`. Inspect **Sphere → Rigidbody → Mass**. Try `/mass lab.ball-a -2` and verify that the previous mass stays unchanged.

The team would assign the catalog to [DeveloperConsoleBehaviour](DeveloperConsoleBehaviour.cs) once. The Editor builds the list, and the game reads it. A check before building could flag a stale catalog. This removes repeated edits to the scene, although two people rebuilding a committed catalog can still change the same file.

**For the smallest first step**, introduce the helpers while keeping today's **Commands** array. The catalog can be a separate change. Existing command assets and their references remain usable throughout the first step.

## Option 2 — Register ordinary C# methods

The Inspector currently answers “What should happen when I type `/mass`?” by linking a command asset to the console. Here a **registry** answers that question. It is a lookup table in memory that associates a word with a function and instructions for reading its arguments.

### What replaces the asset?

```csharp
public static class PhysicsCommands
{
    public static void Register(CommandRegistry registry)
    {
        registry.RegisterTarget<Rigidbody, float>("mass", SetMass);
    }

    private static CommandResult SetMass(Rigidbody body, float mass)
    {
        if (mass <= 0)
            return CommandResult.Fail("Mass must be positive.");

        body.mass = mass;
        return CommandResult.Ok($"Mass set to {mass}");
    }
}
```

The console calls `PhysicsCommands.Register(registry)` once during initialization. The line inside `Register` stores a reference to `SetMass`. It does **not** call it yet. Adding another physics command means adding a method and a registration line in the same file.

### What happens when you press Enter?

| Input | What the registry does |
| --- | --- |
| `/mass` | Finds the registration for `mass` and checks for two arguments. |
| `lab.ball-a` | Uses the current scene's target lookup to get sphere A's Rigidbody. |
| `5` | Converts the text to a finite `float`. |
| Both arguments are valid | Calls `SetMass(body, 5f)` and returns its message to the console. |

If you type `/mass lab.ball-a heavy`, conversion fails before the method runs. If you type `/mass lab.ball-a -2`, conversion succeeds and the method rejects the negative mass. That distinction keeps parsing rules reusable and gameplay rules easy to find.

The registry stores **how to find a body**, never a reference to the first sphere it sees. The console survives scene changes, so it must use the current [CommandContext](CommandContext.cs) on every invocation.

### How the existing commands would fit

| Existing input | Parameters the C# method receives | Where they come from |
| --- | --- | --- |
| `/log hello world` | `string message` | Join all remaining words into one message. |
| `/addday 2` | `IDayClock days, int count` | Get `days` from the context. Parse only `2` from the input. |
| `/gravity 9` | `float y` | Parse the single number. |
| `/gravity lab.ball-a 9` | `Rigidbody body, float y` | Resolve the body and parse the number. |
| `/gravity lab.ball-a off` | `Rigidbody body, GravityMode mode` | Resolve the body and accept a named mode such as `off`, `on`, or `global`. |

The original parser rejected duplicate command words. To support these three gravity methods, the registry would group them under one word. It would use argument count first, then distinguish a finite number from a named mode. It should reject ambiguous matches before changing anything. A simpler first version could keep one gravity handler and let it choose the form itself.

**The tradeoff is flexibility in the Inspector.** Programmers avoid asset creation and scene edits, but changing the command name requires editing code. Forgetting the registration line leaves a valid method that the console cannot find.

## Option 3 — Let a tool write the registration

Keep Option 2's registry and conversion rules. Move the command name onto the method using a C# attribute.

```csharp
public static class PhysicsCommands
{
    [DevCommand("mass", "Set a Rigidbody's mass")]
    public static CommandResult SetMass(Rigidbody body, float mass)
    {
        if (mass <= 0)
            return CommandResult.Fail("Mass must be positive.");

        body.mass = mass;
        return CommandResult.Ok($"Mass set to {mass}");
    }
}
```

**The attribute is a label.** C# does nothing with that label until something reads it. One way to make it work is to build a source generator that runs during compilation.

1. The generator finds methods marked with `[DevCommand]`. Unmarked gameplay methods stay out of the console.
2. It checks for supported signatures, accessible static methods, a `CommandResult` return type, and conflicting command definitions.
3. It recognizes the `Rigidbody` target and the `float` argument. It generates the registration below as part of a shared `RegisterAll` method.

```csharp
registry.RegisterTarget<Rigidbody, float>("mass", PhysicsCommands.SetMass);
```

4. The console calls the generated `RegisterAll` once at startup. From then on, `/mass lab.ball-a 5` follows exactly the same path as Option 2.

The programmer writes the method and label. The generator handles registration. It still needs explicit rules for special cases, such as whether a string consumes one word or all remaining text for `/log`. A label like `[RemainingText]` could express that choice.

An alternative is to scan for the attributes at startup using reflection. That avoids building a generator initially, but requires checking command discovery in player builds and handling methods that code stripping could remove.

**The tradeoff is maintenance.** Adding each new command takes very little code. The team now maintains a discovery tool as well as the registry. With three commands, that cost is hard to justify solely to save a registration line.

[Developer console README](README.md) · [Command context](command-context.md) · [Current command creation guide](adding-a-command.md)
