# Command context and individual scene objects

The [developer console](README.md) passes a [CommandContext](CommandContext.cs) to each command. It contains two optional capabilities. `Days` advances a calendar. `Targets` resolves an exact ID to a GameObject. The console translates the user's text, while the system or object owns the change.

| Command | Owner | What changes |
| --- | --- | --- |
| `/log hey` | Console output | One line in the Unity Console |
| `/gravity -5` | Global 3D physics | Y component of `Physics.gravity` |
| `/addday 2` | Scene's example calendar | Current day increases by two |
| `/gravity lab.ball-a 9` | Sphere A's Rigidbody | Y acceleration of +9 m/s² on A alone |

## Try the examples

Open [Acacie-Debug](../../../Scenes/Acacie-Debug.unity) in Play Mode, press **Backquote**, and submit each command with **Enter**.

1. Select **DayManager** in the Hierarchy. Run `/addday 2`. **Current Day** changes from 1 to 3. Run `/addday 0` to see a warning. The day stays at 3.
2. Run `/gravity lab.ball-a 9` and select **Sphere**. The runtime **Rigidbody Gravity Override** component should show **Gravity Y** set to 9. **Sphere (1)** still follows global gravity.
3. Run `/gravity -5` and press **Backquote** to resume time. A still accelerates upward at 9 m/s² while B accelerates downward at 5 m/s². Neither command resets velocity.

## How the references reach a command

```text
TMP input → DeveloperConsoleBehaviour → DeveloperConsole → command asset
                      │                                       ↑
                      └── active scene → CommandContext ───────┘
                                          ├─ Days → DayManager
                                          └─ Targets → lab.ball-a → Sphere
```

[DeveloperConsoleBehaviour](DeveloperConsoleBehaviour.cs) survives scene loads. It caches the parser and command assets, and obtains the context again for each submission. Avoid storing scene references on ScriptableObject assets.

[SceneCommandContext](SceneCommandContext.cs) registers on enable and unregisters on disable. In the example it lives on the **DayManager** root, separate from the persistent console. The **Day Manager** field points to the calendar component on that same object. **Targets** maps `lab.ball-a` to **Sphere** and `lab.ball-b` to **Sphere (1)**.

- Only the active scene supplies bindings, including when multiple scenes are loaded additively. Give each scene at most one enabled provider. Two providers in the active scene block dispatch with a warning.
- With no provider, `Days` and `Targets` are null. Commands that need neither, such as `/log` and the global form `/gravity -5`, still work. A missing or disabled calendar leaves the target list usable.
- Reloading the scene creates a fresh example calendar and fresh object references. If days must persist between levels, make the gameplay session own the calendar and supply it to each scene.

## Adding a manager operation

[AddDayCommand](Commands/AddDayCommand.cs) parses one positive integer, checks that a clock is available, and calls `context.Days.TryAdvance(count, out reason)`. [DayManager](../Gameplay/DayManager.cs) implements `IDayClock` independently of the console. It rejects nonpositive amounts and integer overflow before updating the counter.

This sample only counts days. If crops, stock, or timed events depend on each day, process those transitions in the gameplay system. The player UI and developer commands can then use the same rules. If a transition requires resumed time, report the request separately from completion. The open console pauses scaled time.

For another system, define a small gameplay interface for the operations commands need. Pass it through `CommandContext` and wire the concrete component in `SceneCommandContext`. Check availability in the command before calling the operation.

## Adding another object or capability

To control another object, add a unique entry in **DayManager → Scene Command Context → Targets** and drag in the GameObject. You can rename it without changing its command ID.

[GravityCommand](Commands/GravityCommand.cs) handles the single-number form directly. For a targeted command, validate the arguments first, then resolve the target and check its capabilities before mutating it.

```csharp
if (context.Targets == null)
    return CommandResult.Fail("No console targets are configured in this scene.");

if (!context.Targets.TryFind(args[0], out var target, out string reason))
    return CommandResult.Fail(reason);

if (!target.TryGetComponent<Rigidbody>(out var body))
    return CommandResult.Fail($"Target '{args[0]}' has no Rigidbody.");
```

IDs are case-sensitive and should contain no spaces. Unknown, duplicate, missing, and inactive targets produce warnings. The command looks for the component on the registered GameObject itself. If the collider is on a child, register the Rigidbody owner.

For a numeric override, [RigidbodyGravityOverride](../Gameplay/RigidbodyGravityOverride.cs) is added once to the dynamic body and reused. **Use Gravity** stays enabled. Each physics step the component applies `requestedY - Physics.gravity.y` with `ForceMode.Acceleration`. For example, with global Y at −5 and requested Y at +9, the extra +14 produces +9 in total. This preserves X and Z and works independently of mass.

Use `/gravity lab.ball-a global` (or `on`) to disable the override and follow global gravity. Use `/gravity lab.ball-a off` to disable both. A numeric zero overrides just Y. Kinematic bodies reject numeric overrides because physics forces cannot move them.

For a future `/paint lab.ball-a blue` command, reuse the same ID and look up a paintable component. Let that component decide how to change its visuals. This keeps the context independent of the number of objects and avoids writing arbitrary fields by name.

## Future extensions

- **Spawned or pooled objects** could register their IDs on spawn and withdraw them on despawn. Reject collisions and retire old IDs before reusing pooled objects.
- **Cursor selection** could capture the selected ID with a camera raycast and resolve `@selected` through the same lookup. Clear it on unload and fail if nothing is selected.
- **[Automated scenarios](../../automated-scenarios.md)** could call gameplay operations directly or drive the UI. A parser check could supply a fake `IDayClock` without loading a scene. These are design ideas only.
