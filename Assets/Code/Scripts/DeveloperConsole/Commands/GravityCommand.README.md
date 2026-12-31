# `/gravity` — Change gravity for the world or one body

Use **`/gravity 9`** to set global gravity. Use **`/gravity lab.ball-a 9`** to set gravity for sphere A alone.

Numbers are Y acceleration in m/s². Positive values pull upward, negative values pull downward, and zero cancels vertical gravity. Use a decimal point for fractions. Numeric commands preserve the global X and Z components.

[GravityCommand.asset](../../../../GameData/Utilities/ConsoleCommands/GravityCommand.asset) uses [GravityLogic](GravityLogic.cs) for all three input forms. Target IDs are configured on the scene provider.

## Global gravity

| Input | Effect |
| --- | --- |
| `/gravity 9` | Bodies following global gravity accelerate upward at 9 m/s². |
| `/gravity -5` | Those bodies accelerate downward at 5 m/s². |
| `/gravity 0` | Removes global vertical acceleration. Moving objects keep their velocity. |
| `/gravity -9.81` | Restores this project's starting global Y value. |

Global changes leave individual overrides and bodies with gravity switched off alone.

## One Rigidbody

The [debug scene](../../../../Scenes/Acacie-Debug.unity) maps `lab.ball-a` to **Sphere** and `lab.ball-b` to **Sphere (1)**. Replace the ID in any example to control the other sphere.

| Input | Effect on A | If global Y changes later |
| --- | --- | --- |
| `/gravity lab.ball-a 9` | Sets A's Y acceleration to +9 m/s². | A keeps +9. |
| `/gravity lab.ball-a -2.5` | Replaces A's previous override with a downward pull of 2.5 m/s². | A keeps −2.5. |
| `/gravity lab.ball-a 0` | Cancels Y gravity only. **Use Gravity** stays enabled. | A keeps zero Y and follows global X and Z. |
| `/gravity lab.ball-a off` | Clears the override and disables gravity on all three axes. | A ignores global gravity. |
| `/gravity lab.ball-a global` | Clears the override and enables global gravity. | A follows the new value. |
| `/gravity lab.ball-a on` | Same as `global`. A previous numeric override is discarded. | A follows the new value. |

A numeric command also turns gravity back on after `off`. Inspect **Rigidbody Gravity Override → Gravity Y** on the targeted object during Play Mode. An enabled override supplies the final Y acceleration, so you do not need to subtract the global value yourself.

## Compare both spheres

Start Play Mode and open the console with **Backquote** quickly, before the spheres fall out of view. Submit these lines individually with **Enter**.

```text
/gravity -5
/gravity lab.ball-a 9
/gravity -2
```

Close the console with **Backquote** to resume physics. A accelerates upward at 9 m/s². B follows the last global setting and accelerates downward at 2 m/s². A falling ball may take time to reverse because the command preserves velocity.

To restore both spheres after experimenting, run these commands. They restore gravity settings and leave positions and velocities untouched.

```text
/gravity -9.81
/gravity lab.ball-a global
/gravity lab.ball-b global
```

## If a command fails

- **Usage warning** — `/gravity off` needs a target ID. Use `/gravity 0` for zero global Y. For numeric values, `-2.5` works. `-2,5`, `NaN`, and `Infinity` are rejected.
- **Unknown, duplicate, missing, or inactive target** — Check **Scene → Scene Command Context → Targets**. IDs are case-sensitive. Each must identify one active GameObject. The global form works without a target list.
- **Missing Rigidbody** — Register the GameObject that directly owns a 3D Rigidbody. A child collider or Rigidbody2D alone is insufficient.
- **Kinematic body** — Numeric overrides require a dynamic Rigidbody. Changing a gravity flag cannot make a kinematic body respond to forces.

[Developer console](../README.md) · [GravityLogic.cs](GravityLogic.cs) · [RigidbodyGravityOverride.cs](../../Gameplay/RigidbodyGravityOverride.cs)
