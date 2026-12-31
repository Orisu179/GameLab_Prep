# `/addday` — Advance the example calendar

Use `/addday <count>` to **add** a positive whole number of days. The number is the amount to advance. For example, entering `/addday 5` on Day 3 takes you to Day 8.

## Logic settings

[AddDayCommand.asset](../../../../GameData/Utilities/ConsoleCommands/AddDayCommand.asset) uses [AddDayLogic](AddDayLogic.cs). **Maximum Days** is a limit per invocation. The migrated asset uses `0` to preserve the original behavior. Newly assigned day logic defaults to 30. With a limit of 3, `/addday 4` is rejected even if the calendar can advance that far.

## Try a sequence

Start [Acacie-Debug](../../../../Scenes/Acacie-Debug.unity) in Play Mode. Select **DayManager** in the Hierarchy and watch **Current Day** in the Inspector. The scene starts on Day 1. Run these commands in order.

| Input | Before | Unity Console output |
| --- | --- | --- |
| `/addday 1` | Day 1 | `Current day: 2` |
| `/addday 5` | Day 2 | `Current day: 7` |
| `/addday 2` | Day 7 | `Current day: 9` |

The counter updates immediately, even while the developer console pauses physics. This example only changes the counter. Reloading the scene restores its saved starting day.

## When the day stays the same

Rejected commands print a warning and leave **Current Day** unchanged.

| Input or situation | Why it fails |
| --- | --- |
| `/addday` or `/addday 2 3` | Supply exactly one count. |
| `/addday 0` or `/addday -1` | The command only moves forward. |
| `/addday 1.5` or `/addday tomorrow` | The count must be a whole number. |
| `/addday 2147483647` on Day 1 | The resulting day would exceed 2,147,483,647. |
| `/addday 1` reports no active day manager | Check that the active scene has an enabled **Scene Command Context** with an enabled **Day Manager** assigned. |

[Developer console](../README.md) · [AddDayLogic.cs](AddDayLogic.cs) · [DayManager.cs](../../Gameplay/DayManager.cs)
