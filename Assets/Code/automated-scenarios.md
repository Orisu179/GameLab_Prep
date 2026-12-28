# Automated gameplay and UI scenarios

**Design proposal only.** A calendar, day summary, and shop are example features. This project already has an Input System UI event module in [Acacie-Debug](../Scenes/Acacie-Debug.unity), and the [package lock](../../Packages/packages-lock.json) resolves Unity Test Framework 1.9.0. No test assemblies, scenes, or packages are added by this document.

## Start with the question the test should answer

“Next day, click that, click that” could mean two different tests. Choose where to enter the game based on what a failure should tell you.

| Question | How to drive it | What to verify |
| --- | --- | --- |
| Does a day change refresh stock exactly once? | Edit Mode test of plain C# calendar and shop rules | Day, refresh count, and resulting stock |
| Does the shop show the refreshed stock? | Play Mode test advances through the gameplay API, then opens the shop through the UI | Visible stock matches the expected amount |
| Can the player advance the day and open the shop? | Play Mode test clicks **Next Day**, **Continue**, then **Shop** | The calendar advances once, the summary closes, and the shop displays the new stock |
| Does `/addday 1` work? | A separate console test sends the text through the parser with a fake calendar | Correct request and result, including invalid input |

**Recommendation:** Use a small number of full player journeys and test most rules directly. Keep the developer console optional. Its parser, command registration, and time pause would add unrelated failure points to a shop test.

## A small architecture

```text
Test scenario          Owns the starting conditions, steps, and assertions
    ├── Game fixture   Starts a clean session and restores it afterwards
    ├── Game API       Advances days or prepares state through game rules
    ├── UI driver      Finds controls and performs pointer actions
    └── Observations   Read calendar state, visible labels, and completion signals

Player UI ──────────┐
Console command ────┼──→ Same gameplay operations → calendar, shop, world
Direct test setup ──┘
```

Share game operations such as `IDayClock` with the [command context guide](Scripts/DeveloperConsole/command-context.md). The UI driver and test fixtures live in test code. Gameplay does not depend on NUnit, a test runner, or console commands.

A **fixture** creates a repeatable world for each test. A **driver** is a small helper that knows how to interact with the UI. The scenario says which control to click. Only the driver needs to know where it is on screen.

## Worked example — Day 1 to the shop on Day 2

Assume a test shop starts empty and restocks three apples each morning. Use a controlled starting state so the final check can distinguish refreshed data from yesterday's UI.

| Step | Action | Condition before continuing |
| --- | --- | --- |
| 1 | Start a fresh session on Day 1 with zero apples | HUD shows Day 1 and Next Day is clickable |
| 2 | Click **Next Day** once | Day 2 summary appears and the calendar reads 2 |
| 3 | Click **Continue** | Summary is gone and Shop is clickable |
| 4 | Click **Shop** | Shop panel is visible and its apple row has loaded |
| 5 | Read the result | Apple label shows 3, day is still 2, and exactly one restock occurred |

A possible Play Mode test is shown below. This is **pseudocode**. Only the Unity test style is assumed. The fixture, driver, waits, and game APIs are proposed helpers.

```csharp
[UnityTest]
public IEnumerator NextDay_Continue_Shop_ShowsRestockedApples()
{
    // SetUp creates a new fixture. TearDown always disposes it.
    yield return game.Start(day: 1, apples: 0, dailyRestock: 3);
    yield return ui.WaitClickable("hud.next-day");
    Assert.AreEqual("Day 1", ui.Text("hud.day"));
    Assert.AreEqual(0, game.Shop.Apples);

    yield return ui.Click("hud.next-day");
    yield return ui.WaitVisible("summary.panel");
    yield return game.WaitForDayComplete(2);
    Assert.AreEqual("Day 2", ui.Text("summary.day"));

    yield return ui.Click("summary.continue");
    yield return ui.WaitHidden("summary.panel");
    yield return ui.WaitClickable("hud.shop");

    yield return ui.Click("hud.shop");
    yield return ui.WaitVisible("shop.panel");
    yield return ui.WaitReady("shop.apples");

    Assert.AreEqual("3", ui.Text("shop.apples"));
    Assert.AreEqual(2, game.Calendar.CurrentDay);
    Assert.AreEqual(1, game.Shop.RestocksSinceStart);
}
```

