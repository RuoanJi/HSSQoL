# Slowdown over long sessions: investigation notes

Status: **paused (2026-12-01)**, cause not found yet. These notes record what was measured, what is ruled out, and how
to pick the investigation up again.

## Symptom

The game gets steadily slower the longer the process runs, most noticeably at the home port. With SpeedHack at ×10 it
goes from about 6 ms per frame (165 fps) on a fresh launch to 25–35 ms (30–40 fps) after 30–50 minutes. Closing and
relaunching the game always fixes it.

## Short version

- The extra time is in the game's per-frame **crew logic**, `game.Human.Update`, not in drawing, Unity rendering or
  the mod's own per-frame code.
- Two things multiply:
  1. **Cost per `Human.Update` call** grows from about 4–6 µs to 80–120 µs. This is the real build-up.
  2. **Steps per frame** grow from about 1 to 4. When frames are slow the game runs extra catch-up steps per frame
     (capped at 4 in total), so every person's `Update` runs up to 4 times per frame. This is a feedback loop on top
     of (1), and SpeedHack ×10 means there is always time to catch up on.
- The number of people stays the same (about 60), and their per-person lists stay flat.
- Returning to the title screen and reloading the save only **partly** resets it (about 80 → 40–57 µs per call,
  climbing again right away). Most of the slow state lives in the **running process**, not in the loaded save data.
- Not yet known: whether the build-up is the game's own or is caused by the mod (see [Open question](#open-question)).

## What was measured

All numbers are with SpeedHack ×10 at the home port unless noted.

### Session 1: whole-frame and memory probe

| | t+3m | t+19m | t+31m | t+39m | t+44m |
|---|---|---|---|---|---|
| Frame | 5.9 ms | 6.6 ms | 10.1 ms | 16.3 ms | 20.1 ms |
| Mod's own `Tick`/`Draw` code | 0.07 ms | 0.07 ms | 0.07 ms | 0.07 ms | 0.07 ms |
| Unity native memory | 59 MB | 66 MB | 72 MB | 79 MB | 95 MB |
| IL2CPP heap (used) | 16 MB | 25 MB | 31 MB | 41 MB | 50 MB |
| Unity objects | 3116 | 3178 | 3281 | 3394 | 4458 |

Unity objects (mostly game-built `Texture2D`, `Material`, `Mesh`) grow far too slowly to explain the frame time.
Frame time rises smoothly (no growing GC spikes), so it is steady per-frame work.

### Session 2: F11 "remove all patches" A/B

Removing every Harmony patch of the mod for about a minute, while already slow, left the frame time unchanged (about
24 ms). This only shows that **running** the patches isn't the cost (the mod's patches totalled about 1 ms per frame).
It does **not** show the mod didn't cause the slow state to build up.

Mod patches whose cost grew over the session (small, but worth a look later):
`PartyNoHarvest.Pre` 0.13 → 0.5 ms/frame (once 0.9), `MoneyLog.CallerPrefix` 0.05 → 0.2 ms/frame.
The F8 money/knowledge panels cost 1–2 ms per frame while open.

### Session 3: game-method timers

| | t+0.5m | t+10m | t+20m | t+25.5m |
|---|---|---|---|---|
| Frame | 7.8 ms | 7.9 ms | 16.3 ms | 22.6 ms |
| `GameForm.Update` (1 call/frame) | 1.6 ms | 3.8 ms | 11.5 ms | 18.8 ms |
| `Human.Update` total | 0.26 ms | 1.8 ms | 8.8 ms | 14.2 ms |
| `Human.Update` calls/frame | 60 | 80 | 185 | 228 |
| `GameForm.ProgressTime` | ~0 ms, 1 call/frame | | | |

Everything outside `GameForm.Update` (drawing, Unity) stayed at 4–6 ms. The whole growth is game logic.

### Session 4: what is inside `Human.Update`

| | t+0.5m | t+12.5m | t+24.5m | t+31.5m |
|---|---|---|---|---|
| Frame | 9.2 ms | 16.2 ms | 24.5 ms | 30.5 ms |
| `Human.Update` | 0.33 ms | 7.4 ms | 14.5 ms | 21.7 ms |
| Different people calling it | 60 | 60 | 60 | 60 |
| Cost per call | ~6 µs | ~42 µs | ~61 µs | ~90 µs |
| `ChoiceVisitChip` per call | ~66 µs | ~57 µs | ~63 µs | ~76 µs |
| `CheckWork` per call | ~0.7 µs | ~0.7 µs | ~0.7 µs | ~0.7 µs |

