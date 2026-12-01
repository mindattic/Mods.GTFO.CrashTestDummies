---
layer: bible
status: living
---
# GTFO.CrashTestDummies — Project Bible

> Single source of truth for what GTFO.CrashTestDummies IS, is NOT, and the rules that keep it
> coherent. README says how to build and run it; this says how to think about it. The finish line
> lives in `docs/RELEASE.md`.

## 1. The one sentence {#CTD-§1}
A BepInEx mod for GTFO that keeps up to 100 sleeping Strikers alive around you, spawned and
recycled out of sight, so you always have targets while testing other mods.

## 2. The product promise {#CTD-§2}
- A hundred sleeping targets 10–100 m away on drop, more past every alarm door and a steady trickle.
- Nothing pops in or out where any player can see.
- It manages itself: a population cap of 100, cleanup of untouched old dummies, and a framerate
  guard that recycles unseen dummies when FPS drops below 45.
- One config line switches it off.

## 3. What it is NOT {#CTD-§3}
- Not a difficulty or content mod; no Insert/Delete toggles (dropped in v17 with the
  GTFO.EZ.Shared submodule).
- Not part of the GTFO.EZ lockstep `/publish`.

## 4. Architecture canon {#CTD-§4}
```
 Plugin.cs ── each feature's own Bind ── LevelPatches / LevelRoutines (host only, level-scoped, CoroutineSafety)
   ├─ EnemySpawner (drop scatter)   ├─ DoorAmbush (alarm doors)   ├─ AmbientSpawner (every 60 s)
   ├─ Visibility (hidden from every player)
   ├─ EnemyCleanup (every 30 s)     └─ PerformanceGuard (every 5 s)
   (AmbientSpawner, EnemyCleanup and PerformanceGuard each supply one pass to LevelLoop)
 GTFO.CrashTestDummies.Core (pure, tested: DummySelector, SpawnGate, SpawnPicker)
```

## 5. The Laws {#CTD-§5}
Inherits `MindAttic.HouseRules.md` by reference.
1. {#CTD-LAW-1} Host only: only the host spawns or recycles enemies.
2. {#CTD-LAW-2} Never spawn or despawn where any player can see.
3. {#CTD-LAW-3} The mod must never be the reason the game chugs (cap plus performance guard).
4. {#CTD-LAW-4} Every routine stops at level end and survives a checkpoint reload.

## 6. Verified state {#CTD-§6}
GtfoCrashTestDummies 20.0.0 is live on Thunderstore (API, 2026-11-27).

## 7. Active frontier {#CTD-§7}
See `docs/RELEASE.md`.

## 8. Quality bar {#CTD-§8}
Builds clean with `build.ps1`; Core tests cover selection and gating logic; the log shows the
plugin loaded and dummies spawn on drop.

## 9. Glossary {#CTD-§9}
- **Dummy** — a sleeping Striker spawned by this mod.
- **Population cap** — at most 100 of this mod's dummies alive at once.