This example assumes the transition completes **before** Continue is pressed. If Continue commits the day, move the completion wait after that click. Waiting for something that the next click must trigger will deadlock the test.

For the shorter shop test, replace the Next Day click with a call to the same day-advance operation used by gameplay. Handle any resulting summary normally. If you start directly on Day 2 with three apples, you can test the display but cannot conclude that restocking worked.

## What should a click actually test?

| Method | What it covers | What it can miss |
| --- | --- | --- |
| Call a gameplay operation | Rules and state transitions | All UI wiring |
| Invoke a button's `onClick` event | Registered listeners | Disabled controls, overlays, raycasts, and input bindings |
| Send virtual pointer input through the Input System | Screen hit testing, event routing, and UI callbacks | Physical hardware and device-specific behavior |

For the full journey, choose virtual pointer input. A direct listener invocation can pass even when a modal blocks every player click.

1. Give controls stable keys such as `summary.continue`. Start with a test fixture holding Inspector references to the controls. Use a lookup table for dynamic panels. Fail on missing or ambiguous keys. Keep UI keys separate from world-object IDs.
2. Resolve the current control each time. Wait for active, visible, interactable UI and completed layout. Compute a screen point from its RectTransform using the canvas camera when needed. Check that the top raycast hit belongs to the intended control or its children.
3. Through a test-owned virtual mouse, move to that point, press, and release across input updates. Let the scene's EventSystem and UI input module process them. Ensure the UI actions accept the test device.
4. Observe the expected effect. Avoid repeating a click when the UI is slow. A second Next Day click could silently skip a day.

For a 3D sphere, the same distinction applies. A direct test can resolve `lab.ball-a` and check its Rigidbody. A picking test should project the ball through the gameplay camera, send the pointer action, and assert that A was selected while B remained unchanged. This catches occlusion and layer-mask issues that direct lookup bypasses.

## Make failures reproducible

- **Own the starting state.** Use a fresh test save or in-memory store, fixed simulation seed, known scene, and controlled clock. Never advance a player's real save. Keep the console closed during normal UI journeys.
- **Bound every wait.** Poll a meaningful condition each frame with a real-time deadline, for example five seconds. Scaled waits can hang at `Time.timeScale = 0`. A timeout is a failure limit, not a mandatory delay. Wait for data readiness and then assert the value independently.
- **Record the failed step.** Include the active scene, target key, top raycast hit, current day, time scale, and a screenshot where available. Example: `Step 3: summary.continue blocked by LoadingOverlay after 5s, day=2`.
- **Clean up after failures too.** Use test teardown to remove virtual devices, unsubscribe listeners, dispose test sessions, unload test scenes, and restore modified globals such as time scale and gravity. Explicitly clean up test-owned persistent objects. Reloading a scene alone leaves `DontDestroyOnLoad` objects alive.

## Where to put this later

```text
Assets/Code/Scripts/Gameplay/         Calendar and shop logic shared by the game
Assets/Tests/EditMode/                Fast rule tests and fake dependencies
Assets/Tests/PlayMode/Fixtures/       Session setup and teardown
Assets/Tests/PlayMode/Drivers/        Input, UI references, and bounded waits
Assets/Tests/PlayMode/Scenarios/      Named journeys and assertions
```

When implementing, first plan assembly boundaries. The current console scripts use the default `Assembly-CSharp`. A test assembly defined with an asmdef cannot directly reference that predefined assembly. Put new gameplay logic in a named runtime assembly that tests can reference. Move existing console code only if typed tests need it, checking its dependencies and serialized Unity events. Keep test dependencies out of runtime assemblies.

Start with a single rule test and a single Play Mode journey in Unity Test Runner. Extract helpers when a second journey repeats a step. If designers later need editable sequences, map a small set of typed steps like `Click(key)`, `WaitVisible(key)`, and `ExpectText(key, value)` to those same helpers. Keep assertions and timeouts explicit. A recording of clicks alone cannot tell you whether the game did the right thing.