The timed helpers (`CheckWork`, `ChoiceVisitChip`, `Move`, `GetVisitChip`, `GetWharfVisitChips`, `IsSearch`) keep a
flat cost per call and add up to only about 5 ms. The growth is in `Human.Update`'s own code or in callees that couldn't
be hooked: `GetNearNodeIndex(int, int, Int32[][], int, int)`, `ArriveVisitQueue(ShipInChip)` and the route-building
methods (`AddCommandMoveRoute` etc.) take object parameters (see [Crash gotcha](#crash-gotcha)).
`Human.Update(int index)` itself is short and dispatches through a function pointer to the person's current action.

### Session 5: per-person list sizes (48 minutes)

| | t+0.5m | t+10.5m | t+25.5m | t+48m |
|---|---|---|---|---|
| Frame | 10.0 ms | 13.8 ms | 23.9 ms | 34.7 ms |
| Cost per `Human.Update` call | 4 µs | 29 µs | 72 µs | 118 µs |
| Steps per frame | 1.4 | ~2 | ~3.7 | 4.0 |
| `script_` (command queue) avg/max | 1.8 / 28 | 2.0 / 16 | 3.2 / 20 | 2.1 / 19 |
| `positionListNum_` | 2 | 2 | 2 | 2 |
| `moveLineCheck_` | null | null | null | null |

All flat: per-person lists are not the build-up. The IL2CPP heap swung between 44 and 75 MB without following the
steady rise in cost per call.

### Session 6: return to title and reload

The PC menu has no 回到标题 entry, so the mod's [`GoTitle`](#tools-left-in-place) button was added for this test.

| | Cost per `Human.Update` call | Steps per frame | Frame |
|---|---|---|---|
| Fresh launch | 6 µs, rising to 15 µs over 5 min | 1.0–1.5 | 6–9 ms |
| Laggy, just before the reload | 78–91 µs | 4.0 | 33–34 ms |
| First 3 minutes after the reload | 39–57 µs, already climbing | 1.5–3.6 | 15–21 ms |

The reload felt like a fix because both factors dropped (−40% per call, below the step cap), but it never got back to
fresh-launch values.

## Ruled out

- Mod per-frame `Tick`/`Draw` code (flat at about 0.07 ms per frame).
- `new GUIStyle` per OnGUI call in the mod's overlays (about 0.02 ms per frame; still worth caching).
- Unity drawing and rendering (flat at 4–6 ms per frame).
- Unity object leaks (count grows slowly; no correlation).
- More people over time (60 throughout), per-person command script, path points, `moveLineCheck_`.
- The game's own profiler: `ext.util.Lib.BeginSample`/`EndSample` are empty stubs; `kairo.unity.util.Profiler` is off.
- BepInEx log growth (log under 1 MB).
- GC pauses as the main cost (worst frames stay flat while the average rises).

## Open question

Is the process-wide build-up the game's own, or caused by the mod? Candidates:

- **The mod's hooks.** Each call into a patched method makes Il2CppInterop create .NET wrapper objects and IL2CPP
  GC handles for the game objects involved. If those pile up faster than finalizers free them, the IL2CPP GC's root
  set grows and allocation-heavy game code (like `Human.Update`, run hundreds of times per frame) slows down. The F11
  test can't rule this out, because handles already created stay after unpatching.
- **The game engine itself**, for example caches that never shrink, which a reload only partly rebuilds.

## Next steps (if resumed)

1. **No-patch run (decisive).** Add a config switch that skips `Plugin.PatchLate`'s Harmony patches (and
   `MoneyLog`/`KnowLog.Patch`) for a whole session, keeping SpeedHack (IAT hooks, no Harmony) and the probe. Play
   30–40 minutes at ×10.
   - Slows down the same way → the game's own; the mod is cleared.
   - Stays fast → a mod patch is the cause; turn modules back on a few at a time.
2. If it's the game: find what `Human.Update` walks that grows with process lifetime. Read
   `Human.Update(int)`'s dispatch targets in `workspace\dump\isil` and look for static or map-level collections. Count
   their sizes from the probe instead of hooking (reading fields is safe).
3. If it's the mod: check `PartyNoHarvest.Pre` first (its cost grew), then the patches on `Human` methods
   (`CrewWork`, `ThriftFix`, `PartyNoHarvest`, `FormationFit`).
4. Workaround meanwhile: restart the game every 30–40 minutes at ×10. Return to title + reload helps only partly.

## How to resume

### The probe

The probe code was **removed** when the investigation paused (never committed). To rebuild it: a static `Perf` class
with its own `MonoBehaviour` (registered with `AddComponent` from `Plugin.Load`) that, once a save is loaded, applies
a separate Harmony instance (`hssqol.perf`) with a `Priority.First` prefix storing `Stopwatch.GetTimestamp()` in
`__state` and a `Priority.Last` postfix that adds the elapsed ticks to a per-method slot (main thread only, under a
lock). The postfix also takes `object __instance` and records `Il2CppObjectBase.Pointer` in a `HashSet` to count
distinct callers. Frame time comes from `Stopwatch` between `Update` calls, not Unity's `Time`. It used these
settings in `[Debug]`:

| Key | Meaning |
|---|---|
| `PerfProbe` | On/off. Off when paused. |
| `PerfInterval` | Seconds between report lines (30). |
| `PerfMethods` | Game methods to time, `namespace.Type.Method`, comma separated. Read at launch, no rebuild needed. |

Every interval it logs to `BepInEx\LogOutput.log`:

- `[perf] t+Nm ...`: real-clock frame time, memory, Unity object count. Unity's `Time.*` can't be used: SpeedHack
  makes the game's clocks run fast.
- `[perf] game: ...`: per method, ms per frame, calls per frame, worst call, and `inst` (how many different objects
  called it).
- `[perf] humans: ...`: number of people, steps per frame, and per-person list sizes.

A list that worked safely (session 4/5):
`form.GameForm.Update, form.GameForm.ProgressTime, form.SubForm.Update, game.Human.Update, game.Human.Move,
game.Human.CheckWork, game.Human.Check, game.Human.GetNearWarehouse, game.Human.ChoiceVisitChip,
game.Human.GetVisitChip, game.Human.GetWharfVisitChips, game.Human.IsSearch`.

Earlier versions of the probe (removed) also had: per-module timing of the mod's `Tick`/`Draw` calls, a Unity object
census by type and asset name, timers on every mod patch method, and an F11 key that removed all patches at runtime.
Rebuilding those is straightforward if needed.

### Crash gotcha

Hooking some game methods with Harmony crashes the game at save load. `GameForm.StaticRender(Graphics, Offscreen)`
threw a `NullReferenceException` inside the Il2CppInterop trampoline, then the process died with an access violation
in `coreclr.dll`. Hooking the Unity callbacks (`IApplication.Update/LateUpdate/OnGUI/FixedUpdate`,
`Offscreen.LateUpdate/OnPostRender`) in the same run was never isolated. The probe now only hooks overloads whose
parameters are all value types and logs the ones it skips. Every crash costs a relaunch and a save load, which only the
player can do.

### Tools left in place

- **`GoTitle`** (`GoTitle.cs`, config `[GoTitle]`, kept as a regular feature): a 「回到标题」 button beside the 系统 tab. It pushes the game's own
  `SubForm.CreateGoTitle()` (a `TYPE_WEB` window, mode 3, whose `ProWeb` calls
  `FormManager.ChangeCurrentForm(AppData.frmTitle_)`). The main menu is SubForm type 2; its open tab is
  `menuCurrent_` (a type 30 window) and the tab number is `menuCurrent_.mode_`. 系统 is 0. Going to the title doesn't
  save.

### Game code map (for this problem)

| What | Where |
|---|---|
| Unity entry point | `kairo.unity.ui.IApplication.Update/LateUpdate/OnGUI` |
| Main game step | `form.GameForm.Update` → `ProgressTime(add, frameCount)`; catch-up steps via `GetFpsSkipNum` / `CheckFpsBoost` |
| Per-person update | `game.Human.Update(int index)`; helpers `CheckWork`, `ChoiceVisitChip`, `GetNearNodeIndex`, `AddCommand*` |
| Per-person state | `ScriptObjectBase.script_` (`CacheArray<Int32[]>`), `positionList_`, `Human.moveLineCheck_` |
| Return to title | `SubForm.CreateGoTitle()`, `SubForm.ProWeb` mode 3, `AppData.frmTitle_` |
